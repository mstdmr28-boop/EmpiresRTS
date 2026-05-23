using UnityEngine;

namespace EmpiresRTS.Input
{
    /// <summary>
    /// Mobile touch controls: tap to select, drag to box-select, second finger pan.
    /// </summary>
    public class TouchInputHandler : MonoBehaviour
    {
        [SerializeField] private SelectionManager selectionManager;
        [SerializeField] private float minDragDistance = 20f;

        private Vector2 touchStart;
        private bool isDragging;
        private int panFingerId = -1;

        private void Update()
        {
            if (UnityEngine.Input.touchCount == 0) return;

            HandlePrimaryTouch();
            HandlePanTouch();
        }

        private void HandlePrimaryTouch()
        {
            if (UnityEngine.Input.touchCount == 0) return;

            Touch touch = UnityEngine.Input.GetTouch(0);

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
                    if (!isDragging)
                        SimulateClick(touch.position);
                    break;
            }
        }

        private void HandlePanTouch()
        {
            if (UnityEngine.Input.touchCount < 2) return;

            Touch panTouch = UnityEngine.Input.GetTouch(1);
            var camera = FindObjectOfType<Camera.RTSCamera>();
            if (camera == null) return;

            if (panTouch.phase == TouchPhase.Moved)
                camera.Pan(panTouch.deltaPosition * 0.05f);
        }

        private void SimulateClick(Vector2 screenPosition)
        {
            // SelectionManager handles mouse; emulate for touch builds
            var ray = Camera.main.ScreenPointToRay(screenPosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 500f))
            {
                var selectable = hit.collider.GetComponent<Core.Selectable>();
                selectable?.OnSelected();
            }
        }
    }
}
