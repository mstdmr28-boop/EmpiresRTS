using UnityEngine;

namespace EmpiresRTS.Core
{
    public static class PlatformHelper
    {
        public static bool IsMobile =>
            Application.isMobilePlatform ||
            Application.platform == RuntimePlatform.Android ||
            Application.platform == RuntimePlatform.IPhonePlayer;

        public static bool IsEditor =>
            Application.isEditor;

        public static bool UseMobileControls =>
            IsMobile || (IsEditor && ForceMobileInEditor);

        /// <summary>
        /// Editor'de mobil UI test etmek icin true yapin.
        /// </summary>
        public static bool ForceMobileInEditor = false;
    }
}
