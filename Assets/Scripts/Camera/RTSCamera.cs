using UnityEngine;
using EmpiresRTS.Core;

namespace EmpiresRTS.Camera
{
    public class RTSCamera : MonoBehaviour
    {
        [SerializeField] private float panSpeed = 22f;
        [SerializeField] private float minZoom = 10f;
        [SerializeField] private float maxZoom = 85f;
        [SerializeField] private float pitch = 52f;
        [SerializeField] private float yaw = 35f;

        private UnityEngine.Camera cam;
        private float currentZoom = 26f;
        private Vector3 lookTarget = Vector3.zero;

        private void Awake()
        {
            cam = GetComponent<UnityEngine.Camera>();
            if (cam == null)
                cam = gameObject.AddComponent<UnityEngine.Camera>();

            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.5f, 0.68f, 0.88f);
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 2500f;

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
        }

        public void Pan(Vector2 delta)
        {
            var rot = Quaternion.Euler(0f, yaw, 0f);
            var right = rot * Vector3.right;
            var forward = rot * Vector3.forward;
            lookTarget -= (right * delta.x + forward * delta.y) * panSpeed * 0.014f;
            ApplyZoomVisuals();
        }

        public void ZoomPinch(float delta)
        {
            currentZoom += delta * 0.09f;
            currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
            ApplyZoomVisuals();
        }

        private void ApplyZoomVisuals()
        {
            lookTarget.y = 0f;
            float limit = MapSettings.CameraPanRadius;
            lookTarget.x = Mathf.Clamp(lookTarget.x, -limit, limit);
            lookTarget.z = Mathf.Clamp(lookTarget.z, -limit, limit);

            float t = (currentZoom - minZoom) / (maxZoom - minZoom);
            float distance = Mathf.Lerp(24f, 130f, t);
            float height = Mathf.Lerp(20f, 105f, t);

            var orbitRot = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 offset = orbitRot * new Vector3(0f, 0f, -distance);
            offset.y = height;

            transform.rotation = orbitRot;
            transform.position = lookTarget + offset;
            cam.fieldOfView = Mathf.Lerp(36f, 48f, t);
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
            ZoomPinch(scroll * 350f);
        }

        public void FocusOn(Vector3 worldPoint)
        {
            lookTarget = worldPoint;
            lookTarget.y = 0f;
            currentZoom = 26f;
            ApplyZoomVisuals();
        }
    }
}
