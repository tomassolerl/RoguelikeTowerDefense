using System;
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
        [SerializeField] private Dialog dialog;
        [SerializeField] private Dialog settings;
        [SerializeField] private UpgradesScreen upgrades;
        [SerializeField] private StartScreens startScreens;

        private GameData data;
        private GameSession session;
        private ProgressStore store;
        private Progress progress;
        private int speed;
        private TroopData dragged;
        /// <summary>The troop whose ability waits for the player to choose where it lands.</summary>
        private Troop aiming;

        private void Awake()
        {
            data = JsonUtility.FromJson<GameData>(Resources.Load<TextAsset>("Data/balance").text);
            store = new ProgressStore();
            progress = store.Load(data.troops);

            board.Init(JsonUtility.FromJson<SceneryLooks>(Resources.Load<TextAsset>("Data/scenery").text));
            boardCamera.Init(data.run.gridWidth, data.run.gridHeight);
            hud.Init(data, catalog, PickTroop);
            devTools.Init(data.phases[0].waves.Length);
            upgrades.Init(data, catalog, () => store.Save(progress));

            // Whatever the scene was saved with, the game starts in the menu.
            settings.Close();
            upgrades.Close();
            ShowMenu();
            StartCoroutine(startScreens.Play());
        }

        private void OnApplicationQuit() => store.Save(progress);

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
                store.Save(progress);
        }

        private bool IsPaused => dialog.IsOpen || upgrades.IsOpen || settings.IsOpen;

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            bool escape = keyboard != null && keyboard.escapeKey.wasPressedThisFrame;
            if (escape && upgrades.IsOpen)
            {
                upgrades.Close();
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
                if (!IsPaused)
                    session.Advance(Time.deltaTime * Speeds[speed].scale);
            }
            else if (escape && dialog.IsOpen && !IsAtMilestone)
            {
                dialog.Close();
            }

            RefreshCamera(pointer);
            board.Refresh();
            hud.Refresh(session, Speeds[speed].code, board.Selected, aiming != null);
            devTools.Refresh(session);
            if (!IsPaused)
                ReadPointer(boardCamera.ScreenToBoard(pointer));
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
            if (keyboard.spaceKey.wasPressedThisFrame)
                ChangeSpeed();
            if (keyboard.tKey.wasPressedThisFrame)
                hud.ToggleShop();
            if (keyboard.dKey.wasPressedThisFrame)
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

            if (dragged == null)
            {
                if (pointer.press.wasPressedThisFrame && !overInterface)
                    board.Selected = FindTroop(cell);
                return;
            }

            if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
            {
                dragged = null;
                return;
            }

            bool allowed = !overInterface && session.CanPlace(dragged, cell);
            if (pointer.press.isPressed)
            {
                board.ShowPreview(dragged, allowed ? new Vector2(cell.x, cell.y) : position, allowed);
                return;
            }
            if (allowed)
                session.PlaceTroop(dragged, cell);
            dragged = null;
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
            if (IsPaused || board.Selected == null)
                return;
            StopActions();
            upgrades.Open(session, board.Selected);
        }

        public void SellTroop()
        {
            if (IsPaused || board.Selected == null || !session.Sell(board.Selected))
                return;
            StopActions();
            board.Selected = null;
        }

        private void StopActions()
        {
            dragged = null;
            aiming = null;
        }

        private Troop FindTroop(Cell cell)
        {
            foreach (Troop troop in session.Troops)
                if (troop.Cell.Equals(cell))
                    return troop;
            return null;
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
            if (!session.CanBuy(troop))
                return;
            board.Selected = null;
            aiming = null;
            dragged = troop;
        }

        public void ChangeSpeed() => speed = (speed + 1) % Speeds.Length;

        public void StartRun() => StartRun(RunSeed.New(), false);

        private void StartRun(int seed, bool isPractice)
        {
            dialog.Close();
            session = new GameSession(data, seed, progress, isPractice);
            session.StateChanged += OnStateChanged;
            session.UnlockReached += (troop, tier) => hud.Announce(Texts.Get("mejora.nueva", Texts.Get(troop.nameKey), tier));
            Debug.Log("Run seed: " + SeedText + ". Map of " + session.Phase.id + ": " + session.MapSeed);
            speed = 0;
            StopActions();
            menu.SetActive(false);
            hud.Visible = true;
            devTools.Visible = true;
            boardCamera.ResetZoom();
            board.Show(session, data);
            if (isPractice)
                hud.Announce(Texts.Get("seed.aviso"));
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

        private void CopySeed()
        {
            GUIUtility.systemCopyBuffer = SeedText;
            dialog.SetDetail("seed.copiada", SeedText);
        }

        private void ShowMenu()
        {
            dialog.Close();
            board.Clear();
            session = null;
            StopActions();
            store.Save(progress);
            hud.Visible = false;
            devTools.Visible = false;
            menu.SetActive(true);
        }

        public void OpenPause()
        {
            StopActions();
            dialog.Open("pausa.titulo", session.IsPractice ? "seed.valor_practica" : "seed.valor", new object[] { SeedText },
                ("pausa.continuar", dialog.Close), ("seed.copiar", CopySeed), ("menu.mejoras", OpenUpgrades), ("menu.ajustes", OpenSettings),
                ("menu.principal", ShowMenu));
        }

        // Both open over the screen that is there, so closing them returns to it.
        public void OpenUpgrades() => upgrades.Open(progress);

        public void OpenSettings() => ShowSettings(Screen.fullScreen);

        private void ShowSettings(bool fullScreen) => settings.Open("menu.ajustes", null, null,
            ("menu.idioma", NextLanguage),
            (fullScreen ? "ajustes.pantalla_completa" : "ajustes.ventana", () =>
            {
                // Unity changes it at the end of the frame.
                Screen.fullScreen = !fullScreen;
                ShowSettings(!fullScreen);
            }),
            ("menu.volver", settings.Close));

        private void OnStateChanged(SessionState state)
        {
            store.Save(progress);
            if (state == SessionState.Waiting || state == SessionState.Fighting)
                return;

            StopActions();
            if (state == SessionState.PhaseCleared)
                dialog.Open("fin.fase_titulo", "fin.fase_detalle", new object[0],
                    ("fin.siguiente_fase", StartNextPhase), ("menu.principal", ShowMenu));
            else if (state == SessionState.Won)
                OpenEnd("fin.victoria_titulo", "fin.victoria_detalle", session.PhaseCount, SeedText);
            else
                OpenEnd(session.BossEscaped ? "fin.derrota_jefe" : "fin.derrota_titulo", "fin.derrota_detalle", session.PhaseIndex + 1, session.WaveIndex + 1, SeedText);
        }

        private void OpenEnd(string titleCode, string detailCode, params object[] detailArgs)
        {
            int seed = session.Seed;
            if (session.IsPractice)
                dialog.Open(titleCode, detailCode, detailArgs, ("seed.repetir", () => StartRun(seed, true)),
                    ("fin.partida_nueva", StartRun), ("seed.copiar", CopySeed), ("menu.principal", ShowMenu));
            else
                dialog.Open(titleCode, detailCode, detailArgs,
                    ("fin.jugar_otra_vez", StartRun), ("seed.copiar", CopySeed), ("menu.principal", ShowMenu));
        }

        private void StartNextPhase()
        {
            dialog.Close();
            session.StartNextPhase();
            ShowNewMap();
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
            session.SkipToLastWave();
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
            ShowNewMap();
        }

        public void RepeatMap()
        {
            StopActions();
            session.ChangeMap(devTools.MapToRepeat(session));
            ShowNewMap();
        }

        public void AddMoney() => session.AddMoney(DevTools.Money);

        public void UnlockUpgrades() => session.AllUnlocked = true;

        public void Quit() => Application.Quit();

        private static void NextLanguage()
        {
            int next = Array.IndexOf(Texts.Languages, Texts.Language) + 1;
            Texts.Language = Texts.Languages[next % Texts.Languages.Length];
        }
    }
}
