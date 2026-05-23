using System;
using System.Collections;
using UnityEngine;

namespace EmpiresRTS.Core
{
  /// <summary>
  /// APK acilisinda aninda kamera + yukleme ekrani. Siyah ekrani onler.
  /// </summary>
  public class BootManager : MonoBehaviour
  {
    private static BootManager instance;
    private static bool bootStarted;

    public static string StatusText { get; private set; } = "EmpiresRTS baslatiliyor...";
    public static bool IsLoading { get; private set; } = true;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void OnGameStart()
    {
      if (bootStarted) return;
      bootStarted = true;

      EnsureCameraExists();

      var go = new GameObject("BootManager");
      instance = go.AddComponent<BootManager>();
      DontDestroyOnLoad(go);

      if (FindObjectOfType<GameBootstrap>() == null && FindObjectOfType<GameManager>() == null)
      {
        var bootstrap = new GameObject("GameBootstrap");
        bootstrap.AddComponent<GameBootstrap>();
      }
    }

    private static void EnsureCameraExists()
    {
      if (UnityEngine.Camera.main != null) return;

      var camGo = new GameObject("BootCamera");
      camGo.tag = "MainCamera";
      var cam = camGo.AddComponent<UnityEngine.Camera>();
      cam.clearFlags = CameraClearFlags.SolidColor;
      cam.backgroundColor = new Color(0.12f, 0.32f, 0.52f);
      cam.nearClipPlane = 0.3f;
      cam.farClipPlane = 2000f;
      cam.depth = -10;
      camGo.AddComponent<AudioListener>();
    }

    public static void SetStatus(string text)
    {
      StatusText = text;
    }

    public static void FinishLoading()
    {
      IsLoading = false;
    }

    public static void ShowError(string message)
    {
      IsLoading = true;
      StatusText = "HATA: " + message;
    }

    private void OnGUI()
    {
      if (!IsLoading) return;

      GUI.color = new Color(0, 0, 0, 0.85f);
      GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
      GUI.color = Color.white;

      var style = new GUIStyle(GUI.skin.label)
      {
        fontSize = Mathf.Clamp(Screen.height / 25, 18, 36),
        alignment = TextAnchor.MiddleCenter,
        wordWrap = true,
        normal = { textColor = Color.white }
      };

      GUI.Label(new Rect(20, Screen.height * 0.35f, Screen.width - 40, Screen.height * 0.3f), StatusText, style);

      var subStyle = new GUIStyle(style) { fontSize = style.fontSize - 4 };
      GUI.Label(new Rect(20, Screen.height * 0.65f, Screen.width - 40, 60),
        "Age of Empires tarzi RTS", subStyle);
    }
  }
}
