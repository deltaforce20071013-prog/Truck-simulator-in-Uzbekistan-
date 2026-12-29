using UnityEngine;

namespace UzbekistanTruckSimulator.Vehicle
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class TruckVehicleController : MonoBehaviour
    {
        [Header("Wheel colliders")]
        [SerializeField] private WheelCollider frontLeft;
        [SerializeField] private WheelCollider frontRight;
        [SerializeField] private WheelCollider rearLeft;
        [SerializeField] private WheelCollider rearRight;

        [Header("Vehicle tuning")]
        [SerializeField, Min(100f)] private float maxMotorTorque = 1800f;
        [SerializeField, Min(100f)] private float maxBrakeTorque = 6000f;
        [SerializeField, Range(5f, 45f)] private float maxSteerAngle = 30f;
        [SerializeField, Min(0.1f)] private float steeringResponse = 12f;
        [SerializeField, Min(0f)] private float downforce = 30f;

        private Rigidbody body;
        private float steeringInput;
        private float throttleInput;
        private float brakeInput;
        private bool parkingBrake;

        public float SpeedKph => body == null ? 0f : body.velocity.magnitude * 3.6f;
        public float Throttle => throttleInput;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.mass = Mathf.Max(body.mass, 8000f);
            body.centerOfMass = new Vector3(0f, -0.65f, 0.1f);
        }

        public void SetInputs(float steering, float throttle, float brake, bool handbrake)
        {
            steeringInput = Mathf.Clamp(steering, -1f, 1f);
            throttleInput = Mathf.Clamp01(throttle);
            brakeInput = Mathf.Clamp01(brake);
            parkingBrake = handbrake;
        }

        private void FixedUpdate()
        {
            if (frontLeft == null || frontRight == null ||
                rearLeft == null || rearRight == null) return;

            float steer = Mathf.Lerp(frontLeft.steerAngle,
                steeringInput * maxSteerAngle,
                steeringResponse * Time.fixedDeltaTime);

            frontLeft.steerAngle = steer;
            frontRight.steerAngle = steer;

            float motor = throttleInput * maxMotorTorque;
            float brake = brakeInput * maxBrakeTorque;

            rearLeft.motorTorque = motor;
            rearRight.motorTorque = motor;

            float totalBrake = parkingBrake ? maxBrakeTorque : brake;
            frontLeft.brakeTorque = totalBrake;
            frontRight.brakeTorque = totalBrake;
            rearLeft.brakeTorque = totalBrake;
            rearRight.brakeTorque = totalBrake;

            body.AddForce(-transform.up * downforce * body.velocity.magnitude,
                ForceMode.Force);
        }
    }
}
