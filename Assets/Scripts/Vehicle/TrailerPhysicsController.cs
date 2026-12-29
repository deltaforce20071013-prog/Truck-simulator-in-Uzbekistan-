using UnityEngine;
namespace UzbekistanTruckSimulator.Vehicle
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody))]
    public sealed class TrailerPhysicsController : MonoBehaviour
    {
        [Header("Mass and cargo")]
        [SerializeField, Min(1000f)] private float emptyMassKg = 7500f;
        [SerializeField, Min(0f)] private float payloadMassKg;
        [SerializeField, Min(0f)] private float maximumPayloadKg = 28000f;
        [SerializeField] private Vector3 emptyCenterOfMass = new Vector3(0f, 0.2f, 0f);
        [SerializeField] private Vector3 loadedCenterOfMass = new Vector3(0f, 0.8f, 0f);
        [Header("Fifth wheel / kingpin")]
        [SerializeField] private Transform trailerHitch;
        [SerializeField, Range(1f, 35f)] private float yawLimitDegrees = 28f;
        [SerializeField, Range(1f, 20f)] private float pitchLimitDegrees = 10f;
        [SerializeField, Range(1f, 15f)] private float rollLimitDegrees = 5f;
        [SerializeField, Min(0f)] private float jointProjectionDistance = 0.15f;
        [Header("Trailer axles and brakes")]
        [SerializeField] private WheelCollider[] trailerWheels;
        [SerializeField, Min(0f)] private float serviceBrakeTorque = 4500f;
        [SerializeField, Min(0f)] private float parkingBrakeTorque = 9000f;
        private Rigidbody trailerBody;
        private ConfigurableJoint hitchJoint;
        private Rigidbody tractorBody;
        private float brakeInput;
        private bool parkingBrake;
        public float TotalMassKg => emptyMassKg + payloadMassKg;
        public float PayloadMassKg => payloadMassKg;
        public bool IsAttached => hitchJoint != null && tractorBody != null;
        private void Awake()
        {
            trailerBody = GetComponent<Rigidbody>();
            ApplyMassAndBalance();
        }
        public void SetPayloadMass(float kilograms)
        {
            payloadMassKg = Mathf.Clamp(kilograms, 0f, maximumPayloadKg);
            ApplyMassAndBalance();
        }
        public void SetBrakeInput(float value, bool handbrake)
        {
            brakeInput = Mathf.Clamp01(value);
            parkingBrake = handbrake;
        }
        public bool AttachTo(Rigidbody tractor, Transform tractorHitchPoint)
        {
            if (tractor == null || tractorHitchPoint == null || trailerHitch == null) return false;
            Detach();
            tractorBody = tractor;
            Quaternion delta = tractorHitchPoint.rotation * Quaternion.Inverse(trailerHitch.rotation);
            transform.rotation = delta * transform.rotation;
            transform.position += tractorHitchPoint.position - trailerHitch.position;
            hitchJoint = gameObject.AddComponent<ConfigurableJoint>();
            hitchJoint.connectedBody = tractorBody;
            hitchJoint.autoConfigureConnectedAnchor = false;
            hitchJoint.anchor = transform.InverseTransformPoint(trailerHitch.position);
            hitchJoint.connectedAnchor = tractorBody.transform.InverseTransformPoint(tractorHitchPoint.position);
            // Local X=pitch, Y=yaw, Z=roll. Linear movement is locked at the kingpin.
            hitchJoint.axis = Vector3.right;
            hitchJoint.secondaryAxis = Vector3.up;
            hitchJoint.xMotion = ConfigurableJointMotion.Locked;
            hitchJoint.yMotion = ConfigurableJointMotion.Locked;
            hitchJoint.zMotion = ConfigurableJointMotion.Locked;
            hitchJoint.angularXMotion = ConfigurableJointMotion.Limited;
            hitchJoint.angularYMotion = ConfigurableJointMotion.Limited;
            hitchJoint.angularZMotion = ConfigurableJointMotion.Limited;
            hitchJoint.lowAngularXLimit = new SoftJointLimit { limit = -pitchLimitDegrees };
            hitchJoint.highAngularXLimit = new SoftJointLimit { limit = pitchLimitDegrees };
            hitchJoint.angularYLimit = new SoftJointLimit { limit = yawLimitDegrees };
            hitchJoint.angularZLimit = new SoftJointLimit { limit = rollLimitDegrees };
            hitchJoint.projectionMode = JointProjectionMode.PositionAndRotation;
            hitchJoint.projectionDistance = jointProjectionDistance;
            hitchJoint.enableCollision = false;
            return true;
        }
        public void Detach()
        {
            if (hitchJoint != null)
            {
                if (Application.isPlaying) Destroy(hitchJoint);
                else DestroyImmediate(hitchJoint);
            }
            hitchJoint = null;
            tractorBody = null;
        }
        private void FixedUpdate()
        {
            if (trailerWheels == null) return;
            float torque = parkingBrake ? parkingBrakeTorque : brakeInput * serviceBrakeTorque;
            foreach (WheelCollider wheel in trailerWheels)
                if (wheel != null) wheel.brakeTorque = torque;
        }
        private void ApplyMassAndBalance()
        {
            if (trailerBody == null) return;
            trailerBody.mass = Mathf.Max(1000f, emptyMassKg + payloadMassKg);
            float ratio = maximumPayloadKg <= 0f ? 0f : Mathf.Clamp01(payloadMassKg / maximumPayloadKg);
            trailerBody.centerOfMass = Vector3.Lerp(emptyCenterOfMass, loadedCenterOfMass, ratio);
            trailerBody.ResetInertiaTensor();
        }
        private void OnDestroy()
        {
            if (hitchJoint != null && !Application.isPlaying) DestroyImmediate(hitchJoint);
        }
    }
}