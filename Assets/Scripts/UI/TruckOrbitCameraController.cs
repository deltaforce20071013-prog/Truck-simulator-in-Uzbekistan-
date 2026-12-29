using UnityEngine;
using UnityEngine.EventSystems;

namespace UzbekistanTruckSimulator.UI
{
    /// <summary>Touch/mouse free-look camera with independent 360-degree FPP and TPP orbit.</summary>
    [DisallowMultipleComponent]
    public sealed class TruckOrbitCameraController : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float distance = 9f;
        [SerializeField] private float height = 3.2f;
        [SerializeField] private Vector3 cockpitOffset = new Vector3(0f, 2.35f, 1.85f);
        [SerializeField] private float lookSensitivity = 0.18f;
        [SerializeField] private float pitchMin = -35f;
        [SerializeField] private float pitchMax = 75f;
        [SerializeField] private float smooth = 12f;

        private float yaw;
        private float pitch = 12f;
        private bool firstPerson;

        public bool IsFirstPerson => firstPerson;
        public void SetTarget(Transform value) { target = value; }
        public void ToggleCameraMode() { firstPerson = !firstPerson; }

        private void Start()
        {
            if (target == null) return;
            yaw = target.eulerAngles.y;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.C)) ToggleCameraMode();

            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Moved &&
                    (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject(touch.fingerId)))
                    ApplyLook(touch.deltaPosition);
            }
            else if (Input.GetMouseButton(0) &&
                     (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject()))
            {
                ApplyLook(new Vector2(Input.GetAxis("Mouse X") * 18f, Input.GetAxis("Mouse Y") * 18f));
            }
        }

        private void ApplyLook(Vector2 delta)
        {
            yaw += delta.x * lookSensitivity;
            pitch = Mathf.Clamp(pitch - delta.y * lookSensitivity, pitchMin, pitchMax);
        }

        private void LateUpdate()
        {
            if (target == null) return;

            Quaternion orbit = Quaternion.Euler(pitch, yaw, 0f);
            if (firstPerson)
            {
                Vector3 cockpitPosition = target.TransformPoint(cockpitOffset);
                transform.position = Vector3.Lerp(transform.position, cockpitPosition,
                    1f - Mathf.Exp(-smooth * Time.deltaTime));
                transform.rotation = Quaternion.Slerp(transform.rotation, orbit,
                    1f - Mathf.Exp(-smooth * Time.deltaTime));
            }
            else
            {
                Vector3 desiredPosition = target.position + Vector3.up * height - orbit * Vector3.forward * distance;
                Vector3 lookPoint = target.position + Vector3.up * 1.65f;
                transform.position = Vector3.Lerp(transform.position, desiredPosition,
                    1f - Mathf.Exp(-smooth * Time.deltaTime));
                Quaternion desiredRotation = Quaternion.LookRotation(lookPoint - transform.position, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation,
                    1f - Mathf.Exp(-smooth * Time.deltaTime));
            }
        }
    }
}