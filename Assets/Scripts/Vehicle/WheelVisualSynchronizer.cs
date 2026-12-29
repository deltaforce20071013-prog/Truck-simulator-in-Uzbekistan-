using UnityEngine;

namespace UzbekistanTruckSimulator.Vehicle
{
    /// <summary>Keeps visible wheel meshes aligned with WheelCollider suspension and steering.</summary>
    [DisallowMultipleComponent]
    public sealed class WheelVisualSynchronizer : MonoBehaviour
    {
        [SerializeField] private WheelCollider[] wheelColliders;
        [SerializeField] private Transform[] wheelVisuals;

        private void LateUpdate()
        {
            if (wheelColliders == null || wheelVisuals == null) return;
            int count = Mathf.Min(wheelColliders.Length, wheelVisuals.Length);
            for (int i = 0; i < count; i++)
            {
                if (wheelColliders[i] == null || wheelVisuals[i] == null) continue;
                wheelColliders[i].GetWorldPose(out Vector3 position, out Quaternion rotation);
                wheelVisuals[i].SetPositionAndRotation(position, rotation);
            }
        }
    }
}