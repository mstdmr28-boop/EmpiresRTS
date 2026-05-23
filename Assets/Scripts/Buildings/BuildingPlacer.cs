using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Data;
using EmpiresRTS.UI;

namespace EmpiresRTS.Buildings
{
    public class BuildingPlacer : MonoBehaviour
    {
        private BuildingData pendingBuilding;
        private Player owner;
        private GameObject previewObject;
        private bool isPlacing;

        private Building lastPlaced;

        public bool IsPlacing => isPlacing;
        public Building LastPlaced => lastPlaced;
        public BuildingType PendingType => pendingBuilding != null ? pendingBuilding.buildingType : BuildingType.House;

        public void StartPlacement(BuildingData buildingData, Player player)
        {
            if (buildingData == null || player == null) return;

            pendingBuilding = buildingData;
            owner = player;
            isPlacing = true;

            if (previewObject != null) Destroy(previewObject);

            previewObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
            previewObject.name = "BuildingPreview";
            previewObject.transform.localScale = new Vector3(
                buildingData.size.x * 2f, 1.5f, buildingData.size.y * 2f);

            var col = previewObject.GetComponent<Collider>();
            if (col != null) Destroy(col);

            var rend = previewObject.GetComponent<Renderer>();
            if (rend != null)
                rend.material.color = new Color(0.2f, 0.85f, 0.3f, 0.45f);

            MobileUI.ShowToast($"{BuildingUnlocks.GetDisplayName(buildingData.buildingType)} — haritaya dokun");
        }

        private void Update()
        {
            if (!isPlacing || pendingBuilding == null || previewObject == null) return;

            Vector2 pointer = GetPointerPosition();
            if (TryGetGroundPoint(pointer, out Vector3 point))
            {
                previewObject.transform.position = SnapToGrid(point);
                bool valid = IsValidPlacement(previewObject.transform.position);
                var rend = previewObject.GetComponent<Renderer>();
                if (rend != null)
                    rend.material.color = valid
                        ? new Color(0.2f, 0.85f, 0.3f, 0.45f)
                        : new Color(0.85f, 0.2f, 0.2f, 0.45f);
            }
        }

        /// <summary>Mobil dokunus ile insaat baslat. Basarili ise true.</summary>
        public bool TryConfirmAt(Vector2 screenPos)
        {
            if (!isPlacing || pendingBuilding == null || owner == null) return false;
            if (MobileUI.IsTouchOverUI(screenPos)) return false;

            if (!TryGetGroundPoint(screenPos, out Vector3 point))
            {
                MobileUI.ShowToast("Zemin bulunamadi");
                return false;
            }
            point = SnapToGrid(point);
            if (!IsValidPlacement(point))
            {
                MobileUI.ShowToast("Buraya insaat yapilamaz");
                return false;
            }
            if (!owner.CanAfford(pendingBuilding.GetCosts()))
            {
                var msg = ResourceHelper.GetShortageMessage(owner, pendingBuilding.GetCosts());
                MobileUI.ShowToast(msg ?? "Yeterli kaynak yok!");
                return false;
            }

            owner.SpendResources(pendingBuilding.GetCosts());
            lastPlaced = BuildingFactory.CreateBuilding(
                pendingBuilding.buildingType, point, owner, startBuilt: false);

            MobileUI.ShowToast($"Insaat basladi ({Mathf.RoundToInt(pendingBuilding.buildTime)} sn)");
            CancelPlacement();
            return lastPlaced != null;
        }

        public void CancelPlacementPublic() => CancelPlacement();

        private void CancelPlacement()
        {
            isPlacing = false;
            pendingBuilding = null;
            owner = null;
            if (previewObject != null)
            {
                Destroy(previewObject);
                previewObject = null;
            }
        }

        private static Vector2 GetPointerPosition()
        {
            if (PlatformHelper.UseMobileControls && UnityEngine.Input.touchCount > 0)
                return UnityEngine.Input.GetTouch(0).position;
            return UnityEngine.Input.mousePosition;
        }

        private static bool TryGetGroundPoint(Vector2 screenPos, out Vector3 point)
        {
            point = Vector3.zero;
            var ray = UnityEngine.Camera.main.ScreenPointToRay(screenPos);
            var hits = Physics.RaycastAll(ray, 800f);
            if (hits.Length == 0) return false;

            float best = float.MaxValue;
            bool found = false;
            foreach (var hit in hits)
            {
                if (hit.collider == null) continue;
                if (IsBlockingCollider(hit.collider)) continue;
                if (!IsGroundCollider(hit.collider)) continue;

                if (hit.distance < best)
                {
                    best = hit.distance;
                    point = hit.point;
                    found = true;
                }
            }

            if (!found)
            {
                foreach (var hit in hits)
                {
                    if (hit.collider == null || IsBlockingCollider(hit.collider)) continue;
                    point = hit.point;
                    point.y = 0f;
                    found = true;
                    break;
                }
            }
            return found;
        }

        private static bool IsBlockingCollider(Collider col)
        {
            if (col == null) return true;
            if (col.gameObject.name == "BuildingPreview") return true;
            if (MapPlacementValidator.IsWaterCollider(col)) return true;
            if (col.GetComponentInParent<Units.Unit>() != null) return true;
            if (col.GetComponentInParent<Building>() != null) return true;
            if (col.GetComponentInParent<Resources.ResourceNode>() != null) return true;
            return false;
        }

        private static bool IsGroundCollider(Collider col)
        {
            return MapPlacementValidator.IsWalkableGround(col);
        }

        private static Vector3 SnapToGrid(Vector3 position)
        {
            return new Vector3(
                Mathf.Round(position.x / 2f) * 2f, 0f,
                Mathf.Round(position.z / 2f) * 2f);
        }

        private bool IsValidPlacement(Vector3 position)
        {
            if (pendingBuilding == null) return false;
            return MapPlacementValidator.IsValidBuildingSite(position, pendingBuilding.size);
        }
    }
}
