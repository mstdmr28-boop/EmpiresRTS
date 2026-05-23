using UnityEngine;
using UnityEngine.SceneManagement;
using EmpiresRTS.Data;

namespace EmpiresRTS.Core
{
    /// <summary>
    /// APK acildiginda sahne bos kalsa bile oyunu baslatir.
    /// </summary>
    public static class GameAutoLoader
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureGameRunning()
        {
            if (Object.FindObjectOfType<GameBootstrap>() != null) return;
            if (Object.FindObjectOfType<GameManager>() != null) return;

            var go = new GameObject("GameBootstrap");
            go.AddComponent<GameBootstrap>();
        }
    }
}
