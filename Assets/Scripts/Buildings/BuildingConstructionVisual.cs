using UnityEngine;
using EmpiresRTS.Core;

namespace EmpiresRTS.Buildings
{
    /// <summary>
    /// Insaat sirasinda iskele, buyume animasyonu ve ilerleme cubugu.
    /// </summary>
    public class BuildingConstructionVisual : MonoBehaviour
    {
        private Transform visualHolder;
        private GameObject scaffoldRoot;
        private Transform progressBar;
        private Transform progressFill;
        private float pulseTime;
        private bool isComplete;
        private float bounceTimer;

        public void BeginConstruction()
        {
            isComplete = false;
            bounceTimer = 0f;
            EnsureVisualHolder();
            CreateScaffold();
            CreateProgressBar();
            SetProgress(0f);
        }

        public void SetCompleteImmediate()
        {
            isComplete = true;
            EnsureVisualHolder();
            ApplyVisualScale(1f);
            if (scaffoldRoot != null) Destroy(scaffoldRoot);
            if (progressBar != null) Destroy(progressBar.gameObject);
        }

        public void SetProgress(float ratio)
        {
            ratio = Mathf.Clamp01(ratio);
            EnsureVisualHolder();

            float scale = Mathf.Lerp(0.35f, 1f, EaseOutCubic(ratio));
            ApplyVisualScale(scale);

            UpdateProgressBar(ratio);
            UpdateScaffold(ratio);
        }

        public void OnComplete()
        {
            if (isComplete) return;
            isComplete = true;
            bounceTimer = 0.6f;
            SpawnCompletionBurst();
            if (scaffoldRoot != null)
            {
                Destroy(scaffoldRoot);
                scaffoldRoot = null;
            }
            if (progressBar != null)
            {
                Destroy(progressBar.gameObject);
                progressBar = null;
            }
            if (visualHolder != null)
                ApplyVisualScale(1f);
        }

        private void ApplyVisualScale(float scale)
        {
            if (visualHolder == null) return;

            // Mesh kok objede kaldiysa VisualModel bos kalir — kok olceklendir
            if (visualHolder.childCount == 0)
                transform.localScale = Vector3.one * scale;
            else
                visualHolder.localScale = Vector3.one * scale;
        }

        private void Update()
        {
            if (isComplete && bounceTimer > 0f)
            {
                bounceTimer -= Time.deltaTime;
                float t = 1f - bounceTimer / 0.6f;
                float bounce = 1f + Mathf.Sin(t * Mathf.PI) * 0.08f;
                if (visualHolder != null)
                    ApplyVisualScale(bounce);
                return;
            }

            if (isComplete || scaffoldRoot == null) return;

            pulseTime += Time.deltaTime * 3f;
            float pulse = 1f + Mathf.Sin(pulseTime) * 0.03f;
            scaffoldRoot.transform.localScale = Vector3.one * pulse;
        }

        private void EnsureVisualHolder()
        {
            if (visualHolder != null) return;

            visualHolder = transform.Find("VisualModel");
            if (visualHolder == null)
            {
                var holder = new GameObject("VisualModel");
                holder.transform.SetParent(transform, false);
                visualHolder = holder.transform;

                var toMove = new System.Collections.Generic.List<Transform>();
                foreach (Transform child in transform)
                {
                    if (child == visualHolder) continue;
                    if (child.name.StartsWith("Construction")) continue;
                    if (child.name == "SpawnPoint") continue;
                    toMove.Add(child);
                }
                foreach (var child in toMove)
                    child.SetParent(visualHolder, true);
            }
        }

        private void CreateScaffold()
        {
            if (scaffoldRoot != null) Destroy(scaffoldRoot);

            scaffoldRoot = new GameObject("ConstructionScaffold");
            scaffoldRoot.transform.SetParent(transform, false);
            scaffoldRoot.transform.localPosition = Vector3.zero;

            var wood = new Color(0.52f, 0.36f, 0.18f);
            float w = 2.5f;
            float h = 3.5f;

            CreateBeam(scaffoldRoot.transform, new Vector3(-w, h * 0.5f, -w), new Vector3(0.12f, h, 0.12f), wood);
            CreateBeam(scaffoldRoot.transform, new Vector3(w, h * 0.5f, -w), new Vector3(0.12f, h, 0.12f), wood);
            CreateBeam(scaffoldRoot.transform, new Vector3(-w, h * 0.5f, w), new Vector3(0.12f, h, 0.12f), wood);
            CreateBeam(scaffoldRoot.transform, new Vector3(w, h * 0.5f, w), new Vector3(0.12f, h, 0.12f), wood);

            for (int i = 0; i < 3; i++)
            {
                float y = 0.6f + i * 1.1f;
                CreateBeam(scaffoldRoot.transform, new Vector3(0, y, -w), new Vector3(w * 2f, 0.1f, 0.1f), wood);
                CreateBeam(scaffoldRoot.transform, new Vector3(-w, y, 0), new Vector3(0.1f, 0.1f, w * 2f), wood);
            }

            var platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
            platform.transform.SetParent(scaffoldRoot.transform);
            platform.transform.localPosition = new Vector3(0, 0.15f, 0);
            platform.transform.localScale = new Vector3(w * 2.2f, 0.12f, w * 2.2f);
            MaterialHelper.ApplyTexture(platform, new Color(0.48f, 0.32f, 0.16f), MaterialHelper.TextureKind.Wood);
            MapVisualGenerator.RemoveCollider(platform);
        }

        private static void CreateBeam(Transform parent, Vector3 pos, Vector3 scale, Color color)
        {
            var beam = GameObject.CreatePrimitive(PrimitiveType.Cube);
            beam.transform.SetParent(parent);
            beam.transform.localPosition = pos;
            beam.transform.localScale = scale;
            MaterialHelper.ApplyTexture(beam, color, MaterialHelper.TextureKind.Wood);
            MapVisualGenerator.RemoveCollider(beam);
        }

        private void CreateProgressBar()
        {
            if (progressBar != null) Destroy(progressBar.gameObject);

            var root = new GameObject("ConstructionProgress");
            root.transform.SetParent(transform, false);
            root.transform.localPosition = new Vector3(0, 4.5f, 0);
            progressBar = root.transform;

            var bg = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bg.transform.SetParent(progressBar);
            bg.transform.localPosition = Vector3.zero;
            bg.transform.localScale = new Vector3(2.4f, 0.18f, 0.18f);
            MaterialHelper.ApplyColor(bg, new Color(0.15f, 0.15f, 0.18f, 0.9f));
            MapVisualGenerator.RemoveCollider(bg);

            var fill = GameObject.CreatePrimitive(PrimitiveType.Cube);
            fill.transform.SetParent(progressBar);
            fill.transform.localPosition = new Vector3(-1.2f, 0, 0);
            fill.transform.localScale = new Vector3(0.01f, 0.14f, 0.14f);
            MaterialHelper.ApplyColor(fill, new Color(0.95f, 0.78f, 0.15f));
            MapVisualGenerator.RemoveCollider(fill);
            progressFill = fill.transform;
        }

        private void UpdateProgressBar(float ratio)
        {
            if (progressFill == null) return;
            float width = Mathf.Max(0.05f, 2.3f * ratio);
            progressFill.localScale = new Vector3(width, 0.14f, 0.14f);
            progressFill.localPosition = new Vector3(-1.15f + width * 0.5f, 0, 0);
        }

        private void UpdateScaffold(float ratio)
        {
            if (scaffoldRoot == null) return;
            float alpha = 1f - ratio;
            scaffoldRoot.SetActive(alpha > 0.05f);
        }

        private void SpawnCompletionBurst()
        {
            for (int i = 0; i < 8; i++)
            {
                var dust = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                dust.transform.position = transform.position + Vector3.up * 1.5f;
                dust.transform.localScale = Vector3.one * Random.Range(0.15f, 0.35f);
                MaterialHelper.ApplyColor(dust, new Color(0.85f, 0.75f, 0.4f, 0.8f));
                MapVisualGenerator.RemoveCollider(dust);
                var fx = dust.AddComponent<SimpleParticleFx>();
                fx.Launch(Random.insideUnitSphere * 2f + Vector3.up * 2f);
            }
        }

        private static float EaseOutCubic(float t) => 1f - Mathf.Pow(1f - t, 3f);
    }
}
