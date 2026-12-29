using UnityEngine;

namespace UzbekistanTruckSimulator.Traffic
{
    /// <summary>
    /// Lightweight waypoint traffic vehicle. Use a Rigidbody and non-trigger
    /// collider on the prefab; assign a one-way waypoint route in the Inspector.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class TrafficVehicleAI : MonoBehaviour
    {
        [Header("Route")]
        [SerializeField] private Transform[] waypoints;
        [SerializeField, Min(0.5f)] private float waypointRadius = 4f;
        [SerializeField] private bool loopRoute = true;

        [Header("Driving")]
        [SerializeField, Min(1f)] private float cruiseSpeedKph = 45f;
        [SerializeField, Min(0.1f)] private float acceleration = 3f;
        [SerializeField, Min(0.1f)] private float braking = 7f;
        [SerializeField, Min(1f)] private float steeringDegreesPerSecond = 90f;
        [SerializeField, Min(1f)] private float turnSlowdownDistance = 18f;

        [Header("Detection")]
        [SerializeField, Min(1f)] private float obstacleDistance = 18f;
        [SerializeField, Min(0.1f)] private float detectionRadius = 0.8f;
        [SerializeField] private LayerMask obstacleMask = ~0;
        [SerializeField, Min(0f)] private float signalStopDistance = 12f;
        [SerializeField, Min(1f)] private float yellowCautionSpeedKph = 12f;

        private Rigidbody body;
        private int waypointIndex;
        private float currentSpeed;
        private bool routeFinished;
        private OsmTrafficRoute activeRoute;
        private OsmTrafficRoute previousRoute;

        public float SpeedKph => currentSpeed * 3.6f;

        public void SetRoute(Transform[] route, bool loop)
        {
            activeRoute = null;
            previousRoute = null;
            waypoints = route;
            loopRoute = loop;
            waypointIndex = 0;
            routeFinished = route == null || route.Length < 2;
            currentSpeed = 0f;
        }

        public void SetRoute(OsmTrafficRoute route)
        {
            previousRoute = null;
            activeRoute = route;
            if (route == null)
            {
                SetRoute((Transform[])null, false);
                return;
            }

            waypoints = route.Waypoints;
            loopRoute = route.Loop;
            waypointIndex = 0;
            routeFinished = waypoints == null || waypoints.Length < 2;
            currentSpeed = 0f;
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        }

        private void FixedUpdate()
        {
            if (waypoints == null || waypoints.Length == 0 || routeFinished)
            {
                ApplySpeed(0f);
                return;
            }

            Transform target = waypoints[waypointIndex];
            if (target == null)
            {
                ApplySpeed(0f);
                return;
            }

            Vector3 toTarget = target.position - transform.position;
            toTarget.y = 0f;
            float distance = toTarget.magnitude;
            if (distance <= waypointRadius)
            {
                AdvanceWaypoint();
                if (routeFinished && !TryAdvanceConnectedRoute()) return;
                target = waypoints[waypointIndex];
                if (target == null) return;
                toTarget = target.position - transform.position;
                toTarget.y = 0f;
                distance = toTarget.magnitude;
            }

            if (toTarget.sqrMagnitude < 0.01f) return;

            Quaternion desiredRotation = Quaternion.LookRotation(toTarget.normalized, Vector3.up);
            body.MoveRotation(Quaternion.RotateTowards(
                body.rotation, desiredRotation, steeringDegreesPerSecond * Time.fixedDeltaTime));

            float desiredSpeed = cruiseSpeedKph / 3.6f;
            float cornerFactor = Mathf.Clamp01(distance / turnSlowdownDistance);
            desiredSpeed *= Mathf.Lerp(0.45f, 1f, cornerFactor);

            if (DetectObstacle(out float obstacleRange))
            {
                float obstacleSpeed = Mathf.Clamp((obstacleRange - 3f) * 0.7f, 0f, desiredSpeed);
                desiredSpeed = Mathf.Min(desiredSpeed, obstacleSpeed);
            }

            if (DetectSignal(out TrafficSignalController.SignalState signalState, out float signalRange) &&
                signalRange < signalStopDistance)
            {
                if (signalState == TrafficSignalController.SignalState.Red)
                    desiredSpeed = 0f;
                else if (signalState == TrafficSignalController.SignalState.Yellow)
                    desiredSpeed = Mathf.Min(desiredSpeed,
                        GetSignalCautionSpeed(signalRange));
            }

            ApplySpeed(desiredSpeed);
            Vector3 forwardVelocity = transform.forward * currentSpeed;
            body.MovePosition(body.position + forwardVelocity * Time.fixedDeltaTime);
        }

        private void ApplySpeed(float targetSpeed)
        {
            float rate = targetSpeed < currentSpeed ? braking : acceleration;
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, rate * Time.fixedDeltaTime);
        }

        private bool DetectObstacle(out float hitDistance)
        {
            Vector3 origin = transform.position + Vector3.up * 0.8f;
            if (Physics.SphereCast(origin, detectionRadius, transform.forward,
                out RaycastHit hit, obstacleDistance, obstacleMask, QueryTriggerInteraction.Ignore))
            {
                if (hit.rigidbody == body || hit.transform.IsChildOf(transform) ||
                    hit.collider.GetComponentInParent<TrafficSignalController>() != null)
                {
                    hitDistance = obstacleDistance;
                    return false;
                }

                hitDistance = hit.distance;
                return true;
            }

            hitDistance = obstacleDistance;
            return false;
        }

        private bool DetectSignal(out TrafficSignalController.SignalState state, out float hitDistance)
        {
            Vector3 origin = transform.position + Vector3.up * 0.8f;
            if (Physics.SphereCast(origin, detectionRadius, transform.forward,
                out RaycastHit hit, signalStopDistance, obstacleMask, QueryTriggerInteraction.Collide))
            {
                TrafficSignalController signal = hit.collider.GetComponentInParent<TrafficSignalController>();
                if (signal != null)
                {
                    state = signal.State;
                    hitDistance = hit.distance;
                    return true;
                }
            }

            state = TrafficSignalController.SignalState.Green;
            hitDistance = signalStopDistance;
            return false;
        }

        private float GetSignalCautionSpeed(float distance)
        {
            float approachFactor = Mathf.Clamp01(distance / signalStopDistance);
            float speedKph = Mathf.Lerp(yellowCautionSpeedKph * 0.5f, yellowCautionSpeedKph, approachFactor);
            return speedKph / 3.6f;
        }

        private bool TryAdvanceConnectedRoute()
        {
            if (activeRoute == null || activeRoute.NextRoutes == null ||
                activeRoute.NextRoutes.Length == 0)
                return false;

            OsmTrafficRoute[] choices = activeRoute.NextRoutes;
            int availableCount = 0;
            for (int i = 0; i < choices.Length; i++)
                if (choices[i] != null && choices[i] != previousRoute)
                    availableCount++;

            bool allowBacktrack = availableCount == 0;
            int selectedIndex = Random.Range(0, allowBacktrack ? choices.Length : availableCount);
            OsmTrafficRoute next = null;
            for (int i = 0; i < choices.Length; i++)
            {
                OsmTrafficRoute candidate = choices[i];
                if (candidate == null || (!allowBacktrack && candidate == previousRoute))
                    continue;
                if (selectedIndex-- == 0)
                {
                    next = candidate;
                    break;
                }
            }
            if (next == null || next.Waypoints == null || next.Waypoints.Length < 2)
                return false;

            previousRoute = activeRoute;
            activeRoute = next;
            waypoints = next.Waypoints;
            loopRoute = next.Loop;
            waypointIndex = 1;
            routeFinished = false;
            return true;
        }

        private void AdvanceWaypoint()
        {
            if (waypoints.Length == 1)
            {
                routeFinished = !loopRoute;
                return;
            }

            waypointIndex++;
            if (waypointIndex >= waypoints.Length)
            {
                if (loopRoute) waypointIndex = 0;
                else
                {
                    waypointIndex = waypoints.Length - 1;
                    routeFinished = true;
                }
            }
        }
    }
}