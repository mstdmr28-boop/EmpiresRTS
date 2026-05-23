using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Camera;
using EmpiresRTS.UI;
using EmpiresRTS.Buildings;
using EmpiresRTS.Units;
using EmpiresRTS.Data;

namespace EmpiresRTS.Input
{
    /// <summary>
    /// Mobil: tek parmak = gez/sec, iki parmak = zoom veya alan secimi.
    /// </summary>
    public class MobileInputController : MonoBehaviour
    {
        [SerializeField] private SelectionManager selectionManager;
        [SerializeField] private RTSCamera rtsCamera;
        [SerializeField] private float tapThreshold = 18f;
        [SerializeField] private float pinchZoomSpeed = 0.9f;
        [SerializeField] private float dragPanSpeed = 0.28f;
        [SerializeField] private float boxSelectMinDrag = 36f;
        [SerializeField] private float pinchDetectDelta = 4f;

        private Vector2 touchStart;
        private bool isPanning;
        private bool startedOnUI;
        private float blockTapUntil;

        private bool twoFingerActive;
        private Vector2 twoFingerStartA;
        private Vector2 twoFingerStartB;
        private float lastTwoFingerDist;
        private bool twoFingerBoxMode;
        private bool twoFingerPinchMode;
        private bool twoFingerModeLocked;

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
            if (touchCount == 0)
            {
                if (twoFingerActive)
                    EndTwoFingerGesture();
                twoFingerActive = false;
                return;
            }

            if (touchCount >= 2)
            {
                HandleTwoFingerGesture();
                isPanning = false;
                return;
            }

            if (twoFingerActive)
                EndTwoFingerGesture();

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

        private void HandleTwoFingerGesture()
        {
            Touch t0 = UnityEngine.Input.GetTouch(0);
            Touch t1 = UnityEngine.Input.GetTouch(1);

            if (MobileUI.IsTouchOverUI(t0.position) || MobileUI.IsTouchOverUI(t1.position))
                return;

            float currentDist = Vector2.Distance(t0.position, t1.position);

            if (!twoFingerActive)
            {
                twoFingerActive = true;
                twoFingerStartA = t0.position;
                twoFingerStartB = t1.position;
                lastTwoFingerDist = currentDist;
                twoFingerBoxMode = false;
                twoFingerPinchMode = false;
                twoFingerModeLocked = false;
                return;
            }

            float framePinch = currentDist - lastTwoFingerDist;
            float dragA = Vector2.Distance(t0.position, twoFingerStartA);
            float dragB = Vector2.Distance(t1.position, twoFingerStartB);

            if (!twoFingerModeLocked)
            {
                if (Mathf.Abs(framePinch) > pinchDetectDelta)
                {
                    twoFingerPinchMode = true;
                    twoFingerModeLocked = true;
                    selectionManager?.CancelMobileBoxSelect();
                }
                else if (dragA > boxSelectMinDrag && dragB > boxSelectMinDrag)
                {
                    twoFingerBoxMode = true;
                    twoFingerModeLocked = true;
                    selectionManager?.BeginMobileBoxSelect(t0.position, t1.position);
                }
            }

            if (twoFingerPinchMode)
            {
                if (Mathf.Abs(framePinch) > 0.2f)
                    rtsCamera?.ZoomPinch(framePinch * pinchZoomSpeed);
            }
            else if (twoFingerBoxMode)
            {
                selectionManager?.UpdateMobileBoxSelect(t0.position, t1.position);
            }

            lastTwoFingerDist = currentDist;
        }

        private void EndTwoFingerGesture()
        {
            if (twoFingerBoxMode)
                selectionManager?.FinishMobileBoxSelect();
            else
                selectionManager?.CancelMobileBoxSelect();

            twoFingerActive = false;
            twoFingerBoxMode = false;
            twoFingerPinchMode = false;
            twoFingerModeLocked = false;
            blockTapUntil = Time.unscaledTime + 0.35f;
        }

        private void HandleTap(Vector2 screenPos)
        {
            if (Time.unscaledTime < blockTapUntil)
                return;

            var placer = FindObjectOfType<BuildingPlacer>();
            bool placingOrPending = MobileUI.HasPendingMapAction || (placer?.IsPlacing ?? false);

            if (placingOrPending)
            {
                MobileUI.HandleMapTap(screenPos);
                return;
            }

            var human = GameManager.Instance?.HumanPlayer;

            if (TryFindVillager(screenPos, human, out Villager villager))
            {
                selectionManager.ClearSelection();
                selectionManager.SelectUnit(villager.Selectable);
                MobileUI.ClosePopup();
                MobileUI.OpenWorkerPopup();
                return;
            }

            if (TryFindMilitaryUnit(screenPos, human, out MilitaryUnit military))
            {
                selectionManager.ClearSelection();
                selectionManager.SelectUnit(military.Selectable);
                MobileUI.ClosePopup();
                return;
            }

            if (TryFindPlayerBuilding(screenPos, human, out Building playerBuilding))
            {
                selectionManager.SelectBuildingAtScreenPosition(screenPos);
                return;
            }

            if (MobileUI.TrySetRallyFromMapTap(screenPos))
                return;

            if (selectionManager.HasSelection)
                selectionManager.IssueCommandAtScreenPosition(screenPos);
            else
            {
                selectionManager.ClearSelection();
                MobileUI.ClosePopup();
            }
        }

        private static bool TryFindVillager(Vector2 screenPos, Player human, out Villager villager)
        {
            villager = null;
            if (human == null) return false;

            var ray = UnityEngine.Camera.main.ScreenPointToRay(screenPos);
            var hits = Physics.RaycastAll(ray, 500f);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            foreach (var hit in hits)
            {
                var v = hit.collider.GetComponentInParent<Villager>();
                if (v != null && v.Owner == human)
                {
                    villager = v;
                    return true;
                }
            }
            return false;
        }

        private static bool TryFindMilitaryUnit(Vector2 screenPos, Player human, out MilitaryUnit military)
        {
            military = null;
            if (human == null) return false;

            var ray = UnityEngine.Camera.main.ScreenPointToRay(screenPos);
            var hits = Physics.RaycastAll(ray, 500f);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            foreach (var hit in hits)
            {
                var m = hit.collider.GetComponentInParent<MilitaryUnit>();
                if (m != null && m.Owner == human)
                {
                    military = m;
                    return true;
                }
            }
            return false;
        }

        private static bool TryFindPlayerBuilding(Vector2 screenPos, Player human, out Building building)
        {
            building = null;
            if (human == null) return false;

            var ray = UnityEngine.Camera.main.ScreenPointToRay(screenPos);
            var hits = Physics.RaycastAll(ray, 500f);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            foreach (var hit in hits)
            {
                var b = hit.collider.GetComponentInParent<Building>();
                if (b != null && b.Owner == human)
                {
                    building = b;
                    return true;
                }
            }
            return false;
        }
    }
}
