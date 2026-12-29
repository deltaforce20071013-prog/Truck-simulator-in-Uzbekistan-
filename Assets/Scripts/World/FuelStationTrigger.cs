using UnityEngine;
using UzbekistanTruckSimulator.Vehicle;

namespace UzbekistanTruckSimulator.World
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider))]
    public sealed class FuelStationTrigger : MonoBehaviour
    {
        [SerializeField, Min(0)] private int pricePerLitre = 12;

        private void Reset()
        {
            Collider trigger = GetComponent<Collider>();
            trigger.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            TruckFuelSystem fuel = other.GetComponentInParent<TruckFuelSystem>();
            if (fuel != null)
                fuel.SetFuelStationAccess(true, pricePerLitre);
        }

        private void OnTriggerExit(Collider other)
        {
            TruckFuelSystem fuel = other.GetComponentInParent<TruckFuelSystem>();
            if (fuel != null)
                fuel.SetFuelStationAccess(false, pricePerLitre);
        }
    }
}
