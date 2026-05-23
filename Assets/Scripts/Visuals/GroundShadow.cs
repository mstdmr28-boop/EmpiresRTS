using UnityEngine;
using EmpiresRTS.Core;

namespace EmpiresRTS.Visuals
{
    /// <summary>
    /// Yumusak dairesel gölge — kare degil, yari saydam.
    /// </summary>
    public static class GroundShadow
    {
        public static void Attach(Transform parent, float radius)
        {
            var shadow = GameObject.CreatePrimitive(PrimitiveType.Quad);
            shadow.name = "GroundShadow";
            shadow.transform.SetParent(parent, false);
            shadow.transform.localPosition = new Vector3(0f, 0.025f, 0f);
            shadow.transform.localRotation = Quaternion.Euler(90f, Random.Range(0f, 360f), 0f);
            float size = radius * 1.45f;
            shadow.transform.localScale = new Vector3(size, size, 1f);

            var mat = MaterialHelper.CreateSoftShadowMaterial();
            if (mat != null)
                shadow.GetComponent<Renderer>().sharedMaterial = mat;

            MapVisualGenerator.RemoveCollider(shadow);
        }
    }
}
