using System;
using System.Linq;
using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace KingOfTheStreet.Game
{
    /// <summary>
    /// Joins the rules with what the Main scene has: the map, the interface and the controls. The buttons of the scene
    /// call its public methods.
    /// </summary>
    public sealed class GameRoot : MonoBehaviour
    {
        private static readonly (string code, float scale)[] Speeds =
        {
            ("velocidad.lento", 1f),
            ("velocidad.rapido", 2f),
            ("velocidad.parado", 0f)
        };

        [Header("Map")]
        [SerializeField] private Catalog catalog;
        [SerializeField] private BoardCamera boardCamera;
        [SerializeField] private BoardView board;

        [Header("Interface")]
        [SerializeField] private Canvas canvas;
        [SerializeField] private Hud hud;
        [SerializeField] private DevTools devTools;
        [SerializeField] private GameObject menu;
        [Tooltip("Holds the record of the endless mode. It hides until there is one.")]
        [SerializeField] private GameObject recordBox;
        [SerializeField] private LocalizedText record;
        [SerializeField] private Dialog dialog;
        [SerializeField] private Dialog settings;
        [Tooltip("Share of the display that the window takes when the game is not in full screen.")]
        [SerializeField, Range(0.25f, 0.9f)] private float windowShare = 0.75f;
        [SerializeField] private NewCatNotice newCatNotice;
        [SerializeField] private EnemyNotice enemyNotice;
        [SerializeField] private CollectionScreen collection;
        [SerializeField] private UpgradesScreen upgrades;
        [SerializeField] private StatisticsScreen statistics;
        [SerializeField] private StartScreens startScreens;
        [SerializeField] private StoryScreen storyScreen;
        [SerializeField] private TutorialGuide guide;

        [Header("Sound")]
        [SerializeField] private GameSound sound;

        private GameData data;
        private StoryData story;
        private GameSession session;
        /// <summary>Null outside it.</summary>
        private Tutorial tutorial;
        /// <summary>Whether the scene before a run has already been shown before the tutorial.</summary>
        private bool toldBeforeTutorial;
        private ProgressStore store;
        private Progress progress;
        private int speed;
        private TroopData dragged;
        /// <summary>The troop whose ability waits for the player to choose where it lands.</summary>
        private Troop aiming;
        /// <summary>The distracted troop that the player is dragging to another cell.</summary>
        private Troop movedTroop;
        /// <summary>The prop that the player is dragging: its place in the map. Negative means none.</summary>
        private int movedProp = -1;
        /// <summary>The cat that flies whose centre the player is dragging.</summary>
        private Troop centeredTroop;
        private Vector2 centerFrom;
        /// <summary>Whether what is being dragged has left its cell. Until then, it may be only a click.</summary>
        private bool leftItsCell;
        /// <summary>Whether this run has already explained what a troop that sleeps needs, and one that a boss distracts. It does each only once.</summary>
        private bool explainedSleep;
        private bool explainedDistraction;
        /// <summary>Whether the run is stopped until the player moves the first troop that falls asleep.</summary>
        private bool waitsForTroop;
        /// <summary>Whether the run is stopped until the player moves a prop, or chooses not to.</summary>
        private bool waitsForProp;
        /// <summary>The speed that the run had before it stopped to wait for the player.</summary>
        private int speedBefore;
        /// <summary>Each phase waits until the player is ready. The tutorial and the endless mode start only with the button.</summary>
        private PhaseStart phaseStart;

        private void Awake()
        {
            data = JsonUtility.FromJson<GameData>(Resources.Load<TextAsset>("Data/balance").text);
            story = JsonUtility.FromJson<StoryData>(Resources.Load<TextAsset>("Data/story").text);
            phaseStart = new PhaseStart(data.run.autoStartDelay);
            store = new ProgressStore();
            progress = store.Load(data);

            board.Init(JsonUtility.FromJson<SceneryLooks>(Resources.Load<TextAsset>("Data/scenery").text));
            boardCamera.Init(data.run.gridWidth, data.run.gridHeight);
            hud.Init(data, catalog, PickTroop);
            devTools.Init();
            collection.Init(data, catalog, progress, type => upgrades.Open(progress, type));
            statistics.Init(data, catalog, progress);
            upgrades.Init(data, catalog, () =>
            {
                store.Save(progress);
                // It may be behind.
                collection.Refresh();
            }, sound);

            hud.ShopToggled += open => sound.Play(open ? Effect.ShopOpen : Effect.ShopClose);
            enemyNotice.Shown += () => sound.Play(Effect.EnemyNew);

            // Whatever the scene was saved with, the game starts in the menu.
            settings.Close();
            upgrades.Close();
            upgrades.ShowDevButtons(false);
            collection.Close();
            statistics.Close();
            newCatNotice.Hide();
            storyScreen.Init(story);
            guide.Close();
            ShowMenu();
            StartCoroutine(startScreens.Play());
        }

        private void OnApplicationQuit() => store.Save(progress);

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
                store.Save(progress);
        }

        private bool IsPaused => dialog.IsOpen || newCatNotice.IsOpen || collection.IsOpen || upgrades.IsOpen || settings.IsOpen;

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            bool escape = keyboard != null && keyboard.escapeKey.wasPressedThisFrame;
            // On any screen, so it goes before what stops the rest.
            if (keyboard != null && keyboard.f11Key.wasPressedThisFrame)
                SetFullScreen(!Screen.fullScreen);
            if (storyScreen.IsOpen)
            {
                // Nothing else happens in the frame in which it closes, so what closes it does nothing more.
                storyScreen.Refresh(escape || keyboard != null && keyboard.spaceKey.wasPressedThisFrame, sound.HoldsStory, sound.IsSilent);
                return;
            }
            if (keyboard != null && keyboard.altKey.isPressed && keyboard.dKey.wasPressedThisFrame && !dialog.IsWriting)
                ToggleDevButtons();
            if (escape && newCatNotice.IsOpen)
            {
                newCatNotice.TryClose();
                escape = false;
            }
            else if (escape && upgrades.IsOpen)
            {
                if (tutorial == null || tutorial.CanCloseUpgrades)
                    upgrades.Close();
                escape = false;
            }
            else if (escape && collection.IsOpen)
            {
                collection.Close();
                escape = false;
            }
            else if (escape && statistics.IsOpen)
            {
                statistics.GoBack();
                escape = false;
            }
            else if (escape && settings.IsOpen)
            {
                settings.Close();
                escape = false;
            }
            if (session == null)
            {
                if (escape && dialog.IsOpen)
                    dialog.Close();
                return;
            }

            Vector2 pointer = Pointer.current != null ? Pointer.current.position.ReadValue() : Vector2.zero;
            if (!IsPaused)
            {
                ReadKeys(escape);
                enemyNotice.PassTime(Time.deltaTime);
                if (!IsPaused && !IsHeld)
                    session.Advance(Time.deltaTime * Speeds[speed].scale);
                // They look at the state, and not at events, so that no way of getting there goes unnoticed.
                if (!waitsForProp && session.CanMoveProps)
                    OfferPropMove();
                if (!explainedSleep && session.Troops.Any(t => t.IsAsleep))
                    ExplainSleep();
                if (!explainedDistraction && session.Troops.FirstOrDefault(t => t.DistractedBy != null) is Troop distracted)
                    ExplainDistraction(distracted);
            }
            else if (escape && dialog.IsOpen && !IsAtMilestone)
            {
                dialog.Close();
            }

            if (phaseStart.PassTime(Time.deltaTime, session.Troops.Count > 0, IsPaused || waitsForTroop || waitsForProp || !Application.isFocused || IsTouching()))
                SetSpeed(0);
            tutorial?.Refresh(board.Selected, upgrades.IsOpen);
            RefreshCamera(pointer);
            board.Refresh();
            hud.Refresh(session, Speeds[IsHeld ? StoppedSpeed : speed].code, board.Selected, dragged, aiming != null, waitsForProp,
                phaseStart.IsWaiting ? phaseStart.TimeLeft : (float?)null);
            if (tutorial == null)
                devTools.Refresh(session);
            else
                guide.Refresh(dialog.IsOpen || settings.IsOpen || upgrades.IsOpen && !tutorial.IsInTree, boardCamera.View);
            if (!IsPaused)
                ReadPointer(boardCamera.ScreenToBoard(pointer));
            if ((waitsForTroop || waitsForProp) && !(waitsForTroop && session.Troops.Any(t => t.IsAsleep)) && !(waitsForProp && session.CanMoveProps))
                SetSpeed(speedBefore);
        }

        // Once the frame has done everything else, whatever screen is open.
        private void LateUpdate() =>
            sound.Refresh(session, session != null && (IsPaused || IsHeld || speed == StoppedSpeed), storyScreen.IsOpen);

        /// <summary>Whether the player presses anything or turns the wheel. Moving the pointer is not enough.</summary>
        private static bool IsTouching() =>
            Pointer.current != null && Pointer.current.press.isPressed ||
            Mouse.current != null && (Mouse.current.rightButton.isPressed || Mouse.current.scroll.ReadValue().y != 0f) ||
            Keyboard.current != null && Keyboard.current.anyKey.isPressed;

        /// <summary>Whether the tutorial keeps the run still while it explains something.</summary>
        private bool IsHeld => tutorial != null && tutorial.Holds;

        /// <summary>Shows the yellow buttons of every screen, which are for testing, or hides them again.</summary>
        private void ToggleDevButtons()
        {
            devTools.Hidden = !devTools.Hidden;
            upgrades.ShowDevButtons(!devTools.Hidden);
        }

        private bool IsAtMilestone => session.IsOver || session.State == SessionState.PhaseCleared;

        private void ReadKeys(bool escape)
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
                return;
            if (escape && aiming != null)
                aiming = null;
            else if (escape)
                OpenPause();
            if (keyboard.spaceKey.wasPressedThisFrame && tutorial != null && tutorial.IsRead)
                GoOnWithTutorial();
            else if (keyboard.spaceKey.wasPressedThisFrame)
                ChangeSpeed();
            if (keyboard.tKey.wasPressedThisFrame)
                hud.ToggleShop();
            // With Alt it is the shortcut of the yellow buttons.
            if (!keyboard.altKey.isPressed && keyboard.dKey.wasPressedThisFrame)
                SellTroop();
            if (keyboard.uKey.wasPressedThisFrame)
                OpenTroopUpgrades();
        }

        private void ReadPointer(Vector2 position)
        {
            Pointer pointer = Pointer.current;
            if (pointer == null)
                return;
            var cell = new Cell(Mathf.RoundToInt(position.x), Mathf.RoundToInt(position.y));
            bool overInterface = EventSystem.current.IsPointerOverGameObject();

            if (aiming != null)
            {
                ReadAim(pointer, position, overInterface);
                return;
            }

            if (centeredTroop != null)
            {
                ReadCenter(pointer, position, cell);
                return;
            }

            if (movedTroop != null || movedProp >= 0)
            {
                ReadMove(pointer, position, cell, overInterface);
                return;
            }

            if (dragged == null)
            {
                if (pointer.press.wasPressedThisFrame && !overInterface)
                    Press(cell, position);
                return;
            }

            if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
            {
                dragged = null;
                return;
            }

            bool fits = !overInterface && session.CanPlace(dragged, cell);
            bool allowed = fits && (tutorial == null || tutorial.Accepts(dragged, cell));
            if (pointer.press.isPressed)
            {
                board.ShowPreview(dragged, allowed ? new Vector2(cell.x, cell.y) : position, allowed);
                return;
            }
            if (allowed && session.PlaceTroop(dragged, cell) is Troop placed)
            {
                sound.PlayPlacedCat();
                // Its range shows, and that is what the tutorial tells about next.
                if (tutorial != null)
                    board.Selected = placed;
            }
            else if (!overInterface)
            {
                sound.Play(Effect.Denied);
                if (fits && tutorial != null)
                    guide.SayTooFar();
            }
            dragged = null;
        }

        /// <summary>Selects the troop of the cell. If it can be moved, or there is a prop that can, dragging moves it.</summary>
        private void Press(Cell cell, Vector2 position)
        {
            // One that sleeps on its base has to be moved first.
            if (board.IsOnCenter(position) && !board.Selected.IsDistracted)
            {
                centeredTroop = board.Selected;
                centerFrom = position;
                leftItsCell = false;
                return;
            }
            Troop troop = FindTroop(cell);
            board.Selected = troop;
            leftItsCell = false;
            if (troop != null && session.CanMove(troop))
                movedTroop = troop;
            else if (troop == null && session.CanMoveProps)
                movedProp = FindProp(cell);
        }

        /// <summary>Dragging the centre changes the way of the cat. A click selects whatever stands there.</summary>
        private void ReadCenter(Pointer pointer, Vector2 position, Cell cell)
        {
            const float click = 0.2f;
            Troop troop = centeredTroop;
            if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame || !session.CanCenter(troop))
            {
                StopActions();
                return;
            }
            leftItsCell |= Vector2.Distance(position, centerFrom) > click;
            if (pointer.press.isPressed)
            {
                if (leftItsCell)
                    board.ShowCenter(troop, position);
                return;
            }
            StopActions();
            if (leftItsCell)
                session.CenterTroop(troop, new Point(position.x, position.y));
            else
                Press(cell, new Vector2(float.MaxValue, 0f));
            movedTroop = null;
            movedProp = -1;
        }

        private void ReadMove(Pointer pointer, Vector2 position, Cell cell, bool overInterface)
        {
            Troop troop = movedTroop;
            bool canMove = troop != null ? session.CanMove(troop) : session.CanMoveProps;
            if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame || !canMove)
            {
                StopActions();
                return;
            }

            bool fits = !overInterface && (troop != null ? session.CanPlace(troop.Type, cell) : session.CanPlaceProp(movedProp, cell));
            if (pointer.press.isPressed)
            {
                leftItsCell |= !cell.Equals(troop != null ? troop.Cell : session.Map.Props[movedProp].cell);
                if (!leftItsCell)
                    return;
                board.Selected = null;
                Vector2 place = fits ? new Vector2(cell.x, cell.y) : position;
                if (troop != null)
                    board.ShowPreview(troop, place, fits);
                else
                    board.ShowProp(movedProp, place, fits);
                return;
            }

            if (fits && troop != null)
                session.MoveTroop(troop, cell);
            else if (fits)
                session.MoveProp(movedProp, cell);
            else if (leftItsCell && !overInterface)
                sound.Play(Effect.Denied);
            StopActions();
            board.Selected = troop;
        }

        private void ReadAim(Pointer pointer, Vector2 position, bool overInterface)
        {
            if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame || !session.CanUseAbility(aiming))
            {
                aiming = null;
                return;
            }
            if (overInterface)
                return;
            board.ShowAim(position, session.AbilityOf(aiming).radius);
            if (!pointer.press.wasPressedThisFrame)
                return;
            session.UseAbility(aiming, new Point(position.x, position.y));
            aiming = null;
        }

        public void UseAbility()
        {
            Troop troop = board.Selected;
            if (IsPaused || troop == null || !session.CanUseAbility(troop))
                return;
            if (session.AbilityOf(troop).aim == AbilityData.AimPoint)
                aiming = troop;
            else
                session.UseAbility(troop);
        }

        public void OpenTroopUpgrades()
        {
            if (IsPaused || board.Selected == null || tutorial != null && !tutorial.CanOpenUpgrades)
                return;
            StopActions();
            upgrades.Open(session, board.Selected);
        }

        public void SellTroop()
        {
            if (IsPaused || board.Selected == null || tutorial != null && !tutorial.IsFree || !session.Sell(board.Selected))
                return;
            sound.Play(Effect.Sell);
            StopActions();
            board.Selected = null;
        }

        private void StopActions()
        {
            dragged = null;
            aiming = null;
            movedTroop = null;
            movedProp = -1;
            centeredTroop = null;
        }

        private Troop FindTroop(Cell cell)
        {
            foreach (Troop troop in session.Troops)
                if (troop.Cell.Equals(cell))
                    return troop;
            return null;
        }

        private int FindProp(Cell cell)
        {
            for (int i = 0; i < session.Map.Props.Count; i++)
                if (session.Map.Props[i].cell.Equals(cell))
                    return i;
            return -1;
        }

        private void RefreshCamera(Vector2 pointer)
        {
            float notches = 0f;
            if (Mouse.current != null && !IsPaused)
            {
                // One notch of the wheel can read as 1 or as 120, depending on the platform.
                float scroll = Mouse.current.scroll.ReadValue().y;
                notches = scroll == 0f ? 0f : Mathf.Sign(scroll);
            }
            float unit = canvas.scaleFactor / Screen.height;
            boardCamera.Refresh(hud.TopHeight * unit, hud.ShopHeight * unit, notches, pointer);
        }

        private void PickTroop(TroopData troop)
        {
            if (!session.CanBuy(troop) || tutorial != null && !tutorial.Offers(troop))
            {
                sound.Play(Effect.Denied);
                return;
            }
            board.Selected = null;
            aiming = null;
            dragged = troop;
        }

        public void ChangeSpeed()
        {
            if (tutorial != null && !tutorial.CanChangeSpeed)
                return;
            tutorial?.Begin();
            // The run only goes on once the player moves a prop or chooses not to.
            if (waitsForProp)
                return;
            phaseStart.Stop();
            SetSpeed((speed + 1) % Speeds.Length);
        }

        private void SetSpeed(int index)
        {
            speed = index;
            waitsForTroop = false;
            waitsForProp = false;
        }

        /// <summary>The phase waits for the player.</summary>
        private void WaitToStart()
        {
            SetSpeed(StoppedSpeed);
            phaseStart.Wait();
        }

        /// <summary>Only for development: the phase starts again on another map.</summary>
        private void RestartWait()
        {
            if (!session.IsEndless)
                WaitToStart();
        }

        private static int StoppedSpeed => Array.FindIndex(Speeds, s => s.scale == 0f);

        /// <summary>Stops the run until the player does something. Then it goes on at the speed that it had.</summary>
        private void StopToWait()
        {
            StopActions();
            if (!waitsForTroop && !waitsForProp)
                speedBefore = speed;
            speed = StoppedSpeed;
        }

        private void ExplainSleep()
        {
            explainedSleep = true;
            StopToWait();
            waitsForTroop = true;
            dialog.Open("dormido.titulo", "dormido.detalle", null, ("dormido.entendido", dialog.Close));
        }

        // The run goes on, unlike when one falls asleep. The notice goes away by itself, or as soon as all of them attack again.
        private void ExplainDistraction(Troop troop)
        {
            explainedDistraction = true;
            GameSession run = session;
            enemyNotice.AddDistraction(catalog.CatOf(troop.Type.id).PictureOf(troop), () => run.Troops.Any(t => t.DistractedBy != null));
        }

        // Every time, because the player may not want to. The notice is part of the HUD: the map has to stay in reach.
        private void OfferPropMove()
        {
            StopToWait();
            waitsForProp = true;
        }

        public void SkipPropMove()
        {
            if (!IsPaused)
                session.SkipPropMove();
        }

        /// <summary>The first time, the tutorial comes before it.</summary>
        public void StartRun()
        {
            if (progress.HasSeenTutorial)
                StartRun(RunSeed.New(), false);
            else
                Tell(story.SceneAt(StoryScene.Run), () => BeginTutorial(true));
        }

        /// <summary>From the button of the main menu.</summary>
        public void StartTutorial() => BeginTutorial(false);

        /// <param name="told">Whether the scene before a run has just been shown.</param>
        private void BeginTutorial(bool told)
        {
            toldBeforeTutorial = told;
            // Only the first time is what the cat earns kept.
            tutorial = new Tutorial(data, progress.HasSeenTutorial ? new Progress() : progress);
            Enter(tutorial.Session);
            SetSpeed(StoppedSpeed);
            phaseStart.Stop();
            guide.Open(tutorial, hud.CardOf);
        }

        /// <summary>From the button of the guide.</summary>
        public void GoOnWithTutorial() => tutorial.GoOn();

        /// <summary>From the button of the guide. Whoever wanted to play goes on to the run, and whoever came from the button of the menu goes back.</summary>
        public void SkipTutorial() => LeaveTutorial(toldBeforeTutorial);

        private void LeaveTutorial(bool plays)
        {
            progress.SeeTutorial();
            store.Save(progress);
            tutorial = null;
            guide.Close();
            upgrades.Close();
            if (!plays)
                OpenMenu();
            else if (toldBeforeTutorial)
                BeginRun(RunSeed.New(), false);
            else
                StartRun();
        }

        private void StartRun(int seed, bool isPractice) =>
            Tell(story.SceneAt(StoryScene.Run), () => BeginRun(seed, isPractice));

        /// <summary>Shows a scene of the story, and then does what comes after it. What was there stays under it, and in sight while its end is heard.</summary>
        /// <param name="scene">Null for none.</param>
        private void Tell(StoryScene scene, Action next)
        {
            if (storyScreen.IsOpen)
                return;
            if (scene == null)
            {
                next();
                return;
            }
            StopActions();
            dialog.Close();
            storyScreen.Open(scene, progress.HasSeenScene(scene.id), () =>
            {
                progress.SeeScene(scene.id);
                store.Save(progress);
                next();
            });
        }

        private void BeginRun(int seed, bool isPractice)
        {
            Enter(new GameSession(data, seed, progress, isPractice));
            Debug.Log("Run seed: " + SeedText + ". Map of " + session.Phase.id + ": " + session.MapSeed);
            if (isPractice)
                hud.Announce(Texts.Get("seed.aviso"));
        }

        /// <summary>Shows a run from its start.</summary>
        private void Enter(GameSession run)
        {
            dialog.Close();
            session = run;
            sound.Listen(session);
            session.StateChanged += OnStateChanged;
            // The tutorial says it in its own way.
            if (tutorial == null)
                session.UnlockReached += (troop, tier) => hud.Announce(Texts.Get("mejora.nueva", Texts.Get(troop.nameKey), tier));
            session.CatFound += AnnounceCat;
            session.BossAppeared += AnnounceBoss;
            session.EnemyAppeared += AnnounceEnemy;
            enemyNotice.Clear();
            devTools.ShowBoss(null);
            hud.LockCards(session.Progress);
            hud.Follow(tutorial);
            WaitToStart();
            explainedSleep = explainedDistraction = false;
            StopActions();
            menu.SetActive(false);
            hud.Visible = true;
            devTools.Visible = tutorial == null;
            boardCamera.ResetZoom();
            board.Show(session, data);
        }

        private string SeedText => RunSeed.Format(data.run.generation, session.Seed);

        /// <summary>Asks for the seed of an earlier run, to play it again as practice.</summary>
        public void OpenSeed() => dialog.Ask("seed.titulo", "seed.ayuda",
            ("menu.jugar", PlaySeed), ("seed.pegar", () => dialog.Answer = GUIUtility.systemCopyBuffer), ("menu.volver", dialog.Close));

        private void PlaySeed()
        {
            SeedCheck check = RunSeed.Read(dialog.Answer, data.run.generation, out int seed);
            if (check == SeedCheck.Valid)
                StartRun(seed, true);
            else
                dialog.SetDetail(check == SeedCheck.OtherGeneration ? "seed.otra_version" : "seed.no_valida", data.run.generation);
        }

        private void ShowMenu() => Tell(story.BeforeMenu(session), OpenMenu);

        private void OpenMenu()
        {
            dialog.Close();
            board.Clear();
            session = null;
            StopActions();
            store.Save(progress);
            hud.Visible = false;
            devTools.Visible = false;
            menu.SetActive(true);
            recordBox.SetActive(progress.Record > 0);
            record.Set("menu.record", progress.Record);
        }

        public void OpenPause()
        {
            StopActions();
            if (tutorial != null)
            {
                dialog.Open("pausa.titulo", null, null, ("pausa.continuar", dialog.Close), ("menu.ajustes", OpenSettings),
                    ("tutorial.saltar", SkipTutorial), ("menu.principal", () => LeaveTutorial(false)));
                return;
            }
            dialog.Open("pausa.titulo", session.IsPractice ? "seed.practica" : null, null,
                ("pausa.continuar", dialog.Close), ("menu.coleccion", OpenCollection), ("menu.ajustes", OpenSettings), ("menu.principal", ShowMenu));
            dialog.ShowSeed(SeedText);
        }

        // Both open over the screen that is there, so closing them returns to it.
        public void OpenCollection() => collection.Open();

        /// <summary>Only from the main menu.</summary>
        public void OpenStatistics() => statistics.Open();

        public void OpenSettings() => ShowSettings(Screen.fullScreen);

        private void ShowSettings(bool fullScreen)
        {
            settings.OpenPlain("menu.ajustes",
                ("menu.idioma", NextLanguage),
                (fullScreen ? "ajustes.pantalla_completa" : "ajustes.ventana", () => SetFullScreen(!fullScreen)),
                ("menu.volver", settings.Close));
            settings.ShowVolumes();
        }

        private void SetFullScreen(bool fullScreen)
        {
            // The editor would change the size of its Game view.
            if (!Application.isEditor)
            {
                // A window as big as the display would leave its title bar out of it.
                DisplayInfo display = Screen.mainWindowDisplayInfo;
                float share = fullScreen ? 1f : windowShare;
                Screen.SetResolution(Mathf.RoundToInt(display.width * share), Mathf.RoundToInt(display.height * share),
                    fullScreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
            }
            // Unity changes it at the end of the frame, so the button cannot ask it yet.
            if (settings.IsOpen)
                ShowSettings(fullScreen);
        }

        private void OnStateChanged(SessionState state)
        {
            store.Save(progress);
            if (state == SessionState.Waiting || state == SessionState.Fighting)
                return;

            StopActions();
            if (tutorial != null)
                dialog.Open("tutorial.fin_titulo", "tutorial.fin_detalle", null, ("menu.jugar", () => LeaveTutorial(true)), ("menu.principal", () => LeaveTutorial(false)));
            else if (state == SessionState.PhaseCleared)
                dialog.Open("fin.fase_titulo", "fin.fase_detalle", new object[0],
                    ("fin.siguiente_fase", StartNextPhase), ("menu.principal", ShowMenu));
            else if (state == SessionState.Won)
                OpenVictory();
            else if (session.IsEndless)
                OpenEnd(session.BossEscaped ? "fin.derrota_jefe" : "fin.derrota_titulo", EndlessDetail(), session.WaveIndex + 1, progress.Record);
            else
                OpenEnd(session.BossEscaped ? "fin.derrota_jefe" : "fin.derrota_titulo", "fin.derrota_detalle", session.PhaseIndex + 1, session.WaveIndex + 1);
        }

        private string EndlessDetail() =>
            session.IsPractice ? "fin.infinito_practica" : session.IsNewRecord ? "fin.infinito_record" : "fin.infinito_detalle";

        private void OpenVictory()
        {
            int seed = session.Seed;
            if (session.IsPractice)
                dialog.Open("fin.victoria_titulo", "fin.victoria_detalle", new object[] { session.PhaseCount }, ("fin.seguir", StartEndless),
                    ("seed.repetir", () => StartRun(seed, true)), ("fin.partida_nueva", StartRun), ("menu.principal", ShowMenu));
            else
                dialog.Open("fin.victoria_titulo", "fin.victoria_detalle", new object[] { session.PhaseCount }, ("fin.seguir", StartEndless),
                    ("fin.jugar_otra_vez", StartRun), ("menu.principal", ShowMenu));
            dialog.ShowSeed(SeedText);
        }

        /// <summary>It starts stopped, so that the player places the cats without hurry.</summary>
        private void StartEndless() => Tell(story.BeforeEndless(session), BeginEndless);

        private void BeginEndless()
        {
            dialog.Close();
            session.StartEndless();
            SetSpeed(StoppedSpeed);
            phaseStart.Stop();
            ShowNewMap();
        }

        private void OpenEnd(string titleCode, string detailCode, params object[] detailArgs)
        {
            int seed = session.Seed;
            if (session.IsPractice)
                dialog.Open(titleCode, detailCode, detailArgs, ("seed.repetir", () => StartRun(seed, true)),
                    ("fin.partida_nueva", StartRun), ("menu.principal", ShowMenu));
            else
                dialog.Open(titleCode, detailCode, detailArgs,
                    ("fin.jugar_otra_vez", StartRun), ("menu.principal", ShowMenu));
            dialog.ShowSeed(SeedText);
        }

        private void StartNextPhase() => Tell(story.BeforeNextPhase(session), BeginNextPhase);

        private void BeginNextPhase()
        {
            dialog.Close();
            session.StartNextPhase();
            WaitToStart();
            ShowNewMap();
        }

        /// <summary>The run stops while it is open, and then goes on at the speed that it had.</summary>
        private void AnnounceCat(TroopData cat)
        {
            StopActions();
            newCatNotice.Open(cat, catalog.CatOf(cat.id).Plain, catalog.CardColorOf(cat.id), () => hud.BreakPadlock(cat));
        }

        /// <summary>Only the first time that the player sees each one, whatever the run. It stops the run as the one of a new cat.</summary>
        private void AnnounceBoss(Enemy boss)
        {
            if (!progress.MeetBoss(boss.Data.id))
                return;
            store.Save(progress);
            StopActions();
            newCatNotice.Open(boss.Data, catalog.EnemyOf(boss.Data.id).PictureOf(boss.Variant), catalog.CardColorOf(boss.Data.id));
        }

        /// <summary>The same for the common ones, but the run goes on. The ones that come out of another have no notice.</summary>
        private void AnnounceEnemy(Enemy enemy)
        {
            if (enemy.IsBoss || string.IsNullOrEmpty(enemy.Data.detailKey) || !session.Progress.MeetEnemy(enemy.Data.id))
                return;
            store.Save(progress);
            // It has just told about it.
            if (tutorial != null)
                return;
            enemyNotice.Add(enemy.Data, catalog.EnemyOf(enemy.Data.id).PictureOf(enemy.Variant));
        }

        private void ShowNewMap()
        {
            Debug.Log("Map of " + session.Phase.id + ": " + session.MapSeed);
            boardCamera.ResetZoom();
            board.Rebuild(data);
        }

        public void SkipToLastWave()
        {
            StopActions();
            session.SkipToBossWave();
        }

        /// <summary>Goes through the bosses, and then back to the one of the seed. It counts from the next wave that starts.</summary>
        public void NextBoss()
        {
            EnemyData[] bosses = data.Bosses();
            int next = Array.FindIndex(bosses, b => b.id == session.OnlyBoss) + 1;
            EnemyData boss = next < bosses.Length ? bosses[next] : null;
            session.OnlyBoss = boss?.id;
            devTools.ShowBoss(boss);
        }

        public void SkipPhase()
        {
            StopActions();
            session.SkipPhase();
            // Goes straight on, without the message between phases.
            if (session.State == SessionState.PhaseCleared)
                StartNextPhase();
        }

        public void AnotherMap()
        {
            StopActions();
            session.ChangeMap();
            RestartWait();
            ShowNewMap();
        }

        public void RepeatMap()
        {
            StopActions();
            session.ChangeMap(devTools.MapToRepeat(session));
            RestartWait();
            ShowNewMap();
        }

        public void DistractCat() => session.DistractOne();

        public void AddMoney() => session.AddMoney(DevTools.Money);

        public void ResetRecord()
        {
            progress.ResetRecord();
            store.Save(progress);
        }

        /// <summary>Finds the next cat that the player lacks. With none left, it only shows the notice.</summary>
        public void FindCat()
        {
            AnnounceCat(progress.FindNext(data) ?? data.troops[0]);
            store.Save(progress);
        }

        public void LoseCats()
        {
            progress.ResetCats();
            hud.LockCards(progress);
            store.Save(progress);
        }

        /// <summary>Asks first: a player who finds the yellow buttons could lose everything by accident. The main option is the safe one.</summary>
        public void ResetAll()
        {
            StopActions();
            dialog.Open("reinicio.titulo", "reinicio.detalle", null, ("reinicio.cancelar", dialog.Close), ("reinicio.borrar", ResetProgress));
        }

        /// <summary>The run goes on, with the cats that are already on the map. The settings stay as they are.</summary>
        private void ResetProgress()
        {
            dialog.Close();
            progress.ResetAll();
            session.AllUnlocked = false;
            hud.LockCards(progress);
            store.Save(progress);
        }

        public void UnlockUpgrades() => session.AllUnlocked = true;

        public void Quit() => Application.Quit();

        private static void NextLanguage()
        {
            int next = Array.IndexOf(Texts.Languages, Texts.Language) + 1;
            Texts.Language = Texts.Languages[next % Texts.Languages.Length];
        }
    }
}
