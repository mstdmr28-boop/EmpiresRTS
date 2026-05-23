using UnityEngine;

namespace EmpiresRTS.Visuals
{
    /// <summary>
    /// Birim sprite'larinin kameraya bakmasini saglar.
    /// </summary>
    public class BillboardSprite : MonoBehaviour
    {
        private void LateUpdate()
        {
            var cam = UnityEngine.Camera.main;
            if (cam == null) return;

            Vector3 dir = cam.transform.position - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.001f) return;
            transform.rotation = Quaternion.LookRotation(-dir.normalized, Vector3.up);
        }
    }
}
