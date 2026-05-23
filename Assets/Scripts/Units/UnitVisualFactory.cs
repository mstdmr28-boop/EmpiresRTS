using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Data;
using EmpiresRTS.Visuals;

namespace EmpiresRTS.Units
{
    public static class UnitVisualFactory
    {
        public static void ApplyVisual(GameObject unitObj, UnitType type, Player owner)
        {
            // Kenney billboard mobilde yatay beyaz kare olarak gorunuyor — prosedural daha iyi
            if (!Application.isMobilePlatform && KayKitVisualLibrary.TryApplyBillboardUnit(unitObj, type))
                return;

            switch (type)
            {
                case UnitType.Villager:
                    BuildVillager(unitObj, owner);
                    break;
                case UnitType.Militia:
                case UnitType.Spearman:
                    BuildSoldier(unitObj, owner, new Color(0.5f, 0.5f, 0.55f));
                    break;
                case UnitType.Archer:
                    BuildSoldier(unitObj, owner, new Color(0.3f, 0.55f, 0.3f));
                    break;
                case UnitType.Knight:
                    BuildKnight(unitObj, owner);
                    break;
                default:
                    BuildVillager(unitObj, owner);
                    break;
            }
        }

        private static void BuildVillager(GameObject root, Player owner)
        {
            ClearPrimitives(root);

            var body = CreatePart(root, PrimitiveType.Capsule, new Vector3(0, 1f, 0), new Vector3(0.65f, 1f, 0.65f), owner.PlayerColor, MaterialHelper.TextureKind.Grass);
            var head = CreatePart(root, PrimitiveType.Sphere, new Vector3(0, 2.05f, 0), new Vector3(0.5f, 0.5f, 0.5f), new Color(0.88f, 0.72f, 0.55f), MaterialHelper.TextureKind.Grass);
            var tool = CreatePart(root, PrimitiveType.Cube, new Vector3(0.55f, 1.15f, 0), new Vector3(0.08f, 0.9f, 0.08f), new Color(0.42f, 0.26f, 0.1f), MaterialHelper.TextureKind.Wood);
            var hat = CreatePart(root, PrimitiveType.Cylinder, new Vector3(0, 2.35f, 0), new Vector3(0.55f, 0.12f, 0.55f), new Color(0.75f, 0.55f, 0.2f), MaterialHelper.TextureKind.Wood);

            var col = root.GetComponent<CapsuleCollider>();
            if (col == null) col = root.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0, 1f, 0);
            col.radius = 0.42f;
            col.height = 2.1f;
            MapVisualGenerator.RemoveCollider(body);
            MapVisualGenerator.RemoveCollider(head);
            MapVisualGenerator.RemoveCollider(tool);
            MapVisualGenerator.RemoveCollider(hat);
        }

        private static void BuildSoldier(GameObject root, Player owner, Color armor)
        {
            ClearPrimitives(root);
            CreatePart(root, PrimitiveType.Capsule, new Vector3(0, 1f, 0), new Vector3(0.85f, 1f, 0.85f), armor, MaterialHelper.TextureKind.Stone);
            CreatePart(root, PrimitiveType.Sphere, new Vector3(0, 2.15f, 0), new Vector3(0.48f, 0.48f, 0.48f), new Color(0.82f, 0.68f, 0.52f), MaterialHelper.TextureKind.Grass);
            CreatePart(root, PrimitiveType.Cube, new Vector3(0.65f, 1.55f, 0), new Vector3(0.07f, 1.6f, 0.07f), new Color(0.62f, 0.62f, 0.68f), MaterialHelper.TextureKind.Stone);
            root.AddComponent<CapsuleCollider>();
        }

        private static void BuildKnight(GameObject root, Player owner)
        {
            ClearPrimitives(root);
            CreatePart(root, PrimitiveType.Capsule, new Vector3(0, 1.25f, 0), new Vector3(1.25f, 1.25f, 1.25f), owner.PlayerColor, MaterialHelper.TextureKind.Stone);
            CreatePart(root, PrimitiveType.Sphere, new Vector3(0, 2.55f, 0), new Vector3(0.62f, 0.62f, 0.62f), new Color(0.78f, 0.78f, 0.82f), MaterialHelper.TextureKind.Stone);
            root.AddComponent<CapsuleCollider>();
        }

        private static GameObject CreatePart(GameObject parent, PrimitiveType type, Vector3 pos, Vector3 scale, Color color, MaterialHelper.TextureKind tex)
        {
            var part = GameObject.CreatePrimitive(type);
            part.transform.SetParent(parent.transform);
            part.transform.localPosition = pos;
            part.transform.localScale = scale;
            MaterialHelper.ApplyTexture(part, color, tex);
            return part;
        }

        private static void ClearPrimitives(GameObject root)
        {
            var existing = root.GetComponent<Collider>();
            if (existing != null) Object.Destroy(existing);
        }
    }
}
