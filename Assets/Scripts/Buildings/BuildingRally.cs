using UnityEngine;
using EmpiresRTS.Core;

namespace EmpiresRTS.Buildings
{
    /// <summary>
    /// Bina toplanma noktasi (flama) — merkez ve askeri binalar icin.
    /// </summary>
    public class BuildingRally : MonoBehaviour
    {
        private Vector3 rallyPoint;
        private bool hasRally;
        private GameObject flagRoot;
        private Building building;

        private void Awake()
        {
            building = GetComponent<Building>();
        }

        private void Start()
        {
            SetRallyPoint(transform.position + new Vector3(5f, 0f, 5f));
        }

        public Vector3 GetRallyPoint()
        {
            if (hasRally) return rallyPoint;
            return transform.position + transform.forward * 4f + transform.right * 2f;
        }

        public void SetRallyPoint(Vector3 worldPos)
        {
            worldPos.y = 0f;
            if (!MapSettings.IsInsidePlayable(worldPos))
                worldPos = MapSettings.ClampToPlayable(worldPos);

            rallyPoint = worldPos;
            hasRally = true;
            RebuildFlagVisual();
        }

        private void RebuildFlagVisual()
        {
            if (flagRoot != null)
                Destroy(flagRoot);

            var owner = building != null ? building.Owner : null;
            Color color = owner != null ? owner.PlayerColor : Color.blue;

            flagRoot = new GameObject("RallyFlag");
            flagRoot.transform.SetParent(transform.root);
            flagRoot.transform.position = rallyPoint;

            var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pole.transform.SetParent(flagRoot.transform);
            pole.transform.localPosition = new Vector3(0, 1.2f, 0);
            pole.transform.localScale = new Vector3(0.1f, 1.2f, 0.1f);
            MaterialHelper.ApplyTexture(pole, new Color(0.45f, 0.3f, 0.15f), MaterialHelper.TextureKind.Wood);
            MapVisualGenerator.RemoveCollider(pole);

            var flag = GameObject.CreatePrimitive(PrimitiveType.Cube);
            flag.transform.SetParent(flagRoot.transform);
            flag.transform.localPosition = new Vector3(0.45f, 2.1f, 0);
            flag.transform.localScale = new Vector3(0.9f, 0.55f, 0.06f);
            MaterialHelper.ApplyTexture(flag, color, MaterialHelper.TextureKind.Grass);
            MapVisualGenerator.RemoveCollider(flag);

            Visuals.GroundShadow.Attach(flagRoot.transform, 0.75f);
        }
    }
}
