using UnityEngine;

namespace EmpiresRTS.Core
{
  /// <summary>
  /// Android'de Standard shader build'e dahil olmayabilir — guvenli fallback.
  /// </summary>
  public static class MaterialHelper
  {
    private static Shader cachedShader;

    public static Material CreateColoredMaterial(Color color)
    {
      var mat = new Material(GetSafeShader());
      if (mat.HasProperty("_Color"))
        mat.color = color;
      return mat;
    }

    public static void ApplyColor(Renderer renderer, Color color)
    {
      if (renderer == null) return;
      renderer.sharedMaterial = CreateColoredMaterial(color);
    }

    public static void ApplyColor(GameObject obj, Color color)
    {
      ApplyColor(obj.GetComponent<Renderer>(), color);
    }

    private static Shader GetSafeShader()
    {
      if (cachedShader != null) return cachedShader;

      string[] candidates =
      {
        "Unlit/Color",
        "Mobile/Unlit (Supports Lightmap)",
        "Mobile/Diffuse",
        "Legacy Shaders/Diffuse",
        "Standard"
      };

      foreach (var name in candidates)
      {
        var shader = Shader.Find(name);
        if (shader != null)
        {
          cachedShader = shader;
          return cachedShader;
        }
      }

      cachedShader = Shader.Find("Hidden/InternalErrorShader");
      return cachedShader;
    }
  }
}
