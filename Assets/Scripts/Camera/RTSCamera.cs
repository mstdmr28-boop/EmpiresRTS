using UnityEngine;
using EmpiresRTS.Core;

namespace EmpiresRTS.Camera
{
    public class RTSCamera : MonoBehaviour
    {
        [SerializeField] private float panSpeed = 22f;
        [SerializeField] private float minZoom = 12f;
        [SerializeField] private float maxZoom = 55f;
        [SerializeField] private float minFov = 28f;
        [SerializeField] private float maxFov = 58f;

        private UnityEngine.Camera cam;
        private float currentZoom = 32f;

        private void Awake()
        {
            cam = GetComponent<UnityEngine.Camera>();
            if (cam == null)
                cam = gameObject.AddComponent<UnityEngine.Camera>();

            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.5f, 0.68f, 0.88f);
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 2500f;
            cam.fieldOfView = 48f;
            currentZoom = 32f;

            transform.rotation = Quaternion.Euler(48f, 35f, 0f);

            if (PlatformHelper.UseMobileControls)
            {
                Screen.sleepTimeout = SleepTimeout.NeverSleep;
                Screen.orientation = ScreenOrientation.LandscapeLeft;
            }

            ApplyZoomVisuals();
        }

        private void Update()
        {
            if (!PlatformHelper.UseMobileControls)
            {
                HandleKeyboardPan();
                HandleMouseZoom();
            }
            ClampPosition();
        }

        public void Pan(Vector2 delta)
        {
            var forward = transform.forward;
            forward.y = 0f;
            forward.Normalize();
            var right = transform.right;
            right.y = 0f;
            right.Normalize();

            transform.position -= (right * delta.x + forward * delta.y) * panSpeed * 0.014f;
        }

        /// <summary>
        /// delta: iki parmak arasi mesafe farki (piksel).
        /// </summary>
        public void ZoomPinch(float delta)
        {
            currentZoom -= delta * 0.12f;
            currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
            ApplyZoomVisuals();
        }

        private void ApplyZoomVisuals()
        {
            float t = (currentZoom - minZoom) / (maxZoom - minZoom);
            cam.fieldOfView = Mathf.Lerp(minFov, maxFov, t);

            var pos = transform.position;
            float targetY = Mathf.Lerp(14f, 52f, t);
            float forwardOffset = Mathf.Lerp(-22f, -48f, t);
            var look = pos + transform.forward * (-forwardOffset);
            pos.y = targetY;
            transform.position = pos;
        }

        private void HandleKeyboardPan()
        {
            float h = UnityEngine.Input.GetAxisRaw("Horizontal");
            float v = UnityEngine.Input.GetAxisRaw("Vertical");
            if (Mathf.Approximately(h, 0f) && Mathf.Approximately(v, 0f)) return;
            Pan(new Vector2(h, v) * Time.deltaTime * 120f);
        }

        private void HandleMouseZoom()
        {
            float scroll = UnityEngine.Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Approximately(scroll, 0f)) return;
            ZoomPinch(scroll * 400f);
        }

        public void FocusOn(Vector3 worldPoint)
        {
            transform.position = worldPoint + new Vector3(-25f, currentZoom * 0.9f, -25f);
            transform.LookAt(worldPoint + Vector3.up * 1.5f);
            ApplyZoomVisuals();
            ClampPosition();
        }

        private void ClampPosition()
        {
            var pos = transform.position;
            float limit = MapSettings.CameraPanRadius;
            pos.x = Mathf.Clamp(pos.x, -limit, limit);
            pos.z = Mathf.Clamp(pos.z, -limit, limit);
            transform.position = pos;
        }
    }
}
