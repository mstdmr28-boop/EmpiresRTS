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
      var shader = GetSafeShader();
      if (shader == null)
        return null;

      var mat = new Material(shader);
      if (mat.HasProperty("_Color"))
        mat.color = color;
      return mat;
    }

    public static void ApplyColor(Renderer renderer, Color color)
    {
      if (renderer == null) return;
      var mat = CreateColoredMaterial(color);
      if (mat != null)
        renderer.sharedMaterial = mat;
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
