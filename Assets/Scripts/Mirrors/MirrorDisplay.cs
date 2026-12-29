using UnityEngine;
using UnityEngine.UI;

namespace UzbekistanTruckSimulator.Mirrors
{
    [DisallowMultipleComponent]
    public sealed class MirrorDisplay : MonoBehaviour
    {
        [SerializeField] private Camera mirrorCamera;
        [SerializeField] private RawImage display;
        [SerializeField] private RenderTexture targetTexture;
        [SerializeField] private bool flipHorizontal = true;

        private void Awake()
        {
            if (mirrorCamera == null || display == null || targetTexture == null)
            {
                Debug.LogError("MirrorDisplay is missing a camera, RawImage or RenderTexture.", this);
                enabled = false;
                return;
            }

            mirrorCamera.targetTexture = targetTexture;
            display.texture = targetTexture;

            Vector3 scale = display.rectTransform.localScale;
            scale.x = Mathf.Abs(scale.x) * (flipHorizontal ? -1f : 1f);
            display.rectTransform.localScale = scale;
        }

        private void OnDestroy()
        {
            if (mirrorCamera != null && mirrorCamera.targetTexture == targetTexture)
                mirrorCamera.targetTexture = null;
        }
    }
}
