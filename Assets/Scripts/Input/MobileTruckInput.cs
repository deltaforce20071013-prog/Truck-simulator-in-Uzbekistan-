using UnityEngine;
using UzbekistanTruckSimulator.Vehicle;

namespace UzbekistanTruckSimulator.Input
{
    public sealed class MobileTruckInput : MonoBehaviour
    {
        [SerializeField] private TruckVehicleController vehicle;
        [SerializeField] private TrailerCouplingController coupling;

        private float steering;
        private float throttle;
        private float brake;
        private bool parkingBrake;
        private bool clutchPressed;

        public void SetSteering(float value) => steering = Mathf.Clamp(value, -1f, 1f);
        public void SetThrottle(float value) => throttle = Mathf.Clamp01(value);
        public void SetBrake(float value) => brake = Mathf.Clamp01(value);
        public void SetParkingBrake(bool value) => parkingBrake = value;

        // Connect UI buttons to these methods. Gear values: R=-1, N=0, forward=1..6.
        public void SelectGear(int gear)
        {
            if (vehicle != null) vehicle.TrySetGear(gear);
        }

        public void SetClutch(bool pressed)
        {
            clutchPressed = pressed;
            if (vehicle != null) vehicle.SetClutch(clutchPressed);
        }

        public void ToggleTrailerCoupling()
        {
            if (coupling != null) coupling.ToggleCoupling();
        }

        private void Update()
        {
            if (vehicle == null) return;
            vehicle.SetInputs(steering, throttle, brake, parkingBrake);
        }
    }
}
