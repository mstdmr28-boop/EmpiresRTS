using UnityEngine;
using EmpiresRTS.Buildings;
using EmpiresRTS.Resources;

namespace EmpiresRTS.Core
{
    public static class MapPlacementValidator
    {
        public static bool IsValidBuildingSite(Vector3 position, Vector2Int size)
        {
            if (!MapSettings.IsInsidePlayable(position)) return false;
            if (IsFootprintInWater(position, size)) return false;

            var half = new Vector3(size.x * 0.95f, 0.6f, size.y * 0.95f);
            var center = position + new Vector3(0f, 0.6f, 0f);
            var overlaps = Physics.OverlapBox(center, half, Quaternion.identity);

            foreach (var col in overlaps)
            {
                if (col == null) continue;
                if (col.gameObject.name == "BuildingPreview") continue;
                if (IsWalkableGround(col)) continue;
                if (IsTree(col)) return false;
                if (col.GetComponentInParent<Building>() != null) return false;
                if (col.GetComponentInParent<ResourceNode>() != null) return false;
                if (IsWaterCollider(col)) return false;
                if (IsMountainCollider(col)) return false;
            }

            return true;
        }

        public static bool IsValidResourceSpawn(Vector3 position)
        {
            if (!MapSettings.IsInsidePlayable(position)) return false;
            if (WaterZone.IsInWater(position)) return false;

            var overlaps = Physics.OverlapSphere(position + Vector3.up, 2f);
            foreach (var col in overlaps)
            {
                if (col == null) continue;
                if (IsTree(col)) return false;
                if (IsWaterCollider(col)) return false;
                if (IsMountainCollider(col)) return false;
                if (col.GetComponentInParent<Building>() != null) return false;
            }
            return true;
        }

        public static Vector3 RandomLandPosition(float minRadius = 8f, int maxAttempts = 40)
        {
            for (int i = 0; i < maxAttempts; i++)
            {
                var pos = MapSettings.RandomPlayablePosition(minRadius);
                if (IsValidResourceSpawn(pos))
                    return pos;
            }
            return new Vector3(-60f, 0f, -60f);
        }

        public static bool CanUnitStandAt(Vector3 pos)
        {
            pos.y = 0f;
            float safeRadius = MapSettings.PlayableRadius - MapSettings.MountainSafeMargin;
            if (pos.magnitude > safeRadius) return false;
            if (WaterZone.IsInWater(pos)) return false;
            if (IsInMountain(pos)) return false;
            return true;
        }

        public static bool IsInMountain(Vector3 pos)
        {
            var overlaps = Physics.OverlapSphere(pos + Vector3.up, 1.2f);
            foreach (var col in overlaps)
            {
                if (IsMountainCollider(col)) return true;
            }
            return false;
        }

        private static bool IsFootprintInWater(Vector3 position, Vector2Int size)
        {
            float hx = size.x;
            float hz = size.y;
            var corners = new[]
            {
                position + new Vector3(-hx, 0, -hz),
                position + new Vector3(hx, 0, -hz),
                position + new Vector3(-hx, 0, hz),
                position + new Vector3(hx, 0, hz),
                position
            };
            foreach (var c in corners)
            {
                if (WaterZone.IsInWater(c)) return true;
            }
            return false;
        }

        public static bool IsTree(Collider col)
        {
            if (col == null) return false;
            if (col.gameObject.name == "Tree") return true;
            return col.GetComponentInParent<Transform>()?.name == "Tree";
        }

        public static bool IsWaterCollider(Collider col)
        {
            if (col == null) return false;
            string n = col.gameObject.name;
            return n.Contains("Water") || col.GetComponent<WaterBlocker>() != null;
        }

        public static bool IsMountainCollider(Collider col)
        {
            if (col == null) return false;
            if (col.GetComponent<MountainBlocker>() != null) return true;
            return col.gameObject.name.Contains("Mountain");
        }

        public static bool IsWalkableGround(Collider col)
        {
            if (col == null) return false;
            if (IsWaterCollider(col)) return false;
            string n = col.gameObject.name;
            if (n.Contains("Terrain") || n.Contains("Grass") || n.Contains("Path") ||
                n.Contains("Infinite") || n.Contains("Ground"))
                return true;
            return col.bounds.size.y <= 1.5f && col.bounds.center.y <= 1f && !IsTree(col);
        }
    }
}
