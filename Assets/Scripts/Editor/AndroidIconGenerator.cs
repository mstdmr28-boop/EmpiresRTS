#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace EmpiresRTS.Editor
{
  public static class AndroidIconGenerator
  {
    [MenuItem("EmpiresRTS/Generate App Icon")]
    public static void GenerateIcon()
    {
      const int size = 512;
      var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);

      for (int y = 0; y < size; y++)
      {
        for (int x = 0; x < size; x++)
        {
          float dx = (x - size / 2f) / (size / 2f);
          float dy = (y - size / 2f) / (size / 2f);
          bool inCircle = dx * dx + dy * dy < 0.85f;

          if (inCircle)
          {
            bool gold = y > size * 0.55f;
            tex.SetPixel(x, y, gold
              ? new Color(0.85f, 0.65f, 0.15f)
              : new Color(0.15f, 0.35f, 0.55f));
          }
          else
          {
            tex.SetPixel(x, y, Color.clear);
          }
        }
      }

      tex.Apply();

      Directory.CreateDirectory("Assets/Icons");
      var path = "Assets/Icons/app_icon.png";
      File.WriteAllBytes(path, tex.EncodeToPNG());
      AssetDatabase.Refresh();

      var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
      var icons = new Texture2D[] { icon, icon, icon, icon, icon, icon };
      PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Android, icons);
      PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown, icons);

      Debug.Log("Uygulama ikonu olusturuldu: " + path);
    }
  }
}
#endif
