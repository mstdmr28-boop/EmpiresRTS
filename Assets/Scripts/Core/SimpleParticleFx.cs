using UnityEngine;

namespace EmpiresRTS.Core
{
  public class SimpleParticleFx : MonoBehaviour
  {
    private Vector3 velocity;
    private float life = 0.8f;

    public void Launch(Vector3 vel) => velocity = vel;

    private void Update()
    {
      life -= Time.deltaTime;
      if (life <= 0f) { Destroy(gameObject); return; }
      velocity += Vector3.down * 4f * Time.deltaTime;
      transform.position += velocity * Time.deltaTime;
      transform.localScale *= 0.98f;
    }
  }
}
