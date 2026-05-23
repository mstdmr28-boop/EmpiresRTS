using UnityEngine;

namespace EmpiresRTS.Core
{
    /// <summary>
    /// Haritadaki deniz alani — MapVisualGenerator ile ayni olculer.
    /// </summary>
    public static class WaterZone
    {
        public static readonly Vector3 Center = new Vector3(156f, 0f, 0f);
        public static readonly Vector2 HalfExtents = new Vector2(52.5f, 135f);

        public static bool IsInWater(Vector3 pos)
        {
            return Mathf.Abs(pos.x - Center.x) <= HalfExtents.x &&
                   Mathf.Abs(pos.z - Center.z) <= HalfExtents.y;
        }

        public static bool IsNearWaterEdge(Vector3 pos, float margin = 4f)
        {
            if (IsInWater(pos)) return true;
            var expanded = new Vector2(HalfExtents.x + margin, HalfExtents.y + margin);
            return Mathf.Abs(pos.x - Center.x) <= expanded.x &&
                   Mathf.Abs(pos.z - Center.z) <= expanded.y &&
                   (Mathf.Abs(pos.x - Center.x) > HalfExtents.x - margin ||
                    Mathf.Abs(pos.z - Center.z) > HalfExtents.y - margin);
        }

        /// <summary>Su icindeyse en yakin karaya cikar.</summary>
        public static Vector3 NearestLandFrom(Vector3 point, float margin = 2.5f)
        {
            point.y = 0f;
            if (!IsInWater(point)) return point;

            float dx = point.x - Center.x;
            float dz = point.z - Center.z;
            float normX = Mathf.Abs(dx) / HalfExtents.x;
            float normZ = Mathf.Abs(dz) / HalfExtents.y;

            if (normX > normZ)
                point.x = dx > 0 ? Center.x + HalfExtents.x + margin : Center.x - HalfExtents.x - margin;
            else
                point.z = dz > 0 ? Center.z + HalfExtents.y + margin : Center.z - HalfExtents.y - margin;

            return point;
        }
    }
}
