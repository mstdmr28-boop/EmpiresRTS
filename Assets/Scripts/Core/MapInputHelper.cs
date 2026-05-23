using UnityEngine;

namespace EmpiresRTS.Core
{
    /// <summary>
    /// Harita dokunusu icin zemin raycast.
    /// </summary>
    public static class MapInputHelper
    {
        public static bool TryGetGroundPoint(Vector2 screenPos, out Vector3 point)
        {
            point = Vector3.zero;
            var cam = UnityEngine.Camera.main;
            if (cam == null) return false;

            var ray = cam.ScreenPointToRay(screenPos);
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
                    return true;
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
            if (col.GetComponentInParent<Buildings.Building>() != null) return true;
            if (col.GetComponentInParent<Resources.ResourceNode>() != null) return true;
            return false;
        }

        private static bool IsGroundCollider(Collider col)
        {
            return MapPlacementValidator.IsWalkableGround(col);
        }
    }
}
