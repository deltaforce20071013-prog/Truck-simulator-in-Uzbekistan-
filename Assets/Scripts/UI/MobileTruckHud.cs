using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UzbekistanTruckSimulator.Vehicle;

namespace UzbekistanTruckSimulator.UI
{
    /// <summary>
    /// Creates a basic touch HUD at runtime. Add this component to a scene object
    /// and assign the vehicle input and coupling controller in the Inspector.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MobileTruckHud : MonoBehaviour
    {
        [SerializeField] private MobileTruckInput input;
        [SerializeField] private TrailerCouplingController coupling;
        [SerializeField] private TruckFuelSystem fuelSystem;
        [SerializeField] private TruckOrbitCameraController cameraController;
        [SerializeField] private bool createEventSystemIfMissing = true;
        [SerializeField] private int canvasSortOrder = 20;

        private bool leftHeld;
        private bool rightHeld;
        private bool throttleHeld;
        private bool brakeHeld;
        private bool clutchHeld;
        private bool handbrakeHeld;

        private void Awake()
        {
            if (input == null) input = FindObjectOfType<MobileTruckInput>();
            if (coupling == null) coupling = FindObjectOfType<TrailerCouplingController>();
            if (fuelSystem == null) fuelSystem = FindObjectOfType<TruckFuelSystem>();
            if (cameraController == null) cameraController = FindObjectOfType<TruckOrbitCameraController>();
            EnsureEventSystem();
            BuildHud();
        }

        private void Update()
        {
            if (input == null) return;
            input.SetSteering((rightHeld ? 1f : 0f) - (leftHeld ? 1f : 0f));
            input.SetThrottle(throttleHeld ? 1f : 0f);
            input.SetBrake(brakeHeld ? 1f : 0f);
            input.SetClutch(clutchHeld);
            input.SetParkingBrake(handbrakeHeld);
        }

        public void SetHeld(TruckHudHoldButton.Control control, bool held)
        {
            switch (control)
            {
                case TruckHudHoldButton.Control.Left: leftHeld = held; break;
                case TruckHudHoldButton.Control.Right: rightHeld = held; break;
                case TruckHudHoldButton.Control.Throttle: throttleHeld = held; break;
                case TruckHudHoldButton.Control.Brake: brakeHeld = held; break;
                case TruckHudHoldButton.Control.Clutch: clutchHeld = held; break;
                case TruckHudHoldButton.Control.Handbrake: handbrakeHeld = held; break;
            }
        }

        private void EnsureEventSystem()
        {
            if (!createEventSystemIfMissing || FindObjectOfType<EventSystem>() != null) return;
            GameObject events = new GameObject("MobileTruck_EventSystem");
            events.AddComponent<EventSystem>();
            events.AddComponent<StandaloneInputModule>();
        }

        private void BuildHud()
        {
            GameObject canvasObject = new GameObject("MobileTruck_HUD",
                typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = canvasSortOrder;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            CreateHold(canvas.transform, "LEFT", TruckHudHoldButton.Control.Left,
                new Vector2(0.08f, 0.18f), new Vector2(0.10f, 0.13f));
            CreateHold(canvas.transform, "RIGHT", TruckHudHoldButton.Control.Right,
                new Vector2(0.22f, 0.18f), new Vector2(0.10f, 0.13f));
            CreateHold(canvas.transform, "BRAKE", TruckHudHoldButton.Control.Brake,
                new Vector2(0.72f, 0.16f), new Vector2(0.12f, 0.16f));
            CreateHold(canvas.transform, "GAS", TruckHudHoldButton.Control.Throttle,
                new Vector2(0.87f, 0.18f), new Vector2(0.12f, 0.16f));
            CreateHold(canvas.transform, "CLUTCH", TruckHudHoldButton.Control.Clutch,
                new Vector2(0.48f, 0.12f), new Vector2(0.10f, 0.10f));
            CreateHold(canvas.transform, "PARK", TruckHudHoldButton.Control.Handbrake,
                new Vector2(0.60f, 0.12f), new Vector2(0.09f, 0.10f));

            int[] gears = { -1, 0, 1, 2, 3, 4, 5, 6 };
            string[] labels = { "R", "N", "1", "2", "3", "4", "5", "6" };
            for (int i = 0; i < gears.Length; i++)
            {
                int gear = gears[i];
                float x = 0.37f + (i % 4) * 0.075f;
                float y = i < 4 ? 0.88f : 0.78f;
                CreateGear(canvas.transform, labels[i], gear, new Vector2(x, y));
            }

            CreateAction(canvas.transform, "TRAILER", new Vector2(0.89f, 0.83f),
                () => { if (coupling != null) coupling.ToggleCoupling(); });
            CreateAction(canvas.transform, "REFUEL", new Vector2(0.76f, 0.83f),
                () => { if (fuelSystem != null) fuelSystem.RefuelAtStation(); });
            CreateAction(canvas.transform, "CAMERA", new Vector2(0.76f, 0.94f),
                () => { if (cameraController != null) cameraController.ToggleCameraMode(); });
        }

        private void CreateHold(Transform parent, string label,
            TruckHudHoldButton.Control control, Vector2 anchor, Vector2 size)
        {
            Button button = CreateButton(parent, label, anchor, size);
            TruckHudHoldButton hold = button.gameObject.AddComponent<TruckHudHoldButton>();
            hold.Initialize(this, control);
        }

        private void CreateGear(Transform parent, string label, int gear, Vector2 anchor)
        {
            Button button = CreateButton(parent, label, anchor, new Vector2(0.065f, 0.085f));
            button.onClick.AddListener(() =>
            {
                if (input != null) input.SelectGear(gear);
            });
        }

        private void CreateAction(Transform parent, string label, Vector2 anchor, UnityEngine.Events.UnityAction action)
        {
            Button button = CreateButton(parent, label, anchor, new Vector2(0.10f, 0.10f));
            button.onClick.AddListener(action);
        }

        private Button CreateButton(Transform parent, string label, Vector2 anchor, Vector2 size)
        {
            GameObject buttonObject = new GameObject("HUD_" + label,
                typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(size.x * 1920f, size.y * 1080f);

            Image image = buttonObject.GetComponent<Image>();
            image.color = new Color(0.08f, 0.10f, 0.13f, 0.78f);
            Button button = buttonObject.GetComponent<Button>();
            button.targetGraphic = image;

            GameObject textObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(buttonObject.transform, false);
            RectTransform textRect = textObject.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            Text text = textObject.GetComponent<Text>();
            text.text = label;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 12;
            text.resizeTextMaxSize = 34;
            return button;
        }
    }
}