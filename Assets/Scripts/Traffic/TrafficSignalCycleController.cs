using UnityEngine;

namespace UzbekistanTruckSimulator.Traffic
{
    /// <summary>Runs a repeating green-yellow-red cycle for a single signal head.</summary>
    [RequireComponent(typeof(TrafficSignalController))]
    public sealed class TrafficSignalCycleController : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float greenSeconds = 22f;
        [SerializeField, Min(0.5f)] private float yellowSeconds = 3f;
        [SerializeField, Min(1f)] private float redSeconds = 20f;
        [SerializeField] private bool startOnGreen = true;

        private TrafficSignalController signal;
        private float phaseEndsAt;
        private TrafficSignalController.SignalState phase;

        private void Awake()
        {
            signal = GetComponent<TrafficSignalController>();
        }

        private void OnEnable()
        {
            phase = startOnGreen
                ? TrafficSignalController.SignalState.Green
                : TrafficSignalController.SignalState.Red;
            ApplyPhase();
        }

        private void Update()
        {
            if (Time.time < phaseEndsAt) return;

            switch (phase)
            {
                case TrafficSignalController.SignalState.Green:
                    phase = TrafficSignalController.SignalState.Yellow;
                    break;
                case TrafficSignalController.SignalState.Yellow:
                    phase = TrafficSignalController.SignalState.Red;
                    break;
                default:
                    phase = TrafficSignalController.SignalState.Green;
                    break;
            }

            ApplyPhase();
        }

        private void ApplyPhase()
        {
            signal.SetState(phase);
            float duration = phase == TrafficSignalController.SignalState.Green
                ? greenSeconds
                : phase == TrafficSignalController.SignalState.Yellow
                    ? yellowSeconds
                    : redSeconds;
            phaseEndsAt = Time.time + duration;
        }
    }
}