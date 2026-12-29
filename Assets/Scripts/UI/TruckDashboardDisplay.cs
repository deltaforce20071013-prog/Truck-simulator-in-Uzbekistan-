using UnityEngine;
using UnityEngine.UI;
using UzbekistanTruckSimulator.Vehicle;

namespace UzbekistanTruckSimulator.UI
{
    /// <summary>Displays live values from the vehicle simulation, not decorative counters.</summary>
    public sealed class TruckDashboardDisplay : MonoBehaviour
    {
        [SerializeField] private TruckVehicleController vehicle;
        [SerializeField] private Text speedText;
        [SerializeField] private Text rpmText;
        [SerializeField] private Text gearText;

        private void Update()
        {
            if (vehicle == null) return;

            if (speedText != null)
                speedText.text = Mathf.RoundToInt(vehicle.SpeedKph).ToString("000") + " km/h";

            if (rpmText != null)
                rpmText.text = Mathf.RoundToInt(vehicle.EngineRpm).ToString("0000") + " rpm";

            if (gearText != null)
            {
                int gear = vehicle.SelectedGear;
                gearText.text = gear < 0 ? "R" : gear == 0 ? "N" : gear.ToString();
            }
        }
    }
}
