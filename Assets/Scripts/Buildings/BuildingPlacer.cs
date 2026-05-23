using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Data;
using EmpiresRTS.Units;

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

            if (Input.GetMouseButtonDown(1))
            {
                CancelPlacement();
                return;
            }

            if (!GetGroundHit(out RaycastHit hit)) return;

            previewObject.transform.position = SnapToGrid(hit.point);

            bool valid = IsValidPlacement(previewObject.transform.position);
            UpdatePreviewMaterial(valid);

            if (Input.GetMouseButtonDown(0) && valid)
                ConfirmPlacement(previewObject.transform.position);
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

        private bool GetGroundHit(out RaycastHit hit)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (groundLayer.value == 0)
                return Physics.Raycast(ray, out hit, 500f);
            return Physics.Raycast(ray, out hit, 500f, groundLayer);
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
