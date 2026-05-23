using UnityEngine;

namespace EmpiresRTS.Core
{
  /// <summary>
  /// Su yuzeyinde hafif dalga animasyonu.
  /// </summary>
  public class WaterShimmer : MonoBehaviour
  {
    private Vector3 baseScale;
    private Material mat;
    private float phase;

    private void Start()
    {
      baseScale = transform.localScale;
      var rend = GetComponent<Renderer>();
      if (rend != null) mat = rend.material;
    }

    private void Update()
    {
      phase += Time.deltaTime * 0.8f;
      float wave = 1f + Mathf.Sin(phase) * 0.012f;
      transform.localScale = new Vector3(baseScale.x * wave, baseScale.y, baseScale.z * (1f + Mathf.Cos(phase * 0.7f) * 0.012f));

      if (mat != null && mat.HasProperty("_Color"))
      {
        float b = 0.08f * Mathf.Sin(phase * 1.3f);
        mat.color = new Color(0.12f + b, 0.38f + b, 0.72f + b, 0.88f);
      }
    }
  }
}
