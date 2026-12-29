using UnityEngine;
namespace UzbekistanTruckSimulator.Vehicle
{
    [DisallowMultipleComponent]
    public sealed class TrailerCouplingController : MonoBehaviour
    {
        [SerializeField] private Rigidbody tractorBody;\n        [SerializeField] private TruckVehicleController tractorController;
        [SerializeField] private Transform tractorHitchPoint;
        [SerializeField, Min(0.5f)] private float searchRadius = 2.5f;
        [SerializeField] private LayerMask trailerLayers = ~0;
        private TrailerPhysicsController attachedTrailer;
        public TrailerPhysicsController AttachedTrailer => attachedTrailer;
        public void ToggleCoupling()
        {
            if (attachedTrailer != null && attachedTrailer.IsAttached)
            {
                attachedTrailer.Detach();
                attachedTrailer = null;
                return;
            }
            if (tractorBody == null || tractorHitchPoint == null) return;
            Collider[] hits = Physics.OverlapSphere(tractorHitchPoint.position, searchRadius,
                trailerLayers, QueryTriggerInteraction.Collide);
            TrailerPhysicsController nearest = null;
            float nearestDistance = float.MaxValue;
            foreach (Collider hit in hits)
            {
                if (hit == null) continue;
                TrailerPhysicsController candidate = hit.GetComponentInParent<TrailerPhysicsController>();
                if (candidate == null || candidate.IsAttached) continue;
                float distance = Vector3.Distance(tractorHitchPoint.position, candidate.transform.position);
                if (distance < nearestDistance) { nearestDistance = distance; nearest = candidate; }
            }
            if (nearest != null && nearest.AttachTo(tractorBody, tractorHitchPoint))
                attachedTrailer = nearest;
        }
        private void OnDrawGizmosSelected()
        {
            if (tractorHitchPoint == null) return;
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(tractorHitchPoint.position, searchRadius);
        }
    }
}