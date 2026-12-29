using UnityEngine;

namespace UzbekistanTruckSimulator.Traffic
{
    /// <summary>Spawns a capped number of AI traffic vehicles at route starts.</summary>
    public sealed class TrafficVehicleSpawner : MonoBehaviour
    {
        [SerializeField] private TrafficVehicleAI vehiclePrefab;
        [SerializeField] private Transform[] spawnPoints;
        [SerializeField] private OsmTrafficRoute[] importedRoutes;
        [SerializeField] private bool preferImportedRoutes = true;
        [SerializeField, Min(1)] private int maximumVehicles = 12;
        [SerializeField, Min(0.5f)] private float spawnIntervalSeconds = 5f;
        [SerializeField, Min(1f)] private float clearRadius = 12f;
        [SerializeField] private LayerMask vehicleMask = ~0;
        [SerializeField] private bool spawnOnStart = true;

        private float nextSpawnTime;
        private int nextSpawnPoint;

        private void Start()
        {
            if ((importedRoutes == null || importedRoutes.Length == 0) && preferImportedRoutes)
                importedRoutes = FindObjectsOfType<OsmTrafficRoute>();
            nextSpawnTime = Time.time + (spawnOnStart ? 0f : spawnIntervalSeconds);
        }

        private void Update()
        {
            bool hasRoutes = preferImportedRoutes && importedRoutes != null && importedRoutes.Length > 0;
            if (vehiclePrefab == null ||
                (!hasRoutes && (spawnPoints == null || spawnPoints.Length == 0)))
                return;
            if (Time.time < nextSpawnTime) return;

            nextSpawnTime = Time.time + spawnIntervalSeconds;
            if (FindObjectsOfType<TrafficVehicleAI>().Length >= maximumVehicles) return;

            int pointCount = hasRoutes ? importedRoutes.Length : spawnPoints.Length;
            for (int attempt = 0; attempt < pointCount; attempt++)
            {
                OsmTrafficRoute route = hasRoutes
                    ? importedRoutes[nextSpawnPoint % importedRoutes.Length]
                    : null;
                Transform point = hasRoutes
                    ? (route != null && route.Waypoints != null && route.Waypoints.Length > 1 ? route.Waypoints[0] : null)
                    : spawnPoints[nextSpawnPoint % spawnPoints.Length];
                nextSpawnPoint++;
                if (point == null) continue;

                Collider[] nearby = Physics.OverlapSphere(
                    point.position, clearRadius, vehicleMask, QueryTriggerInteraction.Ignore);
                bool blocked = false;
                for (int i = 0; i < nearby.Length; i++)
                {
                    if (nearby[i].GetComponentInParent<TrafficVehicleAI>() != null)
                    {
                        blocked = true;
                        break;
                    }
                }

                if (blocked) continue;
                TrafficVehicleAI vehicle = Instantiate(vehiclePrefab, point.position, point.rotation);
                if (route != null)
                    vehicle.SetRoute(route);
                break;
            }
        }
    }
}