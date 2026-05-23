using UnityEngine;
using EmpiresRTS.Core;

namespace EmpiresRTS.Camera
{
    public class RTSCamera : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float panSpeed = 20f;
        [SerializeField] private float edgePanBorder = 20f;
        [SerializeField] private bool enableEdgePan = true;

        [Header("Zoom")]
        [SerializeField] private float zoomSpeed = 500f;
        [SerializeField] private float minZoom = 10f;
        [SerializeField] private float maxZoom = 60f;

        [Header("Rotation")]
        [SerializeField] private float rotationSpeed = 100f;
        [SerializeField] private float minPitch = 30f;
        [SerializeField] private float maxPitch = 70f;

        [Header("Bounds")]
        [SerializeField] private float mapSize = 100f;

        private UnityEngine.Camera cam;
        private float currentZoom = 30f;
        private float currentRotationY;
        private float currentPitch = 45f;

        private void Awake()
        {
            cam = GetComponent<UnityEngine.Camera>();
            if (cam == null)
                cam = gameObject.AddComponent<UnityEngine.Camera>();

            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.45f, 0.65f, 0.85f);
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 2000f;
            cam.depth = 0;
            cam.orthographic = false;
            cam.fieldOfView = 55f;

            transform.rotation = Quaternion.Euler(currentPitch, currentRotationY, 0f);

            if (PlatformHelper.UseMobileControls)
            {
                enableEdgePan = false;
                Screen.sleepTimeout = SleepTimeout.NeverSleep;
                Screen.orientation = ScreenOrientation.LandscapeLeft;
            }
        }

        private void Update()
        {
            if (!PlatformHelper.UseMobileControls)
            {
                HandleKeyboardPan();
                if (enableEdgePan)
                    HandleEdgePan();
                HandleMouseZoom();
                HandleRotation();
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

            transform.position -= (right * delta.x + forward * delta.y) * panSpeed * 0.012f;
        }

        public void ZoomPinch(float delta)
        {
            currentZoom -= delta * 0.05f;
            currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
            transform.position += transform.forward * (-delta * 0.08f);
            ApplyZoomHeight();
        }

        private void ApplyZoomHeight()
        {
            var pos = transform.position;
            pos.y = Mathf.Lerp(minZoom * 0.35f, maxZoom * 0.85f, (currentZoom - minZoom) / (maxZoom - minZoom));
            transform.position = pos;
        }

        private void HandleKeyboardPan()
        {
            float h = UnityEngine.Input.GetAxisRaw("Horizontal");
            float v = UnityEngine.Input.GetAxisRaw("Vertical");
            if (Mathf.Approximately(h, 0f) && Mathf.Approximately(v, 0f)) return;

            Pan(new Vector2(h, v) * Time.deltaTime * 100f);
        }

        private void HandleEdgePan()
        {
            Vector2 mouse = UnityEngine.Input.mousePosition;
            Vector2 delta = Vector2.zero;

            if (mouse.x < edgePanBorder) delta.x = -1f;
            else if (mouse.x > Screen.width - edgePanBorder) delta.x = 1f;

            if (mouse.y < edgePanBorder) delta.y = -1f;
            else if (mouse.y > Screen.height - edgePanBorder) delta.y = 1f;

            if (delta != Vector2.zero)
                Pan(delta * Time.deltaTime * 100f);
        }

        private void HandleMouseZoom()
        {
            float scroll = UnityEngine.Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Approximately(scroll, 0f)) return;

            currentZoom -= scroll * zoomSpeed * Time.deltaTime;
            currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
            transform.position += transform.forward * (-scroll * zoomSpeed * Time.deltaTime);
        }

        private void HandleRotation()
        {
            if (UnityEngine.Input.GetKey(KeyCode.Q))
                currentRotationY -= rotationSpeed * Time.deltaTime;
            if (UnityEngine.Input.GetKey(KeyCode.E))
                currentRotationY += rotationSpeed * Time.deltaTime;

            if (UnityEngine.Input.GetKey(KeyCode.R))
                currentPitch += rotationSpeed * 0.5f * Time.deltaTime;
            if (UnityEngine.Input.GetKey(KeyCode.F))
                currentPitch -= rotationSpeed * 0.5f * Time.deltaTime;

            currentPitch = Mathf.Clamp(currentPitch, minPitch, maxPitch);
            transform.rotation = Quaternion.Euler(currentPitch, currentRotationY, 0f);
        }

        public void FocusOn(Vector3 worldPoint)
        {
            transform.position = worldPoint + new Vector3(0, currentZoom * 0.65f, -currentZoom * 0.75f);
            transform.LookAt(worldPoint + Vector3.up * 2f);
            currentPitch = transform.eulerAngles.x;
            currentRotationY = transform.eulerAngles.y;
            ApplyZoomHeight();
            ClampPosition();
        }

        private void ClampPosition()
        {
            var pos = transform.position;
            pos.x = Mathf.Clamp(pos.x, -mapSize, mapSize);
            pos.z = Mathf.Clamp(pos.z, -mapSize, mapSize);
            pos.y = Mathf.Clamp(pos.y, minZoom, maxZoom);
            transform.position = pos;
        }
    }
}
