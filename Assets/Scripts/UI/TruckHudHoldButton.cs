using UnityEngine;
using UnityEngine.EventSystems;

namespace UzbekistanTruckSimulator.UI
{
    /// <summary>Pointer-aware hold input. Independent pointer IDs allow multi-touch.</summary>
    public sealed class TruckHudHoldButton : MonoBehaviour,
        IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public enum Control { Left, Right, Throttle, Brake, Clutch, Handbrake }

        private MobileTruckHud owner;
        private Control control;
        private int activePointer = int.MinValue;

        public void Initialize(MobileTruckHud hud, Control assignedControl)
        {
            owner = hud;
            control = assignedControl;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            activePointer = eventData.pointerId;
            if (owner != null) owner.SetHeld(control, true);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId != activePointer) return;
            Release();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (eventData.pointerId != activePointer) return;
            Release();
        }

        private void OnDisable()
        {
            Release();
        }

        private void Release()
        {
            if (activePointer == int.MinValue) return;
            activePointer = int.MinValue;
            if (owner != null) owner.SetHeld(control, false);
        }
    }
}