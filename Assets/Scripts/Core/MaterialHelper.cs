using UnityEngine;

namespace EmpiresRTS.Core
{
  /// <summary>
  /// Android'de Standard shader build'e dahil olmayabilir — guvenli fallback + prosedural doku.
  /// </summary>
  public static class MaterialHelper
  {
    private static Shader cachedShader;
    private static readonly System.Collections.Generic.Dictionary<int, Texture2D> textureCache =
        new System.Collections.Generic.Dictionary<int, Texture2D>();

    public static Material CreateColoredMaterial(Color color)
    {
      var shader = GetSafeShader();
      if (shader == null)
        return null;

      var mat = new Material(shader);
      if (mat.HasProperty("_Color"))
        mat.color = color;
      if (mat.HasProperty("_MainTex"))
        mat.mainTexture = GetSolidTexture(color);
      return mat;
    }

    public static Material CreateTexturedMaterial(Color baseColor, TextureKind kind)
    {
      var shader = GetSafeShader();
      if (shader == null) return null;

      var mat = new Material(shader);
      var tex = GetProceduralTexture(kind, baseColor);
      if (mat.HasProperty("_MainTex"))
        mat.mainTexture = tex;
      if (mat.HasProperty("_Color"))
        mat.color = Color.white;
      return mat;
    }

    public static void ApplyColor(Renderer renderer, Color color)
    {
      if (renderer == null) return;
      var mat = CreateColoredMaterial(color);
      if (mat != null)
        renderer.sharedMaterial = mat;
    }

    public static void ApplyTexture(Renderer renderer, Color baseColor, TextureKind kind)
    {
      if (renderer == null) return;
      var mat = CreateTexturedMaterial(baseColor, kind);
      if (mat != null)
        renderer.sharedMaterial = mat;
    }

    public static void ApplyColor(GameObject obj, Color color)
    {
      ApplyColor(obj.GetComponent<Renderer>(), color);
    }

    public static void ApplyTexture(GameObject obj, Color baseColor, TextureKind kind)
    {
      ApplyTexture(obj.GetComponent<Renderer>(), baseColor, kind);
    }

    public enum TextureKind
    {
      Grass,
      Dirt,
      Wood,
      Stone,
      Gold,
      Water,
      Leaf,
      Bark
    }

    private static Texture2D GetSolidTexture(Color color)
    {
      int key = color.GetHashCode();
      if (textureCache.TryGetValue(key, out var tex) && tex != null)
        return tex;

      tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
      var px = new Color[16];
      for (int i = 0; i < px.Length; i++) px[i] = color;
      tex.SetPixels(px);
      tex.filterMode = FilterMode.Bilinear;
      tex.wrapMode = TextureWrapMode.Repeat;
      tex.Apply();
      textureCache[key] = tex;
      return tex;
    }

    private static Texture2D GetProceduralTexture(TextureKind kind, Color baseColor)
    {
      int key = ((int)kind * 997) ^ baseColor.GetHashCode();
      if (textureCache.TryGetValue(key, out var tex) && tex != null)
        return tex;

      const int size = 32;
      tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
      var px = new Color[size * size];

      for (int y = 0; y < size; y++)
      for (int x = 0; x < size; x++)
      {
        float u = x / (float)size;
        float v = y / (float)size;
        float n = HashNoise(x, y) * 0.15f;
        Color c = baseColor;

        switch (kind)
        {
          case TextureKind.Grass:
            c = Color.Lerp(baseColor, baseColor * 0.85f, HashNoise(x * 2, y * 2));
            c.g += n;
            break;
          case TextureKind.Dirt:
            c = Color.Lerp(baseColor, baseColor * 1.1f, HashNoise(x + 3, y + 7));
            break;
          case TextureKind.Wood:
            c = Color.Lerp(baseColor * 0.9f, baseColor * 1.05f, Mathf.Abs(Mathf.Sin(v * 18f)) * 0.5f + n);
            break;
          case TextureKind.Stone:
            c = Color.Lerp(baseColor, baseColor * 0.8f, HashNoise(x * 3, y * 3) * 0.6f);
            break;
          case TextureKind.Gold:
            c = Color.Lerp(baseColor, Color.white, HashNoise(x, y) * 0.35f);
            break;
          case TextureKind.Water:
            c = Color.Lerp(baseColor, baseColor * 1.2f, Mathf.Sin(u * 12f + v * 8f) * 0.08f);
            c.a = 0.85f;
            break;
          case TextureKind.Leaf:
            c = Color.Lerp(baseColor, baseColor * 0.7f, HashNoise(x, y) * 0.4f);
            break;
          case TextureKind.Bark:
            c = Color.Lerp(baseColor * 0.85f, baseColor, Mathf.Abs(Mathf.Sin(v * 24f)) * 0.4f);
            break;
        }

        px[y * size + x] = c;
      }

      tex.SetPixels(px);
      tex.filterMode = FilterMode.Bilinear;
      tex.wrapMode = TextureWrapMode.Repeat;
      tex.Apply();
      textureCache[key] = tex;
      return tex;
    }

    private static float HashNoise(int x, int y)
    {
      int n = x * 374761393 + y * 668265263;
      n = (n ^ (n >> 13)) * 1274126177;
      return (n & 0xFFFF) / 65535f;
    }

    private static Shader GetSafeShader()
    {
      if (cachedShader != null) return cachedShader;

      string[] candidates =
      {
        "Unlit/Texture",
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
