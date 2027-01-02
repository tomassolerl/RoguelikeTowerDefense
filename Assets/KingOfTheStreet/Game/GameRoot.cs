using System;
using System.Collections.Generic;
using System.Linq;
using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.SceneManagement;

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
        [Tooltip("The name of the player, in the main menu.")]
        [SerializeField] private AccountBox account;
        [SerializeField] private Dialog dialog;
        [SerializeField] private Dialog settings;
        [Tooltip("Share of the display that the window takes when the game is not in full screen.")]
        [SerializeField, Range(0.25f, 0.9f)] private float windowShare = 0.75f;
        [SerializeField] private NewCatNotice newCatNotice;
        [SerializeField] private EnemyNotice enemyNotice;
        [SerializeField] private CollectionScreen collection;
        [SerializeField] private UpgradesScreen upgrades;
        [SerializeField] private StatisticsScreen statistics;
        [SerializeField] private RankingScreen ranking;
        [Tooltip("The one that opens it, in the main menu. It hides if the game has no server.")]
        [SerializeField] private GameObject rankingButton;
        [SerializeField] private EventScreen eventScreen;
        [Tooltip("The same for the events.")]
        [SerializeField] private GameObject eventButton;
        [SerializeField] private StartScreens startScreens;
        [SerializeField] private StoryScreen storyScreen;
        [SerializeField] private TutorialGuide guide;

        [Header("Browser and touch screen")]
        [Tooltip("Hides in the browser, which has no way to close the game.")]
        [SerializeField] private GameObject quitButton;
        [Tooltip("Covers everything while a phone is upright.")]
        [SerializeField] private GameObject turnNotice;
        [Tooltip("How much higher than the finger what is dragged shows, in heights of the screen.")]
        [SerializeField, Range(0f, 0.3f)] private float lift = 0.1f;
        [Tooltip("Seconds between saves during a run in the browser, which may close at any time without saying so.")]
        [SerializeField, Min(1f)] private float saveEvery = 10f;

        [Tooltip("How often the progress goes to the server during a run, in seconds. It also goes when something ends and when the player leaves the game.")]
        [SerializeField, Min(20f)] private float sendEvery = 60f;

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
        /// <summary>Whether what the player drags has left the shop, on a touch screen.</summary>
        private bool leftShop;
        /// <summary>Whether the finger is already choosing where the ability lands.</summary>
        private bool aims;
        /// <summary>Where the fingers that move the map were. Zero, one or two of them.</summary>
        private int fingers;
        private Vector2 finger;
        private float spread;
        /// <summary>Null if the game has no server, or if the progress of this device could not be read.</summary>
        private CloudSync cloud;
        /// <summary>Null without a server.</summary>
        private EventRuns eventRuns;
        /// <summary>What the server last said of the events. Null until then.</summary>
        private CloudMessage events;
        private float eventsAt;
        /// <summary>Whether the server has to be asked about them. It is asked when the game opens, which brings what the player has won, and each time that the screen opens.</summary>
        private bool asksEvents = true;
        private bool isAskingEvents;
        private bool takesSkins;
        private readonly Queue<SkinData> newSkins = new Queue<SkinData>();
        /// <summary>The event of this run, if it is of one.</summary>
        private int eventNumber;
        private float sentAt;
        /// <summary>Whether something important has been saved, and the server should have it soon.</summary>
        private bool sendsSoon = true;
        /// <summary>Whether this visit has already said that the browser may forget the progress. It lasts when the game starts again with another progress.</summary>
        private static bool saidMayForget;
        /// <summary>The same for the question about the ranking, which comes back in another visit if the player does not answer.</summary>
        private static bool askedRanking;
        /// <summary>Whether the ranking is open and waits for the server to have the last of this device.</summary>
        private bool ranksSoon;
        /// <summary>The same for the first screens, which that new start does not need.</summary>
        private static bool skipsStart;
        private float savedAt;

        private void Awake()
        {
            data = JsonUtility.FromJson<GameData>(Resources.Load<TextAsset>("Data/balance").text);
            story = JsonUtility.FromJson<StoryData>(Resources.Load<TextAsset>("Data/story").text);
            phaseStart = new PhaseStart(data.run.autoStartDelay);
            store = new ProgressStore();
            progress = store.Load(data);
            cloud = store.CanSave ? Cloud.Open() : null;
            eventRuns = cloud == null ? null : new EventRuns(cloud, Cloud.Read, Cloud.Write, data.ranking);
            catalog.Wear(progress, data);

            board.Init(JsonUtility.FromJson<SceneryLooks>(Resources.Load<TextAsset>("Data/scenery").text));
            boardCamera.Init(data.run.gridWidth, data.run.gridHeight);
            hud.Init(data, catalog, PickTroop, UseAbilityOf);
            devTools.Init();
            collection.Init(data, catalog, progress, type => upgrades.Open(progress, type), ChangeSkin);
            eventScreen.Init(data, catalog);
            statistics.Init(data, catalog, progress);
            upgrades.Init(data, catalog, () =>
            {
                store.Save(progress);
                // It may be behind.
                collection.Refresh();
            }, sound);

            hud.TabToggled += open => sound.Play(open ? Effect.ShopOpen : Effect.ShopClose);
            enemyNotice.Shown += () => sound.Play(Effect.EnemyNew);

            // Whatever the scene was saved with, the game starts in the menu.
            settings.Close();
            upgrades.Close();
            upgrades.ShowDevButtons(false);
            collection.Close();
            statistics.Close();
            ranking.Close();
            eventScreen.Close();
            newCatNotice.Hide();
            storyScreen.Init(story);
            guide.Close();
            turnNotice.SetActive(false);
            quitButton.SetActive(!Browser.IsWeb);
            ShowMenu();
            if (!skipsStart)
                StartCoroutine(startScreens.Play());
            else
                startScreens.gameObject.SetActive(false);
            skipsStart = false;
        }

        private void OnApplicationQuit() => store.Save(progress);

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
                SaveBeforeLeaving();
            // Another device may have played meanwhile.
            else if (session == null)
                cloud?.Recheck();
            sendsSoon = true;
            // The browser stops the game, but not what already sounds.
            if (Browser.IsWeb)
                AudioListener.volume = hasFocus ? 1f : 0f;
        }

        private void OnApplicationPause(bool isPaused)
        {
            if (isPaused)
                SaveBeforeLeaving();
        }

        private void SaveBeforeLeaving()
        {
            store.Save(progress);
            if (Browser.IsWeb && cloud?.LastWord(ProgressStore.TextOf(progress)) is CloudMessage last)
                Cloud.SendLast(last);
        }

        private bool IsPaused => dialog.IsOpen || newCatNotice.IsOpen || collection.IsOpen || upgrades.IsOpen || settings.IsOpen;

        private void Update()
        {
            TouchMode.Refresh();
            Browser.Refresh();
            RefreshCloud();
            Keyboard keyboard = Keyboard.current;
            bool escape = keyboard != null && keyboard.escapeKey.wasPressedThisFrame;
            // On any screen, so it goes before what stops the rest.
            if (keyboard != null && keyboard.f11Key.wasPressedThisFrame)
                SetFullScreen(!Screen.fullScreen);
            // The screen is too narrow for the map. Everything waits, also the scenes of the story.
            bool isUpright = TouchMode.IsPhone && Screen.height > Screen.width;
            if (turnNotice.activeSelf != isUpright)
                turnNotice.SetActive(isUpright);
            if (isUpright || Browser.IsShowing)
            {
                StopActions();
                return;
            }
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
            else if (escape && ranking.IsOpen)
            {
                ranking.Close();
                escape = false;
            }
            else if (escape && eventScreen.IsOpen)
            {
                eventScreen.Close();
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

            if (Browser.IsWeb && Time.unscaledTime - savedAt >= saveEvery)
            {
                savedAt = Time.unscaledTime;
                store.Save(progress);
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
            hud.Refresh(session, Speeds[IsHeld ? StoppedSpeed : speed].code, board.Selected, dragged, aiming, waitsForProp,
                phaseStart.IsWaiting ? phaseStart.TimeLeft : (float?)null, IsDraggingFromShop && leftShop);
            if (tutorial == null)
                devTools.Refresh(session);
            else
                guide.Refresh(dialog.IsOpen || settings.IsOpen || upgrades.IsOpen && !tutorial.IsInTree, boardCamera.View);
            if (!IsPaused)
                ReadPointer(pointer);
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

        private bool IsDraggingFromShop => dragged != null && IsTouch;

        /// <summary>Whether it is a finger, and not the mouse, what moves now.</summary>
        private static bool IsTouch => Pointer.current is Touchscreen;

        /// <summary>Whether there is something of the interface there. The one of Unity follows the pointer, which a finger leaves without when it goes up.</summary>
        private static bool IsOverInterface(Vector2 screen)
        {
            Hits.Clear();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = screen }, Hits);
            return Hits.Count > 0;
        }

        private static readonly List<RaycastResult> Hits = new List<RaycastResult>();

        /// <param name="screen">Where the pointer is, in pixels.</param>
        private void ReadPointer(Vector2 screen)
        {
            Pointer pointer = Pointer.current;
            if (pointer == null)
                return;
            bool overInterface = IsTouch ? IsOverInterface(screen) : EventSystem.current.IsPointerOverGameObject();
            // The finger would hide it. While it may be only a tap, everything stays where it is.
            if (IsTouch && (dragged != null || leftItsCell && (movedTroop != null || movedProp >= 0)))
            {
                leftShop |= !overInterface;
                screen.y = TouchRules.Lift(screen.y, lift * Screen.height);
                overInterface |= IsOverInterface(screen);
            }
            Vector2 position = boardCamera.ScreenToBoard(screen);
            var cell = new Cell(Mathf.RoundToInt(position.x), Mathf.RoundToInt(position.y));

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
            else if (IsTouch && !leftShop)
            {
                hud.TapTip(dragged);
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
            if (IsTouch)
            {
                AimWithFinger(pointer, position, overInterface);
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

        /// <summary>It lands where the finger goes up. Without a right button, going up over the interface keeps it for later.</summary>
        private void AimWithFinger(Pointer pointer, Vector2 position, bool overInterface)
        {
            if (pointer.press.isPressed)
            {
                aims |= !overInterface;
                if (aims && !overInterface)
                    board.ShowAim(position, session.AbilityOf(aiming).radius);
                return;
            }
            if (aims && !overInterface)
            {
                session.UseAbility(aiming, new Point(position.x, position.y));
                aiming = null;
            }
            aims = false;
        }

        public void UseAbility() => UseAbilityOf(board.Selected);

        /// <param name="troop">The selected one, or the one of a card of the abilities.</param>
        private void UseAbilityOf(Troop troop)
        {
            // The same button cancels it on a touch screen.
            if (aiming != null && aiming == troop && TouchMode.IsOn)
            {
                aiming = null;
                return;
            }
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
            aims = false;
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
            ReadFingers();
            float unit = canvas.scaleFactor / Screen.height;
            boardCamera.Refresh(hud.TopHeight * unit, hud.ShopHeight * unit, notches, pointer);
        }

        /// <summary>One finger moves the map and two of them also change the zoom, unless they are dragging something else.</summary>
        private void ReadFingers()
        {
            int now = 0;
            Vector2 middle = Vector2.zero;
            float distance = 0f;
            if (Touchscreen.current != null && !IsPaused && dragged == null && aiming == null && centeredTroop == null && !leftItsCell)
            {
                Vector2 first = Vector2.zero;
                foreach (TouchControl touch in Touchscreen.current.touches)
                {
                    if (!touch.press.isPressed || IsOverInterface(touch.startPosition.ReadValue()))
                        continue;
                    Vector2 place = touch.position.ReadValue();
                    if (now++ == 0)
                    {
                        first = middle = place;
                        continue;
                    }
                    middle = (first + place) / 2f;
                    distance = Vector2.Distance(first, place);
                    break;
                }
            }
            if (now == 2 && fingers != 2)
                StopActions();
            // One that may be about to drag a cat or an obstacle does not move the map.
            bool isHeld = now == 1 && (movedTroop != null || movedProp >= 0);
            if (now > 0 && now == fingers && !isHeld)
                boardCamera.Slide(finger, middle, now == 2 && spread > 1f && distance > 1f ? distance / spread : 1f);
            fingers = now;
            finger = middle;
            spread = distance;
        }

        private void PickTroop(TroopData troop)
        {
            leftShop = false;
            if (!session.CanBuy(troop) || tutorial != null && !tutorial.Offers(troop))
            {
                if (TouchMode.IsOn)
                    hud.TapTip(troop);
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

        /// <summary>From the screen of the events. The run has a name to go under.</summary>
        public void PlayEvent()
        {
            if (cloud == null || events?.OpenEvent == null)
                return;
            if (cloud.Name == null)
            {
                eventScreen.Close();
                OpenAccount();
                return;
            }
            StartEvent();
        }

        /// <summary>It can be over by the time that the player wants another try. Then the screen tells how it ended.</summary>
        private void StartEvent()
        {
            EventInfo open = events.OpenEvent;
            if (open.left <= Time.realtimeSinceStartup - eventsAt)
            {
                if (session == null)
                    OpenEvents();
                else
                    ShowMenu();
                return;
            }
            eventScreen.Close();
            Tell(story.SceneAt(StoryScene.Run), () =>
            {
                eventNumber = open.number;
                Enter(GameSession.ForEvent(data, open.seed, open.cats));
                hud.Announce(Texts.Get("evento.aviso"));
            });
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
            hud.LockCards(session.Progress, session.IsEvent);
            hud.Follow(tutorial);
            WaitToStart();
            explainedSleep = explainedDistraction = false;
            StopActions();
            menu.SetActive(false);
            hud.Visible = true;
            // In an event everybody has the same.
            devTools.Visible = tutorial == null && !session.IsEvent;
            boardCamera.ResetZoom();
            board.Show(session, data);
        }

        private string SeedText => RunSeed.Format(data.run.generation, session.Seed);

        /// <summary>Asks for the seed of an earlier run, to play it again as practice.</summary>
        public void OpenSeed() => dialog.Ask("seed.titulo", "seed.ayuda", "seed.ejemplo", true,
            ("menu.jugar", PlaySeed), ("seed.pegar", PasteSeed), ("menu.volver", dialog.Close));

        private void PasteSeed()
        {
            if (Browser.IsWeb)
                Browser.AskText(Texts.Get("seed.titulo"), Texts.Get("partida.aceptar"), Texts.Get("menu.volver"), text => dialog.Answer = text.Trim().ToUpperInvariant());
            else
                dialog.Answer = GUIUtility.systemCopyBuffer;
        }

        /// <summary>From the settings of the main menu: the progress as a text, to keep it or to take it to another device.</summary>
        private void OpenProgressCode()
        {
            settings.Close();
            dialog.Open("partida.titulo", "partida.detalle", null,
                ("partida.copiar", CopyProgress), ("partida.cargar", PasteProgress), ("menu.volver", dialog.Close));
        }

        private void CopyProgress()
        {
            string code = ProgressStore.CodeOf(progress);
            if (Browser.IsWeb)
            {
                Browser.ShowText(Texts.Get("partida.titulo"), code, Texts.Get("partida.copiar"), Texts.Get("menu.volver"));
                return;
            }
            GUIUtility.systemCopyBuffer = code;
            dialog.SetDetail("partida.copiada");
        }

        private void PasteProgress()
        {
            if (Browser.IsWeb)
                Browser.AskText(Texts.Get("partida.cargar"), Texts.Get("partida.aceptar"), Texts.Get("menu.volver"), ReadProgress);
            else
                ReadProgress(GUIUtility.systemCopyBuffer);
        }

        /// <summary>Asks before it replaces anything. The main option is the safe one.</summary>
        private void ReadProgress(string code)
        {
            if (ProgressStore.TryRead(code, data, out Progress other, out bool isLater))
                dialog.Open("partida.sustituir", "partida.sustituir_detalle", null, ("reinicio.cancelar", dialog.Close), ("partida.cargar", () => LoadProgress(other)));
            else
                dialog.SetDetail(isLater ? "partida.otra_version" : "partida.no_valida");
        }

        // Many screens hold the progress of before, so the game starts again with the new one.
        private void LoadProgress(Progress other)
        {
            store.Replace(other);
            // Until then this still has the progress of before, which must not go to the server.
            cloud = null;
            skipsStart = true;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        /// <summary>Once in each visit, and only if there is something to lose.</summary>
        private void WarnMayForget()
        {
            if (saidMayForget || !progress.HasPlayed)
                return;
            if (!Browser.MayForget)
            {
                OfferPlayer();
                return;
            }
            saidMayForget = true;
            if (cloud?.Name != null)
                dialog.Open("iphone.titulo", "iphone.jugador", new object[] { cloud.Name }, ("dormido.entendido", dialog.Close));
            else if (cloud != null)
                dialog.Open("iphone.titulo", "iphone.elegir", null, ("jugador.elegir", AskNewName), ("partida.copiar", CopyProgress), ("dormido.entendido", dialog.Close));
            else
                dialog.Open("iphone.titulo", "iphone.detalle", null, ("partida.copiar", CopyProgress), ("dormido.entendido", dialog.Close));
        }

        // ---- The server

        private void RefreshCloud()
        {
            account.Refresh(cloud);
            if (rankingButton.activeSelf != (cloud != null))
                rankingButton.SetActive(cloud != null);
            if (eventButton.activeSelf != (cloud != null))
                eventButton.SetActive(cloud != null);
            if (cloud == null)
                return;
            if (ranksSoon && !cloud.IsBusy)
                AskRanking();
            RefreshEvents();
            const float soonest = 5f;
            float passed = Time.unscaledTime - sentAt;
            if (passed >= sendEvery || sendsSoon && passed >= soonest || sentAt == 0f)
            {
                sentAt = Time.unscaledTime;
                sendsSoon = false;
                cloud.Refresh(ProgressStore.TextOf(progress), progress.HasPlayed);
                eventRuns.Refresh();
            }
            // Never in the middle of a run or over another question.
            if (cloud.Found != null && session == null && !storyScreen.IsOpen && !IsPaused && !statistics.IsOpen && !ranking.IsOpen && !eventScreen.IsOpen)
                TakeFound();
        }

        /// <summary>Another device has gone further. If this one has too, the player chooses.</summary>
        private void TakeFound()
        {
            CloudMessage found = cloud.Found;
            if (!ProgressStore.TryReadText(found.save, data, out Progress other, out bool isLater))
            {
                // Nothing else goes to the server until the game starts again, so that it does not cover what is there.
                cloud = null;
                dialog.Open("jugador.nombre", isLater ? "partida.otra_version" : "jugador.fallo", null, ("dormido.entendido", dialog.Close));
            }
            else if (!cloud.IsConflict(ProgressStore.TextOf(progress), progress.HasPlayed))
                TakeProgress(found, other);
            else
                dialog.Open("jugador.dos", "jugador.dos_detalle",
                    new object[] { progress.Statistics.Runs, progress.Wins, other.Statistics.Runs, other.Wins },
                    ("jugador.la_del_servidor", () => TakeProgress(found, other)),
                    ("jugador.la_de_aqui", () =>
                    {
                        cloud.KeepMine();
                        sendsSoon = true;
                        dialog.Close();
                    }));
        }

        private void TakeProgress(CloudMessage found, Progress other)
        {
            cloud.Take(found, ProgressStore.TextOf(other));
            LoadProgress(other);
        }

        /// <summary>Only once on each device, when there is already something to lose. The corner of the menu always offers it.</summary>
        private void OfferPlayer()
        {
            const string offeredKey = "offersPlayer";
            if (cloud == null || cloud.Name != null || Preferences.Get(offeredKey, 0) != 0)
                return;
            Preferences.Set(offeredKey, 1);
            Preferences.Save();
            OpenAccount();
        }

        // ---- The events

        /// <summary>From the main menu.</summary>
        public void OpenEvents()
        {
            if (cloud == null)
                return;
            eventScreen.Open();
            asksEvents = true;
        }

        private void RefreshEvents()
        {
            if (eventScreen.IsOld && !isAskingEvents)
                asksEvents = true;
            // Until the server has the progress it does not know who asks. What the player has just done goes first.
            if (asksEvents && !isAskingEvents && !cloud.IsBusy && !eventRuns.IsBusy)
            {
                asksEvents = false;
                isAskingEvents = true;
                eventRuns.Refresh(AskEvents);
            }
            if (session != null || storyScreen.IsOpen || startScreens.gameObject.activeSelf)
                return;
            if (takesSkins && cloud.IsUpToDate)
                TakeSkins();
            if (newSkins.Count > 0 && !IsPaused && !statistics.IsOpen && !ranking.IsOpen && !eventScreen.IsOpen)
            {
                SkinData skin = newSkins.Dequeue();
                newCatNotice.Open(skin, catalog.SkinOf(skin).Plain, catalog.CardColorOf(skin.troop));
            }
        }

        private void AskEvents()
        {
            if (this == null || cloud == null)
            {
                isAskingEvents = false;
                return;
            }
            CloudSync asked = cloud;
            string player = cloud.Name;
            cloud.AskEvents((status, answer) =>
            {
                isAskingEvents = false;
                // The game may have started again with another progress.
                if (this == null || cloud != asked)
                    return;
                // What it says of the player is about the one of before.
                if (cloud.Name != player)
                {
                    asksEvents = true;
                    return;
                }
                // A server of before the events has none.
                if (status == 200 || status == 404)
                {
                    events = answer;
                    eventsAt = Time.realtimeSinceStartup;
                    takesSkins = true;
                }
                if (eventScreen.IsOpen)
                    eventScreen.Show(status == 200 || status == 404 ? answer : null, cloud.Name == null ? null : PlayerName.WithoutTag(cloud.Name), eventsAt);
            });
        }

        /// <summary>Puts what the player has won in their collection.</summary>
        private void TakeSkins()
        {
            takesSkins = false;
            foreach (string id in events.skins ?? new string[0])
                // One of a later version waits until the player has that version.
                if (data.Skin(id) is SkinData skin && progress.AddSkin(id))
                    newSkins.Enqueue(skin);
            if (newSkins.Count == 0)
                return;
            store.Save(progress);
            sendsSoon = true;
        }

        /// <summary>From the collection: the next look that the player has for a cat, and then its own one again.</summary>
        private void ChangeSkin(TroopData type)
        {
            SkinData[] owned = Array.FindAll(data.skins, s => s.troop == type.id && progress.HasSkin(s));
            int next = Array.IndexOf(owned, progress.SkinOf(type.id, data)) + 1;
            progress.Wear(type.id, next < owned.Length ? owned[next] : null, data);
            store.Save(progress);
            sendsSoon = true;
            catalog.Wear(progress, data);
            collection.Refresh();
            hud.RefreshPictures();
        }

        /// <summary>Keeps what this run is worth in its event, which goes to the server with the next <see cref="RefreshCloud"/>.</summary>
        private void KeepEventRun()
        {
            if (session == null || !session.IsEvent || eventRuns == null)
                return;
            eventRuns.Add(eventNumber, session.EventResult);
            sendsSoon = true;
        }

        // ---- The ranking

        /// <summary>From the main menu.</summary>
        public void OpenRanking()
        {
            if (cloud == null)
                return;
            ranking.Open();
            SendForRanking();
        }

        /// <summary>The server works out the ranking from the progress that it has, so it gets this one first.</summary>
        private void SendForRanking()
        {
            sentAt = Time.unscaledTime;
            cloud.Refresh(ProgressStore.TextOf(progress), progress.HasPlayed);
            ranksSoon = true;
        }

        private void AskRanking()
        {
            ranksSoon = false;
            CloudSync asked = cloud;
            cloud.AskRanking((status, answer) =>
            {
                // The game may have started again with another progress, or the player may have left the screen.
                if (this == null || cloud != asked || !ranking.IsOpen || ranksSoon)
                    return;
                ranking.Show(status == 200 ? answer : null, data, progress, cloud.Name == null ? null : PlayerName.WithoutTag(cloud.Name));
            });
        }

        /// <summary>From the button of the ranking.</summary>
        public void ChooseRanking()
        {
            if (cloud == null || ranksSoon)
                return;
            if (cloud.Name == null)
            {
                ranking.Close();
                OpenAccount();
                return;
            }
            SetRanking(progress.Ranking == RankingChoice.WithName ? RankingChoice.Anonymous : RankingChoice.WithName);
            OpenRanking();
        }

        private void SetRanking(RankingChoice choice)
        {
            progress.Ranking = choice;
            store.Save(progress);
            sendsSoon = true;
        }

        /// <summary>Until they answer they are anonymous. It only asks whoever has something to show.</summary>
        /// <param name="left">The run that they leave, or null.</param>
        private void OfferRanking(GameSession left)
        {
            if (askedRanking || dialog.IsOpen || cloud?.Name == null || !progress.AsksRanking(left))
                return;
            askedRanking = true;
            dialog.Open("ranking.titulo", "ranking.pregunta", new object[] { PlayerName.WithoutTag(cloud.Name) },
                ("ranking.con_nombre", () => AnswerRanking(RankingChoice.WithName)), ("ranking.como_anonimo", () => AnswerRanking(RankingChoice.Anonymous)));
        }

        private void AnswerRanking(RankingChoice choice)
        {
            dialog.Close();
            SetRanking(choice);
            OpenRanking();
        }

        /// <summary>From the corner of the main menu.</summary>
        public void OpenAccount()
        {
            if (cloud == null)
                return;
            if (cloud.Name == null)
            {
                dialog.Open("jugador.nombre", "jugador.para_que", null,
                    ("jugador.elegir", AskNewName), ("jugador.ya_tengo", AskPlayer), ("menu.volver", dialog.Close));
                return;
            }
            var options = new List<(string, Action)> { ("jugador.notas", CopyPlayer) };
            options.Add((AccountBox.IsHidden ? "jugador.mostrar" : "jugador.ocultar", HidePlayer));
            options.Add(("jugador.otro", AskPlayer));
            options.Add(("menu.volver", dialog.Close));
            dialog.Open("jugador.nombre", "jugador.detalle", new object[] { AccountBox.IsHidden ? AccountBox.Hide(cloud.Name) : cloud.Name }, options.ToArray());
        }

        private void HidePlayer()
        {
            AccountBox.IsHidden = !AccountBox.IsHidden;
            OpenAccount();
        }

        /// <summary>A phone with the web version offers its apps, such as the notes. Everywhere else it goes to the clipboard.</summary>
        private void CopyPlayer()
        {
            if (Browser.IsWeb)
            {
                Browser.ShowText(Texts.Get("jugador.nombre"), cloud.Name, Texts.Get("jugador.notas"), Texts.Get("menu.volver"),
                    Texts.Get("jugador.nota", cloud.Name), Texts.Get("jugador.copiado"));
                return;
            }
            GUIUtility.systemCopyBuffer = cloud.Name;
            dialog.SetDetail("jugador.copiado");
        }

        private void AskNewName()
        {
            if (Browser.IsWeb)
            {
                dialog.Open("jugador.elegir", "jugador.reglas", null, ("jugador.escribir", () => AskInPage("jugador.elegir", CreatePlayer)), ("menu.volver", OpenAccount));
                return;
            }
            dialog.Ask("jugador.elegir", "jugador.reglas", "jugador.ejemplo", false,
                ("partida.aceptar", () => CreatePlayer(dialog.Answer)), ("menu.volver", OpenAccount));
        }

        /// <summary>The player writes in the page, and not in the game, because phones only open their keyboard for it.</summary>
        private static void AskInPage(string titleCode, Action<string> answered) =>
            Browser.AskText(Texts.Get(titleCode), Texts.Get("partida.aceptar"), Texts.Get("menu.volver"), answered);

        private void CreatePlayer(string name)
        {
            dialog.SetDetail("jugador.esperando");
            cloud.Create(name, ProgressStore.TextOf(progress), status =>
            {
                if (status == 201)
                    // Only if the player is still there. The corner shows the name anyway.
                    OpenIfWaiting(OpenAccount);
                else
                    OpenIfWaiting(() => dialog.SetDetail(status == 422 ? "jugador.reglas_mal" : status == 409 ? "jugador.repetido" : ProblemOf(status)));
            });
        }

        private void OpenIfWaiting(Action action)
        {
            // The answer can also come when the game has already started again with another progress.
            if (this != null && cloud != null && session == null && dialog.IsOpen)
                action();
        }

        private static string ProblemOf(int status) => status == 429 ? "jugador.espera" : status == 423 ? "jugador.bloqueado" : "jugador.fallo";

        /// <summary>It also takes the long codes of before, so that whoever has one does not need to know where else it goes.</summary>
        private void AskPlayer()
        {
            if (Browser.IsWeb)
            {
                dialog.Open("jugador.ya_tengo", "jugador.cargar", null, ("jugador.escribir", () => AskInPage("jugador.ya_tengo", LookForPlayer)), ("menu.volver", OpenAccount));
                return;
            }
            dialog.Ask("jugador.ya_tengo", "jugador.cargar", "jugador.ejemplo_etiqueta", false,
                ("partida.aceptar", () => LookForPlayer(dialog.Answer)), ("seed.pegar", () => LookForPlayer(GUIUtility.systemCopyBuffer)), ("menu.volver", OpenAccount));
        }

        private void LookForPlayer(string text)
        {
            if (!PlayerName.TryRead(text, out string name, out string tag))
            {
                if (ProgressStore.TryRead(text, data, out _, out _))
                    ReadProgress(text);
                else
                    dialog.SetDetail("jugador.sin_etiqueta");
                return;
            }
            dialog.SetDetail("jugador.esperando");
            cloud.Look(name, tag, (status, found) => OpenIfWaiting(() =>
            {
                if (status != 200)
                    dialog.SetDetail(status == 404 ? "jugador.no_existe" : ProblemOf(status));
                else if (!ProgressStore.TryReadText(found.save, data, out Progress other, out bool isLater))
                    dialog.SetDetail(isLater ? "partida.otra_version" : "jugador.fallo");
                // What is here is also in the server, under the name of before, unless the player had none.
                else if (!progress.HasPlayed || cloud.IsSaved(ProgressStore.TextOf(progress)))
                    TakeProgress(found, other);
                else
                    dialog.Open("partida.sustituir", "jugador.sustituir", new object[] { PlayerName.Format(found.name, found.tag) },
                        ("reinicio.cancelar", dialog.Close), ("partida.cargar", () => TakeProgress(found, other)));
            }));
        }

        private void PlaySeed()
        {
            SeedCheck check = RunSeed.Read(dialog.Answer, data.run.generation, out int seed);
            if (check == SeedCheck.Valid)
                StartRun(seed, true);
            else
                dialog.SetDetail(check == SeedCheck.OtherGeneration ? "seed.otra_version" : "seed.no_valida");
        }

        private void ShowMenu() => Tell(story.BeforeMenu(session), OpenMenu);

        private void OpenMenu()
        {
            dialog.Close();
            // Leaving the run ends it.
            if (tutorial == null)
                session?.Rank();
            KeepEventRun();
            GameSession left = session;
            board.Clear();
            session = null;
            StopActions();
            store.Save(progress);
            hud.Visible = false;
            devTools.Visible = false;
            menu.SetActive(true);
            sendsSoon = true;
            recordBox.SetActive(progress.Record > 0);
            record.Set("menu.record", progress.Record);
            WarnMayForget();
            OfferRanking(left);
            // To see how it has gone.
            if (left != null && left.IsEvent && !dialog.IsOpen)
                OpenEvents();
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
            dialog.Open("pausa.titulo", session.IsEvent ? "evento.partida" : session.IsPractice ? "seed.practica" : null, null,
                ("pausa.continuar", dialog.Close), ("menu.coleccion", OpenCollection), ("menu.ajustes", OpenSettings), ("menu.principal", ShowMenu));
            ShowSeed();
        }

        /// <summary>That of an event stays hidden, so that nobody practises it apart.</summary>
        private void ShowSeed()
        {
            if (!session.IsEvent)
                dialog.ShowSeed(SeedText);
        }

        // Both open over the screen that is there, so closing them returns to it.
        public void OpenCollection() => collection.Open();

        /// <summary>Only from the main menu.</summary>
        public void OpenStatistics() => statistics.Open();

        public void OpenSettings() => ShowSettings(Screen.fullScreen);

        private void ShowSettings(bool fullScreen)
        {
            var options = new List<(string, Action)> { ("menu.idioma", NextLanguage) };
            // An iPhone has none, and on the others the page of the game already fills the screen.
            if (!TouchMode.IsPhone)
                options.Add((fullScreen ? "ajustes.pantalla_completa" : "ajustes.ventana", () => SetFullScreen(!fullScreen)));
            // During a run it would lose it.
            if (session == null)
                options.Add(("partida.titulo", OpenProgressCode));
            options.Add(("menu.volver", settings.Close));
            settings.OpenPlain("menu.ajustes", options.ToArray());
            settings.ShowVolumes();
        }

        private void SetFullScreen(bool fullScreen)
        {
            // A page has no window of its own.
            if (Browser.IsWeb)
                Screen.fullScreen = fullScreen;
            // The editor would change the size of its Game view.
            else if (!Application.isEditor)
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
            sendsSoon = true;
            KeepEventRun();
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

        /// <summary>The same points that the ranking shows, also in the runs that do not count for it.</summary>
        private void ShowScore() => dialog.ShowScore(data.ranking.TotalOf(session.Result));

        private string EndlessDetail() =>
            session.IsEvent ? "fin.infinito_evento" : session.IsPractice ? "fin.infinito_practica" : session.IsNewRecord ? "fin.infinito_record" : "fin.infinito_detalle";

        private void OpenVictory()
        {
            int seed = session.Seed;
            if (session.IsEvent)
                dialog.Open("fin.victoria_titulo", "evento.victoria", new object[] { session.PhaseCount }, ("fin.seguir", StartEndless),
                    ("evento.otro_intento", StartEvent), ("menu.principal", ShowMenu));
            else if (session.IsPractice)
                dialog.Open("fin.victoria_titulo", "fin.victoria_detalle", new object[] { session.PhaseCount }, ("fin.seguir", StartEndless),
                    ("seed.repetir", () => StartRun(seed, true)), ("fin.partida_nueva", StartRun), ("menu.principal", ShowMenu));
            else
                dialog.Open("fin.victoria_titulo", "fin.victoria_detalle", new object[] { session.PhaseCount }, ("fin.seguir", StartEndless),
                    ("fin.jugar_otra_vez", StartRun), ("menu.principal", ShowMenu));
            ShowScore();
            ShowSeed();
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
            if (session.IsEvent)
                dialog.Open(titleCode, detailCode, detailArgs, ("evento.otro_intento", StartEvent), ("menu.principal", ShowMenu));
            else if (session.IsPractice)
                dialog.Open(titleCode, detailCode, detailArgs, ("seed.repetir", () => StartRun(seed, true)),
                    ("fin.partida_nueva", StartRun), ("menu.principal", ShowMenu));
            else
                dialog.Open(titleCode, detailCode, detailArgs,
                    ("fin.jugar_otra_vez", StartRun), ("menu.principal", ShowMenu));
            ShowScore();
            ShowSeed();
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
            if (enemy.IsBoss || string.IsNullOrEmpty(enemy.Data.detailKey) || !(tutorial != null ? session.Progress : progress).MeetEnemy(enemy.Data.id))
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
            hud.LockCards(progress, false);
            store.Save(progress);
        }

        /// <summary>Asks first: a player who finds the yellow buttons could lose everything by accident. The main option is the safe one.</summary>
        public void ResetAll()
        {
            StopActions();
            dialog.Open("reinicio.titulo", "reinicio.detalle", null, ("reinicio.cancelar", dialog.Close), ("reinicio.borrar", ResetProgress));
        }

        /// <summary>
        /// The run ends too, because its cats and its money come from before, and what it did would go to the new progress. The game
        /// starts again, as with the progress of another device, so no screen keeps anything. The settings stay as they are.
        /// </summary>
        private void ResetProgress()
        {
            progress.ResetAll();
            cloud?.Erase();
            LoadProgress(progress);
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
