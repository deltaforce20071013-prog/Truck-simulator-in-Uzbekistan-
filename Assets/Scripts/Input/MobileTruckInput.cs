using UnityEngine;
using UzbekistanTruckSimulator.Vehicle;

namespace UzbekistanTruckSimulator.Input
{
    public sealed class MobileTruckInput : MonoBehaviour
    {
        [SerializeField] private TruckVehicleController vehicle;

        private float steering;
        private float throttle;
        private float brake;
        private bool parkingBrake;

        public void SetSteering(float value) => steering = Mathf.Clamp(value, -1f, 1f);
        public void SetThrottle(float value) => throttle = Mathf.Clamp01(value);
        public void SetBrake(float value) => brake = Mathf.Clamp01(value);
        public void SetParkingBrake(bool value) => parkingBrake = value;

        private void Update()
        {
            if (vehicle == null) return;
            vehicle.SetInputs(steering, throttle, brake, parkingBrake);
        }
    }
}
