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

        public IReadOnlyList<Selectable> Selected => selectedUnits;
        public bool HasSelection => selectedUnits.Count > 0;
        public Building SelectedBuilding => selectedBuilding;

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

            if (building.Data != null && building.Data.buildingType == BuildingType.TownCenter)
                MobileUI.OpenTownCenterPopup(building);
        }

        public void BoxSelectScreenRect(Rect bounds)
        {
            ClearSelection();

            foreach (var unit in GameManager.Instance.AllUnits)
            {
                if (unit == null || unit.Owner != GameManager.Instance.HumanPlayer)
                    continue;

                var screenPos = mainCamera.WorldToScreenPoint(unit.transform.position);
                if (bounds.Contains(screenPos))
                    SelectSingle(unit.Selectable);
            }
        }

        public void IssueCommandAtScreenPosition(Vector2 screenPos)
        {
            if (selectedUnits.Count == 0) return;

            var ray = mainCamera.ScreenPointToRay(screenPos);
            if (!Physics.Raycast(ray, out RaycastHit hit, 500f))
                return;

            var resourceNode = hit.collider.GetComponentInParent<ResourceNode>();
            var building = hit.collider.GetComponentInParent<Building>();

            foreach (var selectable in selectedUnits)
            {
                var villager = selectable.GetComponent<Villager>();
                if (villager == null)
                {
                    selectable.GetComponent<Unit>()?.MoveTo(hit.point);
                    continue;
                }

                if (resourceNode != null)
                {
                    villager.GatherFrom(resourceNode);
                    MobileUI.ShowToast(Villager.TaskNameForResource(resourceNode.Type));
                }
                else if (building != null && !building.IsConstructed)
                {
                    villager.BuildAt(building);
                    MobileUI.ShowToast("Insaat yapiyor");
                }
                else
                {
                    villager.MoveTo(hit.point);
                    MobileUI.ShowToast("Hareket ediyor");
                }
            }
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
        }

        private Rect GetSelectionBounds(Vector2 end)
        {
            Vector2 min = Vector2.Min(selectionStart, end);
            Vector2 max = Vector2.Max(selectionStart, end);
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }
    }
}
