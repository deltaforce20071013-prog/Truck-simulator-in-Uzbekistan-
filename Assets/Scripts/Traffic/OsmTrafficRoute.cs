using UnityEngine;

namespace UzbekistanTruckSimulator.Traffic
{
    /// <summary>Waypoint sequence generated from one imported OSM road way.</summary>
    public sealed class OsmTrafficRoute : MonoBehaviour
    {
        [SerializeField] private Transform[] waypoints;
        [SerializeField] private bool loop;

        public Transform[] Waypoints => waypoints;
        public bool Loop => loop;

        public void Configure(Transform[] points, bool shouldLoop)
        {
            waypoints = points;
            loop = shouldLoop;
        }
    }
}