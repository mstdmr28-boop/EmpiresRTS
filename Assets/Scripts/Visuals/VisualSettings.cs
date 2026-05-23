using UnityEngine;

namespace EmpiresRTS.Visuals
{
    /// <summary>
    /// KayKit 3D Android'de materyal sorunu yasiyor — mobilde prosedural kullan.
    /// </summary>
    public static class VisualSettings
    {
        public static bool UseKayKit3D => !Application.isMobilePlatform;
    }
}
