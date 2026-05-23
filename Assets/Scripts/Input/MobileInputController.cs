using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Camera;
using EmpiresRTS.UI;

namespace EmpiresRTS.Input
{
    /// <summary>
    /// Mobil dokunmatik kontroller: sec, surukle, komut, iki parmak pan, pinch zoom.
    /// </summary>
    public class MobileInputController : MonoBehaviour
    {
        [SerializeField] private SelectionManager selectionManager;
        [SerializeField] private RTSCamera rtsCamera;
        [SerializeField] private float minDragDistance = 25f;
        [SerializeField] private float pinchZoomSpeed = 0.5f;

        private Vector2 touchStart;
        private bool isDragging;
        private float lastPinchDistance;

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
                isDragging = false;
                return;
            }

            Touch touch = UnityEngine.Input.GetTouch(0);
            if (MobileUI.IsTouchOverUI(touch.position))
                return;

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    touchStart = touch.position;
                    isDragging = false;
                    break;

                case TouchPhase.Moved:
                    if (Vector2.Distance(touch.position, touchStart) > minDragDistance)
                        isDragging = true;
                    break;

                case TouchPhase.Ended:
                    if (isDragging)
                        selectionManager.BoxSelectScreenRect(GetDragRect(touch.position));
                    else
                        HandleTap(touch.position);
                    isDragging = false;
                    break;
            }
        }

        private void HandleTap(Vector2 screenPos)
        {
            var ray = UnityEngine.Camera.main.ScreenPointToRay(screenPos);
            if (!Physics.Raycast(ray, out RaycastHit hit, 500f))
            {
                if (selectionManager.HasSelection)
                    selectionManager.IssueCommandAtScreenPosition(screenPos);
                else
                    selectionManager.ClearSelection();
                return;
            }

            var selectable = hit.collider.GetComponent<Selectable>();
            if (selectable != null && selectable.Owner == GameManager.Instance.HumanPlayer)
            {
                selectionManager.ClearSelection();
                selectionManager.SelectAtScreenPosition(screenPos);
            }
            else if (selectionManager.HasSelection)
            {
                selectionManager.IssueCommandAtScreenPosition(screenPos);
            }
        }

        private void HandleTwoFingerPan()
        {
            Touch t0 = UnityEngine.Input.GetTouch(0);
            Touch t1 = UnityEngine.Input.GetTouch(1);

            if (t0.phase == TouchPhase.Moved || t1.phase == TouchPhase.Moved)
            {
                Vector2 avgDelta = (t0.deltaPosition + t1.deltaPosition) * 0.5f;
                rtsCamera?.Pan(avgDelta * 0.15f);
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
            rtsCamera?.ZoomPinch(delta * pinchZoomSpeed * Time.deltaTime);
        }

        private Rect GetDragRect(Vector2 end)
        {
            Vector2 min = Vector2.Min(touchStart, end);
            Vector2 max = Vector2.Max(touchStart, end);
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }
    }
}
