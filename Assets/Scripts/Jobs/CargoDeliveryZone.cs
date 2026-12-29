using UnityEngine;
using UzbekistanTruckSimulator.Vehicle;

namespace UzbekistanTruckSimulator.Jobs
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider))]
    public sealed class CargoDeliveryZone : MonoBehaviour
    {
        [SerializeField] private CargoJobManager jobManager;

        private void Reset()
        {
            Collider zoneCollider = GetComponent<Collider>();
            zoneCollider.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (jobManager == null || other == null) return;

            TruckVehicleController truck =
                other.GetComponentInParent<TruckVehicleController>();
            if (truck != null)
                jobManager.TryCompleteDelivery(truck);
        }
    }
}
