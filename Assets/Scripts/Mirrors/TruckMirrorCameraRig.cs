using UnityEngine;
using UnityEngine.UI;

namespace UzbekistanTruckSimulator.Mirrors
{
    /// <summary>
    /// Drives independent mirror cameras from truck-mounted anchor transforms.
    /// Assign one camera, anchor, RenderTexture and RawImage for each mirror.
    /// Suggested order: rear, left, right-down, front-down.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TruckMirrorCameraRig : MonoBehaviour
    {
        [SerializeField] private Camera[] mirrorCameras;
        [SerializeField] private Transform[] cameraAnchors;
        [SerializeField] private RenderTexture[] mirrorTextures;
        [SerializeField] private RawImage[] mirrorDisplays;
        [SerializeField] private bool[] flipHorizontally;

        private bool configurationValid;

        private void Awake()
        {
            configurationValid = ValidateConfiguration();
            if (!configurationValid)
            {
                Debug.LogError(
                    "TruckMirrorCameraRig: camera, anchor, texture and display arrays must have the same non-zero length, with no missing entries.",
                    this);
                enabled = false;
                return;
            }

            for (int i = 0; i < mirrorCameras.Length; i++)
            {
                mirrorCameras[i].targetTexture = mirrorTextures[i];
                mirrorDisplays[i].texture = mirrorTextures[i];

                bool flip = flipHorizontally != null &&
                    i < flipHorizontally.Length && flipHorizontally[i];
                Vector3 scale = mirrorDisplays[i].rectTransform.localScale;
                scale.x = Mathf.Abs(scale.x) * (flip ? -1f : 1f);
                mirrorDisplays[i].rectTransform.localScale = scale;
            }
        }

        private void LateUpdate()
        {
            if (!configurationValid) return;

            for (int i = 0; i < mirrorCameras.Length; i++)
            {
                Transform anchor = cameraAnchors[i];
                if (anchor == null || mirrorCameras[i] == null) continue;

                mirrorCameras[i].transform.SetPositionAndRotation(
                    anchor.position, anchor.rotation);
            }
        }

        private bool ValidateConfiguration()
        {
            if (mirrorCameras == null || cameraAnchors == null ||
                mirrorTextures == null || mirrorDisplays == null)
                return false;

            int count = mirrorCameras.Length;
            if (count == 0 || cameraAnchors.Length != count ||
                mirrorTextures.Length != count || mirrorDisplays.Length != count)
                return false;

            for (int i = 0; i < count; i++)
            {
                if (mirrorCameras[i] == null || cameraAnchors[i] == null ||
                    mirrorTextures[i] == null || mirrorDisplays[i] == null)
                    return false;
            }

            return true;
        }

        private void OnDestroy()
        {
            if (mirrorCameras == null || mirrorTextures == null) return;

            int count = Mathf.Min(mirrorCameras.Length, mirrorTextures.Length);
            for (int i = 0; i < count; i++)
            {
                if (mirrorCameras[i] != null &&
                    mirrorCameras[i].targetTexture == mirrorTextures[i])
                    mirrorCameras[i].targetTexture = null;
            }
        }
    }
}