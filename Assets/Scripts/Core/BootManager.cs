using UnityEngine;

namespace EmpiresRTS.Core
{
  public class BootManager : MonoBehaviour
  {
    private static BootManager instance;
    private static Texture2D bgTexture;

    public static string StatusText { get; private set; } = "EmpiresRTS";
    public static bool IsLoading { get; private set; } = true;

    public static void EnsureBootUI()
    {
      EnsureCamera();
      if (instance != null) return;

      var go = new GameObject("BootManager");
      instance = go.AddComponent<BootManager>();
      DontDestroyOnLoad(go);
    }

    private static void EnsureCamera()
    {
      if (UnityEngine.Camera.main != null) return;

      var camGo = new GameObject("BootCamera");
      camGo.tag = "MainCamera";
      var cam = camGo.AddComponent<UnityEngine.Camera>();
      cam.clearFlags = CameraClearFlags.SolidColor;
      cam.backgroundColor = new Color(0.1f, 0.25f, 0.45f);
      cam.nearClipPlane = 0.1f;
      cam.farClipPlane = 500f;
      cam.depth = -100;
      camGo.AddComponent<AudioListener>();
    }

    public static void SetStatus(string text) => StatusText = text;

    public static void FinishLoading() => IsLoading = false;

    public static void ShowError(string msg)
    {
      IsLoading = true;
      StatusText = "HATA\n" + msg;
    }

    private void Awake()
    {
      if (bgTexture == null)
      {
        bgTexture = new Texture2D(1, 1);
        bgTexture.SetPixel(0, 0, new Color(0.08f, 0.15f, 0.28f));
        bgTexture.Apply();
      }
    }

    private void OnGUI()
    {
      if (!IsLoading) return;

      GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), bgTexture);

      int titleSize = Mathf.Clamp(Screen.height / 12, 28, 64);
      var titleStyle = new GUIStyle(GUI.skin.label)
      {
        fontSize = titleSize,
        fontStyle = FontStyle.Bold,
        alignment = TextAnchor.MiddleCenter,
        normal = { textColor = new Color(1f, 0.85f, 0.3f) }
      };

      var statusStyle = new GUIStyle(GUI.skin.label)
      {
        fontSize = Mathf.Clamp(Screen.height / 28, 16, 28),
        alignment = TextAnchor.MiddleCenter,
        wordWrap = true,
        normal = { textColor = Color.white }
      };

      GUI.Label(new Rect(0, Screen.height * 0.25f, Screen.width, titleSize + 20), "EmpiresRTS", titleStyle);
      GUI.Label(new Rect(20, Screen.height * 0.45f, Screen.width - 40, Screen.height * 0.3f), StatusText, statusStyle);
      GUI.Label(new Rect(0, Screen.height * 0.75f, Screen.width, 40), "Age of Empires tarzi RTS", statusStyle);
    }
  }
}
