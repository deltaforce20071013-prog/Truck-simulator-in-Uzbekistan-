using UnityEngine;

namespace UzbekistanTruckSimulator.Vehicle
{
    /// <summary>
    /// Prototype articulated semi-trailer. Add this to the trailer root, assign
    /// its Rigidbody, hitch transforms and axle WheelColliders, then call AttachTo.
    /// Tune mass, suspension and joint limits for each trailer type.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody))]
    public sealed class TrailerPhysicsController : MonoBehaviour
    {
        [Header("Trailer mass")]
        [SerializeField, Min(1000f)] private float emptyMassKg = 7500f;
        [SerializeField, Min(0f)] private float payloadMassKg = 0f;
        [SerializeField, Min(0f)] private float maximumPayloadKg = 28000f;

        [Header("Hitch")]
        [SerializeField] private Transform trailerHitch;
        [SerializeField] private Transform tractorHitch;
        [SerializeField] private Rigidbody tractorBody;
        [SerializeField, Range(0f, 30f)] private float yawLimitDegrees = 25f;
        [SerializeField, Range(0f, 15f)] private float rollLimitDegrees = 5f;
        [SerializeField, Min(0f)] private float jointProjectionDistance = 0.15f;

        [Header("Trailer axles")]
        [SerializeField] private WheelCollider[] trailerWheels;
        [SerializeField, Min(0f)] private float serviceBrakeTorque = 4500f;
        [SerializeField, Min(0f)] private float parkingBrakeTorque = 9000f;

        private Rigidbody trailerBody;
        private ConfigurableJoint hitchJoint;
        private float brakeInput;
        private bool parkingBrake;

        public float TotalMassKg => emptyMassKg + payloadMassKg;
        public float PayloadMassKg => payloadMassKg;
        public bool IsAttached => hitchJoint != null && tractorBody != null;

        private void Awake()
        {
            trailerBody = GetComponent<Rigidbody>();
            ApplyMass();
        }

        public void SetPayloadMass(float kilograms)
        {
            payloadMassKg = Mathf.Clamp(kilograms, 0f, maximumPayloadKg);
            ApplyMass();
        }

        public void SetBrakeInput(float value, bool handbrake)
        {
            brakeInput = Mathf.Clamp01(value);
            parkingBrake = handbrake;
        }

        /// <summary>Connect the trailer to a tractor using the two hitch markers.</summary>
        public bool AttachTo(Rigidbody tractor, Transform tractorHitchPoint)
        {
            if (tractor == null || tractorHitch == null || tractorHitchPoint == null)
                return false;

            Detach();
            tractorBody = tractor;
            tractorHitch = tractorHitchPoint;

            // Move the trailer so its hitch marker meets the tractor hitch marker.
            Quaternion rotationDelta = tractorHitch.rotation * Quaternion.Inverse(trailerHitch.rotation);
            transform.rotation = rotationDelta * transform.rotation;
            transform.position += tractorHitch.position - trailerHitch.position;

            hitchJoint = gameObject.AddComponent<ConfigurableJoint>();
            hitchJoint.connectedBody = tractorBody;
            hitchJoint.autoConfigureConnectedAnchor = false;
            hitchJoint.anchor = transform.InverseTransformPoint(trailerHitch.position);
            hitchJoint.connectedAnchor = tractorBody.transform.InverseTransformPoint(tractorHitch.position);
            // Unity truck convention: local Y is up, so angular Y is trailer yaw.
            hitchJoint.axis = Vector3.right;
            hitchJoint.secondaryAxis = Vector3.up;
            hitchJoint.xMotion = ConfigurableJointMotion.Locked;
            hitchJoint.yMotion = ConfigurableJointMotion.Locked;
            hitchJoint.zMotion = ConfigurableJointMotion.Locked;
            hitchJoint.angularXMotion = ConfigurableJointMotion.Limited;
            hitchJoint.angularYMotion = ConfigurableJointMotion.Limited;
            hitchJoint.angularZMotion = ConfigurableJointMotion.Free;
            hitchJoint.lowAngularXLimit = new SoftJointLimit { limit = -rollLimitDegrees };
            hitchJoint.highAngularXLimit = new SoftJointLimit { limit = rollLimitDegrees };
            hitchJoint.angularYLimit = new SoftJointLimit { limit = yawLimitDegrees };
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
            tractorHitch = null;
        }

        private void FixedUpdate()
        {
            if (trailerWheels == null) return;
            float torque = parkingBrake ? parkingBrakeTorque : brakeInput * serviceBrakeTorque;
            foreach (WheelCollider wheel in trailerWheels)
            {
                if (wheel != null) wheel.brakeTorque = torque;
            }
        }

        private void ApplyMass()
        {
            if (trailerBody == null) return;
            trailerBody.mass = Mathf.Max(1000f, emptyMassKg + payloadMassKg);
            trailerBody.ResetInertiaTensor();
        }

        private void OnDestroy()
        {
            if (hitchJoint != null && !Application.isPlaying)
                DestroyImmediate(hitchJoint);
        }
    }
}
