using System.Collections.Generic;
using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Units;
using EmpiresRTS.Resources;
using EmpiresRTS.Buildings;

namespace EmpiresRTS.Input
{
    public class SelectionManager : MonoBehaviour
    {
        [SerializeField] private LayerMask selectableLayer;
        [SerializeField] private RectTransform selectionBox;

        private readonly List<Selectable> selectedUnits = new List<Selectable>();
        private Vector2 selectionStart;
        private bool isSelecting;
        private Camera mainCamera;

        public IReadOnlyList<Selectable> Selected => selectedUnits;

        private void Start()
        {
            mainCamera = Camera.main;
            if (selectionBox != null)
                selectionBox.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (UnityEngine.Input.GetMouseButtonDown(0))
            {
                selectionStart = UnityEngine.Input.mousePosition;
                isSelecting = true;
            }

            if (UnityEngine.Input.GetMouseButton(0) && isSelecting)
                UpdateSelectionBox();

            if (UnityEngine.Input.GetMouseButtonUp(0) && isSelecting)
            {
                isSelecting = false;
                if (selectionBox != null)
                    selectionBox.gameObject.SetActive(false);

                if (Vector2.Distance(selectionStart, UnityEngine.Input.mousePosition) < 5f)
                    SingleSelect();
                else
                    BoxSelect();
            }

            if (UnityEngine.Input.GetMouseButtonDown(1))
                HandleRightClick();
        }

        private void SingleSelect()
        {
            ClearSelection();
            var hit = RaycastSelectable();
            if (hit != null)
                SelectSingle(hit);
        }

        private void BoxSelect()
        {
            ClearSelection();
            var bounds = GetSelectionBounds();

            foreach (var unit in GameManager.Instance.AllUnits)
            {
                if (unit == null || unit.Owner != GameManager.Instance.HumanPlayer)
                    continue;

                var screenPos = mainCamera.WorldToScreenPoint(unit.transform.position);
                if (bounds.Contains(screenPos))
                    SelectSingle(unit.Selectable);
            }
        }

        private void HandleRightClick()
        {
            if (selectedUnits.Count == 0) return;

            var ray = mainCamera.ScreenPointToRay(UnityEngine.Input.mousePosition);
            if (!Physics.Raycast(ray, out RaycastHit hit, 500f))
                return;

            var resourceNode = hit.collider.GetComponent<ResourceNode>();
            var building = hit.collider.GetComponent<Building>();

            foreach (var selectable in selectedUnits)
            {
                var villager = selectable.GetComponent<Villager>();
                if (villager == null) continue;

                if (resourceNode != null)
                    villager.GatherFrom(resourceNode);
                else if (building != null && !building.IsConstructed)
                    villager.BuildAt(building);
                else
                    selectable.GetComponent<Unit>()?.MoveTo(hit.point);
            }
        }

        private Selectable RaycastSelectable()
        {
            var ray = mainCamera.ScreenPointToRay(UnityEngine.Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 500f, selectableLayer))
                return hit.collider.GetComponent<Selectable>();
            return null;
        }

        private void SelectSingle(Selectable selectable)
        {
            if (selectable == null) return;
            if (selectable.Owner != GameManager.Instance.HumanPlayer) return;

            selectedUnits.Add(selectable);
            selectable.OnSelected();
        }

        private void ClearSelection()
        {
            foreach (var s in selectedUnits)
                s.OnDeselected();
            selectedUnits.Clear();
        }

        private void UpdateSelectionBox()
        {
            if (selectionBox == null) return;
            selectionBox.gameObject.SetActive(true);

            Vector2 current = UnityEngine.Input.mousePosition;
            Vector2 min = Vector2.Min(selectionStart, current);
            Vector2 max = Vector2.Max(selectionStart, current);

            selectionBox.anchoredPosition = min;
            selectionBox.sizeDelta = max - min;
        }

        private Rect GetSelectionBounds()
        {
            Vector2 min = Vector2.Min(selectionStart, UnityEngine.Input.mousePosition);
            Vector2 max = Vector2.Max(selectionStart, UnityEngine.Input.mousePosition);
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }
    }
}
