using System;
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
        private GameObject menu;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private DevTools devTools;
#endif
        private int speed;
        private TroopData dragged;

        private void Awake()
        {
            data = JsonUtility.FromJson<GameData>(Resources.Load<TextAsset>("Data/balance").text);

            var view = new GameObject("Camera").AddComponent<Camera>();
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = new Color(0.2f, 0.16f, 0.22f);
            boardCamera = new BoardCamera(view, data.run.gridWidth, data.run.gridHeight);
            board = new GameObject("Board").AddComponent<BoardView>();

            CreateCanvas();
            hud = new Hud(canvas.transform, data, OpenPause, ChangeSpeed, PickTroop);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            devTools = new DevTools(canvas.transform, data.phases[0].waves.Length, SkipToLastWave, SkipPhase, AddMoney);
#endif
            menu = CreateMenu();
            dialog = new Dialog(canvas.transform);
            ShowMenu();
        }

        private void Update()
        {
            if (session == null)
                return;

            Vector2 pointer = Pointer.current != null ? Pointer.current.position.ReadValue() : Vector2.zero;
            if (!dialog.IsOpen)
            {
                ReadKeys();
                if (!dialog.IsOpen)
                    session.Advance(Time.deltaTime * Speeds[speed].scale);
            }
            else if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame && !IsAtMilestone)
            {
                dialog.Close();
            }

            RefreshCamera(pointer);
            board.Refresh();
            hud.Refresh(session, Speeds[speed].code);
            if (!dialog.IsOpen)
                ReadPointer(boardCamera.ScreenToBoard(pointer));
        }

        private bool IsAtMilestone => session.IsOver || session.State == SessionState.PhaseCleared;

        private void ReadKeys()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
                return;
            if (keyboard.escapeKey.wasPressedThisFrame)
                OpenPause();
            if (keyboard.spaceKey.wasPressedThisFrame)
                ChangeSpeed();
            if (keyboard.tKey.wasPressedThisFrame)
                hud.ToggleShop();
        }

        private void ReadPointer(Vector2 position)
        {
            Pointer pointer = Pointer.current;
            if (pointer == null)
                return;
            var cell = new Cell(Mathf.RoundToInt(position.x), Mathf.RoundToInt(position.y));
            bool overInterface = EventSystem.current.IsPointerOverGameObject();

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
            if (Mouse.current != null && !dialog.IsOpen)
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
            dragged = troop;
        }

        private void ChangeSpeed() => speed = (speed + 1) % Speeds.Length;

        private void StartRun()
        {
            dialog.Close();
            session = new GameSession(data, Environment.TickCount);
            session.StateChanged += OnStateChanged;
            // With this number the same run can be repeated while looking for a bug.
            Debug.Log("Run seed: " + session.Seed);
            speed = 0;
            dragged = null;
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
            dragged = null;
            hud.Visible = false;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            devTools.Visible = false;
#endif
            menu.SetActive(true);
        }

        private void OpenPause()
        {
            dragged = null;
            dialog.Open("pausa.titulo", null, null,
                ("pausa.continuar", dialog.Close), ("menu.principal", ShowMenu));
        }

        private void OnStateChanged(SessionState state)
        {
            if (state == SessionState.Waiting || state == SessionState.Fighting)
                return;

            dragged = null;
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
            dragged = null;
            session.SkipToLastWave();
        }

        private void SkipPhase()
        {
            dragged = null;
            session.SkipPhase();
            // Goes straight on, without the message between phases.
            if (session.State == SessionState.PhaseCleared)
                StartNextPhase();
        }

        private void AddMoney() => session.AddMoney(DevTools.Money);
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
            area.gameObject.AddComponent<Image>().color = new Color(0.98f, 0.8f, 0.5f);
            UiFactory.Localized(UiFactory.Box("Title", area, middle, new Vector2(0f, 330f), new Vector2(1300f, 150f)),
                110, UiFactory.Ink, "menu.titulo");
            UiFactory.Picture(UiFactory.Box("Cat", area, middle, new Vector2(-560f, -60f), new Vector2(440f, 440f)), "basic_cat");
            UiFactory.Picture(UiFactory.Box("Mouse", area, middle, new Vector2(560f, -100f), new Vector2(360f, 360f)), "mouse");
            UiFactory.TextButton(UiFactory.Box("Play", area, middle, new Vector2(0f, 90f), new Vector2(480f, 110f)),
                "menu.jugar", StartRun);
            UiFactory.TextButton(UiFactory.Box("Language", area, middle, new Vector2(0f, -45f), new Vector2(480f, 90f)),
                "menu.idioma", NextLanguage);
            UiFactory.TextButton(UiFactory.Box("Quit", area, middle, new Vector2(0f, -165f), new Vector2(480f, 90f)),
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
