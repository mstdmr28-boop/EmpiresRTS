using System.Collections.Generic;
using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Units;
using EmpiresRTS.Resources;
using EmpiresRTS.Buildings;
using EmpiresRTS.Data;
using EmpiresRTS.UI;

namespace EmpiresRTS.Input
{
    public class SelectionManager : MonoBehaviour
    {
        [SerializeField] private LayerMask selectableLayer;

        private readonly List<Selectable> selectedUnits = new List<Selectable>();
        private Building selectedBuilding;
        private Vector2 selectionStart;
        private bool isSelecting;
        private UnityEngine.Camera mainCamera;

        private bool mobileBoxSelecting;
        private Rect mobileBoxRect;

        public IReadOnlyList<Selectable> Selected => selectedUnits;
        public bool HasSelection => selectedUnits.Count > 0;
        public Building SelectedBuilding => selectedBuilding;
        public bool IsMobileBoxSelecting => mobileBoxSelecting;
        public Rect MobileBoxRect => mobileBoxRect;

        private void Start()
        {
            mainCamera = UnityEngine.Camera.main;
        }

        private void Update()
        {
            if (PlatformHelper.UseMobileControls) return;

            if (UnityEngine.Input.GetMouseButtonDown(0))
            {
                selectionStart = UnityEngine.Input.mousePosition;
                isSelecting = true;
            }

            if (UnityEngine.Input.GetMouseButtonUp(0) && isSelecting)
            {
                isSelecting = false;
                if (Vector2.Distance(selectionStart, UnityEngine.Input.mousePosition) < 5f)
                    SelectAtScreenPosition(UnityEngine.Input.mousePosition);
                else
                    BoxSelectScreenRect(GetSelectionBounds(UnityEngine.Input.mousePosition));
            }

            if (UnityEngine.Input.GetMouseButtonDown(1))
                IssueCommandAtScreenPosition(UnityEngine.Input.mousePosition);
        }

        public void ClearSelection()
        {
            foreach (var s in selectedUnits)
                s.OnDeselected();
            selectedUnits.Clear();
            selectedBuilding = null;
        }

        public void SelectUnit(Selectable selectable)
        {
            if (selectable == null) return;
            ClearSelection();
            selectedUnits.Add(selectable);
            selectable.OnSelected();
            selectedBuilding = null;
        }

        public void SelectAtScreenPosition(Vector2 screenPos)
        {
            ClearSelection();
            var hit = RaycastSelectable(screenPos);
            if (hit != null)
                SelectSingle(hit);
        }

        public void SelectBuildingAtScreenPosition(Vector2 screenPos)
        {
            var ray = mainCamera.ScreenPointToRay(screenPos);
            if (!Physics.Raycast(ray, out RaycastHit hit, 500f)) return;

            var building = hit.collider.GetComponentInParent<Building>();
            if (building == null || building.Owner != GameManager.Instance.HumanPlayer) return;

            ClearSelection();
            selectedBuilding = building;
            MobileUI.OpenBuildingPopup(building);
        }

        public void BeginMobileBoxSelect(Vector2 fingerA, Vector2 fingerB)
        {
            mobileBoxSelecting = true;
            UpdateMobileBoxSelect(fingerA, fingerB);
        }

        public void UpdateMobileBoxSelect(Vector2 fingerA, Vector2 fingerB)
        {
            Vector2 min = Vector2.Min(fingerA, fingerB);
            Vector2 max = Vector2.Max(fingerA, fingerB);
            mobileBoxRect = Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        public void FinishMobileBoxSelect()
        {
            if (!mobileBoxSelecting) return;
            mobileBoxSelecting = false;
            if (mobileBoxRect.width > 24f && mobileBoxRect.height > 24f)
                BoxSelectScreenRect(mobileBoxRect);
        }

        public void CancelMobileBoxSelect()
        {
            mobileBoxSelecting = false;
        }

        public void BoxSelectScreenRect(Rect bounds)
        {
            ClearSelection();
            MobileUI.ClosePopup();

            foreach (var unit in GameManager.Instance.AllUnits)
            {
                if (unit == null || unit.Owner != GameManager.Instance.HumanPlayer)
                    continue;

                var screenPos = mainCamera.WorldToScreenPoint(unit.transform.position);
                if (bounds.Contains(screenPos))
                    SelectSingle(unit.Selectable);
            }

            if (selectedUnits.Count > 0)
                MobileUI.ShowToast($"{selectedUnits.Count} birim secildi");
        }

        public void IssueCommandAtScreenPosition(Vector2 screenPos)
        {
            if (selectedUnits.Count == 0) return;

            var ray = mainCamera.ScreenPointToRay(screenPos);
            var hits = Physics.RaycastAll(ray, 500f);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            Unit enemyUnit = null;
            Building enemyBuilding = null;
            ResourceNode resourceNode = null;
            Building friendlyBuilding = null;

            foreach (var hit in hits)
            {
                if (hit.collider == null) continue;

                if (enemyUnit == null)
                {
                    var unit = hit.collider.GetComponentInParent<Unit>();
                    if (unit != null && unit.IsAlive && unit.Owner != GameManager.Instance.HumanPlayer)
                        enemyUnit = unit;
                }

                if (enemyBuilding == null)
                {
                    var building = hit.collider.GetComponentInParent<Building>();
                    if (building != null && building.IsAlive && building.Owner != GameManager.Instance.HumanPlayer)
                        enemyBuilding = building;
                }

                if (resourceNode == null)
                    resourceNode = hit.collider.GetComponentInParent<ResourceNode>();

                if (friendlyBuilding == null)
                {
                    var building = hit.collider.GetComponentInParent<Building>();
                    if (building != null && building.Owner == GameManager.Instance.HumanPlayer)
                        friendlyBuilding = building;
                }
            }

            if (!MapInputHelper.TryGetGroundPoint(screenPos, out Vector3 commandPoint))
            {
                if (hits.Length == 0) return;
                commandPoint = hits[0].point;
                commandPoint.y = 0f;
            }

            foreach (var selectable in selectedUnits)
            {
                var military = selectable.GetComponent<MilitaryUnit>();
                if (military != null)
                {
                    if (enemyUnit != null)
                    {
                        military.PlayerAttack(enemyUnit);
                        MobileUI.ShowToast("Saldir!");
                    }
                    else if (enemyBuilding != null)
                    {
                        var nearestEnemy = FindNearestEnemyUnitNear(enemyBuilding.transform.position, 8f);
                        if (nearestEnemy != null)
                            military.PlayerAttack(nearestEnemy);
                        else if (MapPlacementValidator.CanUnitStandAt(commandPoint))
                            military.PlayerMoveTo(commandPoint);
                        MobileUI.ShowToast("Saldir!");
                    }
                    else if (MapPlacementValidator.CanUnitStandAt(commandPoint))
                    {
                        military.PlayerMoveTo(commandPoint);
                        MobileUI.ShowToast("Hareket ediyor");
                    }
                    else
                        MobileUI.ShowToast("Oraya gidilemez");
                    continue;
                }

                var villager = selectable.GetComponent<Villager>();
                if (villager == null)
                {
                    selectable.GetComponent<Unit>()?.MoveTo(commandPoint);
                    continue;
                }

                if (resourceNode != null)
                {
                    villager.GatherFrom(resourceNode);
                    MobileUI.ShowToast(Villager.TaskNameForResource(resourceNode.Type));
                }
                else if (friendlyBuilding != null && !friendlyBuilding.IsConstructed)
                {
                    villager.BuildAt(friendlyBuilding);
                    MobileUI.ShowToast("Insaat yapiyor");
                }
                else
                {
                    if (!MapPlacementValidator.CanUnitStandAt(commandPoint))
                    {
                        MobileUI.ShowToast("Su uzerinde yuruyemez");
                        continue;
                    }
                    villager.MoveTo(commandPoint);
                    MobileUI.ShowToast("Hareket ediyor");
                }
            }
        }

        private static Unit FindNearestEnemyUnitNear(Vector3 position, float radius)
        {
            Unit nearest = null;
            float nearestDist = radius;
            foreach (var unit in GameManager.Instance.AllUnits)
            {
                if (unit == null || !unit.IsAlive || unit.Owner == GameManager.Instance.HumanPlayer)
                    continue;
                float dist = Vector3.Distance(position, unit.transform.position);
                if (dist < nearestDist)
                {
                    nearestDist = dist;
                    nearest = unit;
                }
            }
            return nearest;
        }

        private Selectable RaycastSelectable(Vector2 screenPos)
        {
            var ray = mainCamera.ScreenPointToRay(screenPos);
            if (selectableLayer.value != 0)
            {
                if (Physics.Raycast(ray, out RaycastHit hit, 500f, selectableLayer))
                    return hit.collider.GetComponentInParent<Selectable>();
            }

            if (Physics.Raycast(ray, out RaycastHit anyHit, 500f))
                return anyHit.collider.GetComponentInParent<Selectable>();

            return null;
        }

        private void SelectSingle(Selectable selectable)
        {
            if (selectable == null) return;
            if (selectable.Owner != GameManager.Instance.HumanPlayer) return;

            selectedUnits.Add(selectable);
            selectable.OnSelected();
            selectedBuilding = selectable.GetComponentInParent<Building>();

            if (selectable.GetComponent<Villager>() != null)
                MobileUI.OpenWorkerPopup();
            else if (selectable.GetComponent<MilitaryUnit>() != null)
                MobileUI.ShowToast("Asker secildi — dusmana dokun = saldir");
        }

        private Rect GetSelectionBounds(Vector2 end)
        {
            Vector2 min = Vector2.Min(selectionStart, end);
            Vector2 max = Vector2.Max(selectionStart, end);
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }
    }
}
