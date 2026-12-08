using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace sung_wook
{
    public class ScreenLetterbox : MonoBehaviour
    {
        public const float TargetAspect = 16f / 9f;

        private const float PlaneDistance = 10f;
        private const float ScanInterval  = 0.25f;

        private static readonly Vector3 CameraPosition = new Vector3(0f, -1000f, 0f);

        private Camera background;
        private Camera uiCamera;
        private Camera target;
        private float  nextScan;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Create()
        {
            var go = new GameObject(nameof(ScreenLetterbox));
            DontDestroyOnLoad(go);
            go.AddComponent<ScreenLetterbox>();
        }

        public static Rect Fit(float width, float height)
        {
            if (width <= 0f || height <= 0f) return new Rect(0f, 0f, 1f, 1f);

            float aspect = width / height;
            if (aspect > TargetAspect)
            {
                float w = TargetAspect / aspect;
                return new Rect((1f - w) * 0.5f, 0f, w, 1f);
            }

            float h = aspect / TargetAspect;
            return new Rect(0f, (1f - h) * 0.5f, 1f, h);
        }

        private void Awake()
        {
            background                 = CreateCamera("LetterboxBackground");
            background.depth           = -100f;
            background.clearFlags      = CameraClearFlags.SolidColor;
            background.backgroundColor = Color.black;
            background.cullingMask     = 0;

            uiCamera             = CreateCamera("ScreenUICamera");
            uiCamera.cullingMask = 0;
            uiCamera.depth       = 100f;

            Refresh(true);
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
        }

        private void HandleSceneLoaded(UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode)
        {
            Refresh(true);
        }

        private void LateUpdate()
        {
            Refresh(Time.unscaledTime >= nextScan);
        }

        private Camera CreateCamera(string cameraName)
        {
            var go = new GameObject(cameraName);
            go.transform.SetParent(transform, false);
            go.transform.position = CameraPosition;

            var cam              = go.AddComponent<Camera>();
            cam.orthographic     = true;
            cam.orthographicSize = 5f;
            cam.nearClipPlane    = 0.1f;
            cam.farClipPlane     = PlaneDistance * 2f;

            var data                  = cam.GetUniversalAdditionalCameraData();
            data.renderType           = CameraRenderType.Base;
            data.renderPostProcessing = false;
            return cam;
        }

        private void Refresh(bool scan)
        {
            var main = Camera.main;
            if (main != target) Attach(main);

            RenderTexture texture = target != null ? target.targetTexture : null;
            float width  = texture != null ? texture.width  : Screen.width;
            float height = texture != null ? texture.height : Screen.height;

            Rect rect = Fit(width, height);
            if (target != null) target.rect = rect;
            uiCamera.rect          = rect;
            uiCamera.targetTexture = texture;

            background.targetTexture = texture;
            background.enabled       = rect.width < 1f || rect.height < 1f;

            if (!scan) return;

            nextScan = Time.unscaledTime + ScanInterval;
            ConvertCanvases();
        }

        private void Attach(Camera main)
        {
            if (target != null)
            {
                var previous = target.GetUniversalAdditionalCameraData();
                if (previous.cameraStack != null) previous.cameraStack.Remove(uiCamera);
            }

            target = main;

            var data = uiCamera.GetUniversalAdditionalCameraData();
            var mainData = target != null ? target.GetUniversalAdditionalCameraData() : null;

            if (mainData == null || mainData.renderType != CameraRenderType.Base || mainData.cameraStack == null)
            {
                data.renderType            = CameraRenderType.Base;
                uiCamera.clearFlags        = CameraClearFlags.SolidColor;
                uiCamera.backgroundColor   = Color.black;
                return;
            }

            data.renderType = CameraRenderType.Overlay;
            if (!mainData.cameraStack.Contains(uiCamera)) mainData.cameraStack.Add(uiCamera);
        }

        private void ConvertCanvases()
        {
            int mask = uiCamera.cullingMask;

            foreach (var canvas in FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (canvas.renderMode != RenderMode.ScreenSpaceOverlay || !IsRoot(canvas)) continue;

                canvas.renderMode    = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera   = uiCamera;
                canvas.planeDistance = PlaneDistance;

                foreach (var child in canvas.GetComponentsInChildren<Canvas>(true))
                    mask |= 1 << child.gameObject.layer;
            }

            uiCamera.cullingMask = mask;
        }

        private static bool IsRoot(Canvas canvas)
        {
            var parent = canvas.transform.parent;
            return parent == null || parent.GetComponentInParent<Canvas>(true) == null;
        }
    }
}
