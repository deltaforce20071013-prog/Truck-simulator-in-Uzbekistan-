using UnityEngine;

namespace UzbekistanTruckSimulator.Traffic
{
    /// <summary>Directional waypoint route with graph links to roads at its end.</summary>
    public sealed class OsmTrafficRoute : MonoBehaviour
    {
        [SerializeField] private Transform[] waypoints;
        [SerializeField] private bool loop;
        [SerializeField] private string roadSegmentId;
        [SerializeField] private OsmTrafficRoute[] nextRoutes;

        public Transform[] Waypoints => waypoints;
        public bool Loop => loop;
        public string RoadSegmentId => roadSegmentId;
        public OsmTrafficRoute[] NextRoutes => nextRoutes;

        public void Configure(Transform[] points, bool shouldLoop, string segmentId)
        {
            waypoints = points;
            loop = shouldLoop;
            roadSegmentId = segmentId;
        }

        public void SetNextRoutes(OsmTrafficRoute[] routes)
        {
            nextRoutes = routes ?? new OsmTrafficRoute[0];
        }
    }
}