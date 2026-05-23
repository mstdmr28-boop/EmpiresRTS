using UnityEngine;
using EmpiresRTS.Core;

namespace EmpiresRTS.Units
{
    public enum UnitAnimMode { Idle, Walk, Build, Chop, Mine, Fish }

    /// <summary>
    /// Prosedural birim animasyonlari — yurume, insaat, toplama.
    /// </summary>
    public class UnitWorkAnimator : MonoBehaviour
    {
        private Transform body;
        private Transform head;
        private Transform tool;
        private UnitAnimMode mode = UnitAnimMode.Idle;
        private float animPhase;
        private Vector3 bodyBasePos;
        private Vector3 headBasePos;
        private Vector3 toolBasePos;
        private Vector3 toolBaseRot;

        private void Start()
        {
            CacheParts();
        }

        private void CacheParts()
        {
            if (transform.Find("UnitSprite") != null) return;
            if (transform.childCount == 0) return;

            foreach (Transform child in transform)
            {
                if (child.name.Contains("Capsule") || child.GetComponent<MeshFilter>()?.sharedMesh?.name.Contains("Capsule") == true)
                    body = child;
                else if (child.name.Contains("Sphere"))
                    head = child;
                else if (child.name.Contains("Cube"))
                    tool = child;
            }

            if (body == null && transform.childCount > 0)
                body = transform.GetChild(0);
            if (head == null && transform.childCount > 1)
                head = transform.GetChild(1);
            if (tool == null && transform.childCount > 2)
                tool = transform.GetChild(2);

            if (body != null) bodyBasePos = body.localPosition;
            if (head != null) headBasePos = head.localPosition;
            if (tool != null)
            {
                toolBasePos = tool.localPosition;
                toolBaseRot = tool.localEulerAngles;
            }
        }

        public void SetMode(UnitAnimMode newMode)
        {
            if (mode == newMode) return;
            mode = newMode;
            animPhase = 0f;
        }

        private void LateUpdate()
        {
            if (body == null) CacheParts();
            animPhase += Time.deltaTime;

            switch (mode)
            {
                case UnitAnimMode.Walk:
                    AnimateWalk();
                    break;
                case UnitAnimMode.Build:
                    AnimateBuild();
                    break;
                case UnitAnimMode.Chop:
                case UnitAnimMode.Mine:
                    AnimateChop();
                    break;
                case UnitAnimMode.Fish:
                    AnimateFish();
                    break;
                default:
                    AnimateIdle();
                    break;
            }
        }

        private void AnimateIdle()
        {
            if (body != null)
                body.localPosition = bodyBasePos + Vector3.up * Mathf.Sin(animPhase * 1.5f) * 0.02f;
            ResetTool();
        }

        private void AnimateWalk()
        {
            float bob = Mathf.Abs(Mathf.Sin(animPhase * 8f)) * 0.08f;
            if (body != null)
                body.localPosition = bodyBasePos + Vector3.up * bob;
            if (head != null)
                head.localPosition = headBasePos + Vector3.up * bob * 0.5f;
            ResetTool();
        }

        private void AnimateBuild()
        {
            float swing = Mathf.Sin(animPhase * 6f);
            if (body != null)
                body.localPosition = bodyBasePos + Vector3.up * Mathf.Abs(swing) * 0.04f;
            if (tool != null)
            {
                tool.localPosition = toolBasePos + new Vector3(0.1f * swing, 0.15f + swing * 0.2f, 0);
                tool.localEulerAngles = toolBaseRot + new Vector3(swing * 35f, 0, swing * 15f);
            }
            SpawnWorkSparkIfNeeded();
        }

        private void AnimateChop()
        {
            float swing = Mathf.Sin(animPhase * 5f);
            if (body != null)
                body.localRotation = Quaternion.Euler(0, 0, swing * 6f);
            if (tool != null)
                tool.localEulerAngles = toolBaseRot + new Vector3(swing * 50f, 0, 0);
        }

        private void AnimateFish()
        {
            float pull = Mathf.Sin(animPhase * 3f);
            if (body != null)
                body.localPosition = bodyBasePos + new Vector3(0, 0, pull * 0.06f);
            if (tool != null)
                tool.localEulerAngles = toolBaseRot + new Vector3(pull * 20f, 0, 0);
        }

        private void ResetTool()
        {
            if (tool == null) return;
            tool.localPosition = toolBasePos;
            tool.localEulerAngles = toolBaseRot;
            if (body != null)
                body.localRotation = Quaternion.identity;
        }

        private float lastSpark;
        private void SpawnWorkSparkIfNeeded()
        {
            if (Time.time - lastSpark < 0.35f) return;
            lastSpark = Time.time;

            var spark = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            spark.transform.position = transform.position + Vector3.up * 1.2f + transform.forward * 0.5f;
            spark.transform.localScale = Vector3.one * 0.12f;
            MaterialHelper.ApplyColor(spark, new Color(1f, 0.85f, 0.3f));
            MapVisualGenerator.RemoveCollider(spark);
            var fx = spark.AddComponent<SimpleParticleFx>();
            fx.Launch(Vector3.up * 1.5f + Random.insideUnitSphere * 0.5f);
        }
    }
}
