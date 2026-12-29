using UnityEngine;

namespace UzbekistanTruckSimulator.Traffic
{
    /// <summary>Simple signal state component for prototype intersections.</summary>
    public sealed class TrafficSignalController : MonoBehaviour
    {
        public enum SignalState { Green, Yellow, Red }

        [SerializeField] private SignalState state = SignalState.Green;
        [SerializeField, Min(0f)] private float yellowCautionSpeedKph = 12f;

        public SignalState State => state;
        public bool MustStop => state == SignalState.Red;

        public void SetState(SignalState nextState)
        {
            state = nextState;
        }

        public float GetApproachSpeedLimit()
        {
            return state == SignalState.Yellow ? yellowCautionSpeedKph : float.PositiveInfinity;
        }
    }
}