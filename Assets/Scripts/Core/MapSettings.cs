using UnityEngine;

namespace EmpiresRTS.Core
{
    /// <summary>
    /// Gorsel harita genis, oynanabilir alan sinirli.
    /// </summary>
    public static class MapSettings
    {
        public const float PlayableRadius = 165f;
        public const float VisualRadius = 660f;
        public const float CameraPanRadius = 540f;
        public const float MountainSafeMargin = 10f;

        public static bool IsInsidePlayable(Vector3 pos)
        {
            pos.y = 0f;
            return pos.magnitude <= PlayableRadius;
        }

        public static Vector3 ClampToPlayable(Vector3 pos)
        {
            pos.y = 0f;
            if (pos.magnitude <= PlayableRadius) return pos;
            return pos.normalized * PlayableRadius;
        }

        public static Vector3 RandomPlayablePosition(float minRadius = 10f)
        {
            float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            float radius = Random.Range(minRadius, PlayableRadius - 5f);
            return new Vector3(Mathf.Cos(angle) * radius, 0, Mathf.Sin(angle) * radius);
        }
    }
}
