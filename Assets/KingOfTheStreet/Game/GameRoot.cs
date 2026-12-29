using System;
using System.Collections;
using KingOfTheStreet.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace KingOfTheStreet.Game
{
    /// <summary>Entry point of the Main scene: joins the rules, the map, the interface and the controls.</summary>
    public sealed class GameRoot : MonoBehaviour
    {
        private static readonly (string code, float scale)[] Speeds =
        {
            ("velocidad.lento", 1f),
            ("velocidad.rapido", 2f),
            ("velocidad.parado", 0f)
        };

        private GameData data;
        private GameSession session;
        private BoardView board;
        private BoardCamera boardCamera;
        private Canvas canvas;
        private Hud hud;
        private Dialog dialog;
        private Dialog settings;
        private UpgradesScreen upgrades;
        private ProgressStore store;
        private Progress progress;
        private GameObject menu;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private DevTools devTools;
#endif
        private int speed;
        private TroopData dragged;
        /// <summary>The troop whose ability waits for the player to choose where it lands.</summary>
        private Troop aiming;

        private void Awake()
        {
            data = JsonUtility.FromJson<GameData>(Resources.Load<TextAsset>("Data/balance").text);
            store = new ProgressStore();
            progress = store.Load(data.troops);

            var view = new GameObject("Camera").AddComponent<Camera>();
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = new Color(0.2f, 0.16f, 0.22f);
            boardCamera = new BoardCamera(view, data.run.gridWidth, data.run.gridHeight);
            board = new GameObject("Board").AddComponent<BoardView>();

            CreateCanvas();
            hud = new Hud(canvas.transform, data, OpenPause, ChangeSpeed, PickTroop, UseAbility, OpenTroopUpgrades, SellTroop);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            devTools = new DevTools(canvas.transform, data.phases[0].waves.Length, SkipToLastWave, SkipPhase, AddMoney, UnlockUpgrades);
#endif
            menu = CreateMenu();
            dialog = new Dialog(canvas.transform);
            settings = new Dialog(canvas.transform);
            upgrades = new UpgradesScreen(canvas.transform, data, () => store.Save(progress));
            ShowMenu();
        }

        // The start screens cover the menu, which is already there when they go away.
        private IEnumerator Start() => StartScreens.Play(canvas.transform, data);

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
                return;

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

        private void UseAbility()
        {
            Troop troop = board.Selected;
            if (IsPaused || troop == null || !session.CanUseAbility(troop))
                return;
            if (session.AbilityOf(troop).aim == AbilityData.AimPoint)
                aiming = troop;
            else
                session.UseAbility(troop);
        }

        private void OpenTroopUpgrades()
        {
            if (IsPaused || board.Selected == null)
                return;
            StopActions();
            upgrades.Open(session, board.Selected);
        }

        private void SellTroop()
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
            boardCamera.Refresh(Hud.TopHeight * unit, Hud.ShopHeight * unit, notches, pointer);
        }

        private void PickTroop(TroopData troop)
        {
            if (!session.CanBuy(troop))
                return;
            board.Selected = null;
            aiming = null;
            dragged = troop;
        }

        private void ChangeSpeed() => speed = (speed + 1) % Speeds.Length;

        private void StartRun()
        {
            dialog.Close();
            session = new GameSession(data, Environment.TickCount, progress);
            session.StateChanged += OnStateChanged;
            session.UnlockReached += (troop, tier) => hud.Announce(Texts.Get("mejora.nueva", Texts.Get(troop.nameKey), tier));
            // With this number the same run can be repeated while looking for a bug.
            Debug.Log("Run seed: " + session.Seed);
            speed = 0;
            StopActions();
            menu.SetActive(false);
            hud.Visible = true;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            devTools.Visible = true;
#endif
            boardCamera.ResetZoom();
            board.Show(session, data);
        }

        private void ShowMenu()
        {
            dialog.Close();
            board.Clear();
            session = null;
            StopActions();
            store.Save(progress);
            hud.Visible = false;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            devTools.Visible = false;
#endif
            menu.SetActive(true);
        }

        private void OpenPause()
        {
            StopActions();
            dialog.Open("pausa.titulo", null, null,
                ("pausa.continuar", dialog.Close), ("menu.mejoras", OpenUpgrades), ("menu.ajustes", OpenSettings),
                ("menu.principal", ShowMenu));
        }

        // Both open over the screen that is there, so closing them returns to it.
        private void OpenUpgrades() => upgrades.Open(progress);

        private void OpenSettings() => ShowSettings(Screen.fullScreen);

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
                dialog.Open("fin.victoria_titulo", "fin.victoria_detalle", new object[] { session.PhaseCount },
                    ("fin.jugar_otra_vez", StartRun), ("menu.principal", ShowMenu));
            else
                dialog.Open("fin.derrota_titulo", "fin.derrota_detalle",
                    new object[] { session.PhaseIndex + 1, session.WaveIndex + 1 },
                    ("fin.jugar_otra_vez", StartRun), ("menu.principal", ShowMenu));
        }

        private void StartNextPhase()
        {
            dialog.Close();
            session.StartNextPhase();
            boardCamera.ResetZoom();
            board.Rebuild(data);
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private void SkipToLastWave()
        {
            StopActions();
            session.SkipToLastWave();
        }

        private void SkipPhase()
        {
            StopActions();
            session.SkipPhase();
            // Goes straight on, without the message between phases.
            if (session.State == SessionState.PhaseCleared)
                StartNextPhase();
        }

        private void AddMoney() => session.AddMoney(DevTools.Money);

        private void UnlockUpgrades() => session.AllUnlocked = true;
#endif

        private void CreateCanvas()
        {
            canvas = new GameObject("Canvas").AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            canvas.gameObject.AddComponent<GraphicRaycaster>();

            var events = new GameObject("Events").AddComponent<EventSystem>();
            // Otherwise Space would also press the last button that was clicked.
            events.sendNavigationEvents = false;
            events.gameObject.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
        }

        private GameObject CreateMenu()
        {
            var middle = new Vector2(0.5f, 0.5f);
            RectTransform area = UiFactory.Fill("Menu", canvas.transform);
            area.gameObject.AddComponent<Image>().color = UiFactory.Sand;
            UiFactory.Localized(UiFactory.Box("Title", area, middle, new Vector2(0f, 330f), new Vector2(1300f, 150f)),
                110, UiFactory.Ink, "menu.titulo");
            UiFactory.Picture(UiFactory.Box("Cat", area, middle, new Vector2(-560f, -60f), new Vector2(440f, 440f)), "basic_cat");
            UiFactory.Picture(UiFactory.Box("Mouse", area, middle, new Vector2(560f, -100f), new Vector2(360f, 360f)), "mouse");
            UiFactory.TextButton(UiFactory.Box("Play", area, middle, new Vector2(0f, 90f), new Vector2(480f, 110f)),
                "menu.jugar", StartRun);
            UiFactory.TextButton(UiFactory.Box("Upgrades", area, middle, new Vector2(0f, -30f), new Vector2(480f, 90f)),
                "menu.mejoras", OpenUpgrades);
            UiFactory.TextButton(UiFactory.Box("Settings", area, middle, new Vector2(0f, -135f), new Vector2(480f, 90f)),
                "menu.ajustes", OpenSettings);
            UiFactory.TextButton(UiFactory.Box("Quit", area, middle, new Vector2(0f, -240f), new Vector2(480f, 90f)),
                "menu.salir", Application.Quit);
            return area.gameObject;
        }

        private static void NextLanguage()
        {
            int next = Array.IndexOf(Texts.Languages, Texts.Language) + 1;
            Texts.Language = Texts.Languages[next % Texts.Languages.Length];
        }
    }
}
