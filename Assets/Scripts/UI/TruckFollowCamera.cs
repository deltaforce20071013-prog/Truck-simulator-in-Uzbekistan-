using UnityEngine;

namespace UzbekistanTruckSimulator.UI
{
    /// <summary>Simple smooth chase camera for the first driving test scene.</summary>
    public sealed class TruckFollowCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField, Min(0.1f)] private float distance = 10f;
        [SerializeField, Min(0f)] private float height = 4f;
        [SerializeField, Min(0.1f)] private float positionSmooth = 5f;
        [SerializeField, Min(0.1f)] private float rotationSmooth = 6f;
        [SerializeField] private Vector3 lookOffset = new Vector3(0f, 1.4f, 0f);

        public void SetTarget(Transform newTarget) => target = newTarget;

        private void LateUpdate()
        {
            if (target == null) return;
            Vector3 desired = target.position - target.forward * distance + Vector3.up * height;
            transform.position = Vector3.Lerp(transform.position, desired,
                1f - Mathf.Exp(-positionSmooth * Time.deltaTime));
            Vector3 lookPoint = target.position + lookOffset;
            Quaternion desiredRotation = Quaternion.LookRotation(lookPoint - transform.position, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation,
                1f - Mathf.Exp(-rotationSmooth * Time.deltaTime));
        }
    }
}