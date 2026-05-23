using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Data;
using EmpiresRTS.Units;
using EmpiresRTS.UI;

namespace EmpiresRTS.Buildings
{
    public class BuildingPlacer : MonoBehaviour
    {
        [SerializeField] private LayerMask groundLayer;
        [SerializeField] private Material validPlacementMaterial;
        [SerializeField] private Material invalidPlacementMaterial;

        private BuildingData pendingBuilding;
        private Player owner;
        private GameObject previewObject;
        private bool isPlacing;

        public bool IsPlacing => isPlacing;

        public void StartPlacement(BuildingData buildingData, Player player)
        {
            if (buildingData == null || player == null) return;

            pendingBuilding = buildingData;
            owner = player;
            isPlacing = true;

            previewObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
            previewObject.name = "BuildingPreview";
            previewObject.transform.localScale = new Vector3(
                buildingData.size.x * 2f,
                2f,
                buildingData.size.y * 2f
            );

            var collider = previewObject.GetComponent<Collider>();
            if (collider != null)
                Destroy(collider);
        }

        private void Update()
        {
            if (!isPlacing || pendingBuilding == null) return;

            if (UnityEngine.Input.GetMouseButtonDown(1) ||
                (PlatformHelper.UseMobileControls && UnityEngine.Input.touchCount == 2))
            {
                CancelPlacement();
                return;
            }

            Vector2 pointerPos = GetPointerPosition();
            if (!GetGroundHit(pointerPos, out RaycastHit hit)) return;

            previewObject.transform.position = SnapToGrid(hit.point);

            bool valid = IsValidPlacement(previewObject.transform.position);
            UpdatePreviewMaterial(valid);

            if (WasConfirmPressed() && valid)
                ConfirmPlacement(previewObject.transform.position);
        }

        private Vector2 GetPointerPosition()
        {
            if (PlatformHelper.UseMobileControls && UnityEngine.Input.touchCount > 0)
                return UnityEngine.Input.GetTouch(0).position;
            return UnityEngine.Input.mousePosition;
        }

        private bool WasConfirmPressed()
        {
            if (PlatformHelper.UseMobileControls)
            {
                if (UnityEngine.Input.touchCount == 1)
                {
                    var t = UnityEngine.Input.GetTouch(0);
                    return t.phase == TouchPhase.Ended && !MobileUI.IsTouchOverUI(t.position);
                }
                return false;
            }
            return UnityEngine.Input.GetMouseButtonDown(0);
        }

        private bool GetGroundHit(Vector2 screenPos, out RaycastHit hit)
        {
            Ray ray = UnityEngine.Camera.main.ScreenPointToRay(screenPos);
            if (groundLayer.value == 0)
                return Physics.Raycast(ray, out hit, 500f);
            return Physics.Raycast(ray, out hit, 500f, groundLayer);
        }

        private void ConfirmPlacement(Vector3 position)
        {
            if (!owner.CanAfford(pendingBuilding.GetCosts()))
                return;

            owner.SpendResources(pendingBuilding.GetCosts());

            var building = BuildingFactory.CreateBuilding(
                pendingBuilding.buildingType,
                position,
                owner,
                startBuilt: false
            );

            CancelPlacement();
        }

        public void CancelPlacementPublic() => CancelPlacement();

        private void CancelPlacement()
        {
            isPlacing = false;
            pendingBuilding = null;
            owner = null;

            if (previewObject != null)
                Destroy(previewObject);
        }

        private Vector3 SnapToGrid(Vector3 position)
        {
            return new Vector3(
                Mathf.Round(position.x / 2f) * 2f,
                0f,
                Mathf.Round(position.z / 2f) * 2f
            );
        }

        private bool IsValidPlacement(Vector3 position)
        {
            if (!MapSettings.IsInsidePlayable(position))
                return false;

            var halfExtents = new Vector3(pendingBuilding.size.x, 1f, pendingBuilding.size.y);
            return !Physics.CheckBox(position + Vector3.up, halfExtents);
        }

        private void UpdatePreviewMaterial(bool valid)
        {
            if (previewObject == null) return;
            var renderer = previewObject.GetComponent<Renderer>();
            if (renderer == null) return;

            renderer.material.color = valid
                ? new Color(0.2f, 0.8f, 0.2f, 0.5f)
                : new Color(0.8f, 0.2f, 0.2f, 0.5f);
        }
    }
}
