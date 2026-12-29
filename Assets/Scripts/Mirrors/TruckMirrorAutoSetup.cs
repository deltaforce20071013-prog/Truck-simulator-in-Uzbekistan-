using UnityEngine;
using UnityEngine.UI;

namespace UzbekistanTruckSimulator.Mirrors
{
    /// <summary>Creates four truck-mounted mirror housings and four live camera displays at runtime.</summary>
    [DisallowMultipleComponent]
    public sealed class TruckMirrorAutoSetup : MonoBehaviour
    {
        private readonly Camera[] cameras = new Camera[4];
        private readonly RenderTexture[] textures = new RenderTexture[4];
        private static readonly string[] Labels = { "REAR", "LEFT DOWN", "RIGHT DOWN", "FRONT DOWN" };

        private void Awake()
        {
            CreatePhysicalMirrors();
            CreateMirrorViews();
        }

        private void CreatePhysicalMirrors()
        {
            CreateHousing("LeftMirrorHousing", new Vector3(-1.42f, 2.45f, 2.35f), new Vector3(0.48f, 0.34f, 0.16f));
            CreateHousing("RightMirrorHousing", new Vector3(1.42f, 2.45f, 2.35f), new Vector3(0.48f, 0.34f, 0.16f));
            CreateHousing("LeftLowerMirrorHousing", new Vector3(-0.72f, 1.85f, 2.72f), new Vector3(0.38f, 0.24f, 0.12f));
            CreateHousing("RightLowerMirrorHousing", new Vector3(0.72f, 1.85f, 2.72f), new Vector3(0.38f, 0.24f, 0.12f));
        }

        private void CreateHousing(string objectName, Vector3 localPosition, Vector3 scale)
        {
            GameObject housing = GameObject.CreatePrimitive(PrimitiveType.Cube);
            housing.name = objectName;
            housing.transform.SetParent(transform, false);
            housing.transform.localPosition = localPosition;
            housing.transform.localScale = scale;
            Collider collider = housing.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            Renderer renderer = housing.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material = new Material(Shader.Find("Standard"));
                renderer.material.color = new Color(0.07f, 0.08f, 0.09f);
            }
        }

        private void CreateMirrorViews()
        {
            GameObject canvasObject = new GameObject("TruckMirrorDisplays",
                typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 15;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            Vector3[] localPositions =
            {
                new Vector3(0f, 2.65f, -2.45f),
                new Vector3(-1.5f, 2.2f, 2.0f),
                new Vector3(1.5f, 2.2f, 2.0f),
                new Vector3(0.75f, 1.9f, 2.8f)
            };
            Vector3[] localAngles =
            {
                new Vector3(8f, 180f, 0f),
                new Vector3(22f, -55f, 0f),
                new Vector3(22f, 55f, 0f),
                new Vector3(48f, 0f, 0f)
            };

            for (int i = 0; i < 4; i++)
            {
                GameObject cameraObject = new GameObject("MirrorCamera_" + Labels[i].Replace(" ", ""));
                cameraObject.transform.SetParent(transform, false);
                cameraObject.transform.localPosition = localPositions[i];
                cameraObject.transform.localRotation = Quaternion.Euler(localAngles[i]);
                Camera mirrorCamera = cameraObject.AddComponent<Camera>();
                mirrorCamera.fieldOfView = 75f;
                mirrorCamera.nearClipPlane = 0.08f;
                mirrorCamera.farClipPlane = 90f;
                mirrorCamera.depth = -10f;
                mirrorCamera.enabled = true;
                cameras[i] = mirrorCamera;

                textures[i] = new RenderTexture(256, 128, 16, RenderTextureFormat.ARGB32);
                textures[i].name = "TruckMirrorRT_" + i;
                textures[i].Create();
                mirrorCamera.targetTexture = textures[i];

                GameObject panel = new GameObject("Mirror_" + Labels[i].Replace(" ", "_"),
                    typeof(RectTransform), typeof(RawImage));
                panel.transform.SetParent(canvas.transform, false);
                RectTransform rect = panel.GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(0.02f + i * 0.245f, 0.91f);
                rect.anchorMax = new Vector2(0.255f + i * 0.245f, 0.99f);
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
                RawImage image = panel.GetComponent<RawImage>();
                image.texture = textures[i];
                image.color = Color.white;
            }
        }

        private void OnDestroy()
        {
            for (int i = 0; i < textures.Length; i++)
            {
                if (cameras[i] != null) cameras[i].targetTexture = null;
                if (textures[i] == null) continue;
                textures[i].Release();
                Destroy(textures[i]);
            }
        }
    }
}