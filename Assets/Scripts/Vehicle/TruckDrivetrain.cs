using UnityEngine;

namespace UzbekistanTruckSimulator.Vehicle
{
    /// <summary>
    /// Simplified heavy-truck diesel engine and manual gearbox model.
    /// Torque values are prototype tuning values and must be calibrated against
    /// the selected truck's published specifications and measured behaviour.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TruckDrivetrain : MonoBehaviour
    {
        [Header("Diesel engine")]
        [SerializeField, Min(300f)] private float idleRpm = 600f;
        [SerializeField, Min(1000f)] private float maxRpm = 2200f;
        [SerializeField, Min(100f)] private float peakTorqueNm = 2500f;

        [Header("Transmission")]
        [SerializeField] private float[] forwardRatios = { 12.1f, 8.2f, 5.7f, 4.0f, 2.9f, 2.1f };
        [SerializeField, Min(1f)] private float reverseRatio = 10.5f;
        [SerializeField, Min(1f)] private float differentialRatio = 3.08f;
        [SerializeField, Range(0.5f, 1f)] private float drivetrainEfficiency = 0.90f;
        [SerializeField, Min(0.1f)] private float wheelRadiusMeters = 0.52f;

        private int selectedGear = 1;
        private bool clutchPressed;
        private bool fuelAvailable = true;
        private float throttleDemand;

        private float engineRpm = 600f;

        public int SelectedGear => selectedGear; // -1 reverse, 0 neutral, 1+ forward
        public float EngineRpm => engineRpm;
        public bool ClutchPressed => clutchPressed;
        public float ThrottleDemand => throttleDemand;

        public void SetFuelAvailable(bool available)
        {
            fuelAvailable = available;
        }

        /// <summary>
        /// Applies a manual shift only when the clutch is depressed. Reverse is
        /// blocked until the truck is nearly stopped to prevent accidental shifts.
        /// </summary>
        public bool TrySetGear(int gear, float speedKph)
        {
            int highest = forwardRatios == null ? 0 : forwardRatios.Length;
            if (gear < -1 || gear > highest || !clutchPressed) return false;
            if (gear == -1 && Mathf.Abs(speedKph) > 2.5f) return false;
            selectedGear = gear;
            return true;
        }

        public void SetClutch(bool pressed)
        {
            clutchPressed = pressed;
        }

        /// <summary>Returns torque for the complete driven axle, in newton-metres.</summary>
        public float CalculateAxleTorque(float throttle, float averageWheelRpm)
        {
            throttle = Mathf.Clamp01(throttle);
            throttleDemand = throttle;
            if (!fuelAvailable)
            {
                engineRpm = Mathf.MoveTowards(engineRpm, 0f, 900f * Time.deltaTime);
                return 0f;
            }
            float ratio = GetSelectedRatio();

            if (selectedGear == 0 || clutchPressed || Mathf.Abs(ratio) < 0.001f)
            {
                engineRpm = Mathf.Lerp(engineRpm,
                    idleRpm + throttle * (maxRpm - idleRpm) * 0.35f, 0.08f);
                return 0f;
            }

            float wheelBasedRpm = Mathf.Abs(averageWheelRpm * ratio * differentialRatio);
            float targetRpm = Mathf.Clamp(wheelBasedRpm, idleRpm, maxRpm);
            engineRpm = Mathf.Lerp(engineRpm, targetRpm, 0.18f);

            float rpmFactor = GetTorqueFactor(engineRpm);
            float engineTorque = peakTorqueNm * rpmFactor * throttle;
            return engineTorque * ratio * differentialRatio * drivetrainEfficiency;
        }

        private float GetSelectedRatio()
        {
            if (selectedGear == -1) return -reverseRatio;
            if (selectedGear == 0 || forwardRatios == null ||
                selectedGear > forwardRatios.Length) return 0f;
            return forwardRatios[selectedGear - 1];
        }

        // Broad diesel torque band: strongest in the low-to-mid RPM range.
        private float GetTorqueFactor(float rpm)
        {
            float normalized = Mathf.InverseLerp(idleRpm, maxRpm, rpm);
            if (normalized < 0.45f)
                return Mathf.Lerp(0.72f, 1f, normalized / 0.45f);
            return Mathf.Lerp(1f, 0.72f, (normalized - 0.45f) / 0.55f);
        }
    }
}
