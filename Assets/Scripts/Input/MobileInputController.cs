using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Camera;
using EmpiresRTS.UI;
using EmpiresRTS.Buildings;

namespace EmpiresRTS.Input
{
    /// <summary>
    /// Mobil: tek parmak surukle = harita gez, iki parmak = zoom, dokun = sec/komut.
    /// </summary>
    public class MobileInputController : MonoBehaviour
    {
        [SerializeField] private SelectionManager selectionManager;
        [SerializeField] private RTSCamera rtsCamera;
        [SerializeField] private float tapThreshold = 18f;
        [SerializeField] private float pinchZoomSpeed = 1.2f;
        [SerializeField] private float dragPanSpeed = 0.28f;

        private Vector2 touchStart;
        private bool isPanning;
        private bool startedOnUI;
        private float lastPinchDistance;
        private float lastTapTime;
        private Vector2 lastTapPos;

        private void Awake()
        {
            if (selectionManager == null)
                selectionManager = FindObjectOfType<SelectionManager>();
            if (rtsCamera == null)
                rtsCamera = FindObjectOfType<RTSCamera>();
        }

        private void Update()
        {
            if (!PlatformHelper.UseMobileControls) return;

            int touchCount = UnityEngine.Input.touchCount;
            if (touchCount == 0) return;

            if (touchCount >= 2)
            {
                HandlePinchZoom();
                HandleTwoFingerPan();
                isPanning = false;
                return;
            }

            Touch touch = UnityEngine.Input.GetTouch(0);
            if (MobileUI.IsTouchOverUI(touch.position))
            {
                startedOnUI = true;
                return;
            }

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    touchStart = touch.position;
                    isPanning = false;
                    startedOnUI = false;
                    break;

                case TouchPhase.Moved:
                    if (startedOnUI) break;
                    float dist = Vector2.Distance(touch.position, touchStart);
                    if (dist > tapThreshold)
                    {
                        isPanning = true;
                        rtsCamera?.Pan(touch.deltaPosition * dragPanSpeed);
                    }
                    break;

                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    if (startedOnUI) break;
                    if (isPanning)
                    {
                        isPanning = false;
                        break;
                    }

                    if (Vector2.Distance(touch.position, touchStart) <= tapThreshold)
                        HandleTap(touch.position);
                    isPanning = false;
                    break;
            }
        }

        private void HandleTap(Vector2 screenPos)
        {
            float now = Time.time;
            if (now - lastTapTime < 0.35f && Vector2.Distance(screenPos, lastTapPos) < 40f)
            {
                rtsCamera?.ZoomPinch(-120f);
                lastTapTime = 0f;
                return;
            }
            lastTapTime = now;
            lastTapPos = screenPos;

            var ray = UnityEngine.Camera.main.ScreenPointToRay(screenPos);
            if (!Physics.Raycast(ray, out RaycastHit hit, 500f))
            {
                if (selectionManager.HasSelection)
                    selectionManager.IssueCommandAtScreenPosition(screenPos);
                else
                {
                    selectionManager.ClearSelection();
                    MobileUI.ClosePopup();
                }
                return;
            }

            var building = hit.collider.GetComponentInParent<Building>();
            if (building != null && building.Owner == GameManager.Instance.HumanPlayer)
            {
                if (building.Data != null && building.Data.buildingType == Data.BuildingType.TownCenter)
                {
                    selectionManager.SelectBuildingAtScreenPosition(screenPos);
                    return;
                }
            }

            var selectable = hit.collider.GetComponentInParent<Selectable>();
            if (selectable != null && selectable.Owner == GameManager.Instance.HumanPlayer)
            {
                MobileUI.ClosePopup();
                selectionManager.ClearSelection();
                selectionManager.SelectAtScreenPosition(screenPos);
                return;
            }

            if (selectionManager.HasSelection)
                selectionManager.IssueCommandAtScreenPosition(screenPos);
        }

        private void HandleTwoFingerPan()
        {
            Touch t0 = UnityEngine.Input.GetTouch(0);
            Touch t1 = UnityEngine.Input.GetTouch(1);

            if (t0.phase == TouchPhase.Moved || t1.phase == TouchPhase.Moved)
            {
                Vector2 avgDelta = (t0.deltaPosition + t1.deltaPosition) * 0.5f;
                rtsCamera?.Pan(avgDelta * dragPanSpeed * 1.5f);
            }
        }

        private void HandlePinchZoom()
        {
            Touch t0 = UnityEngine.Input.GetTouch(0);
            Touch t1 = UnityEngine.Input.GetTouch(1);

            float dist = Vector2.Distance(t0.position, t1.position);

            if (t0.phase == TouchPhase.Began || t1.phase == TouchPhase.Began)
            {
                lastPinchDistance = dist;
                return;
            }

            float delta = dist - lastPinchDistance;
            lastPinchDistance = dist;
            if (Mathf.Abs(delta) > 0.5f)
                rtsCamera?.ZoomPinch(delta * pinchZoomSpeed);
        }
    }
}
