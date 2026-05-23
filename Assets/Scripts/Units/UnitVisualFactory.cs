using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Data;

namespace EmpiresRTS.Units
{
    public static class UnitVisualFactory
    {
        public static void ApplyVisual(GameObject unitObj, UnitType type, Player owner)
        {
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

            var body = CreatePart(root, PrimitiveType.Capsule, new Vector3(0, 1f, 0), new Vector3(0.7f, 1f, 0.7f), owner.PlayerColor);
            var head = CreatePart(root, PrimitiveType.Sphere, new Vector3(0, 2f, 0), new Vector3(0.55f, 0.55f, 0.55f), new Color(0.85f, 0.7f, 0.55f));
            var tool = CreatePart(root, PrimitiveType.Cube, new Vector3(0.5f, 1.2f, 0), new Vector3(0.1f, 0.8f, 0.1f), new Color(0.4f, 0.25f, 0.1f));

            var col = root.GetComponent<CapsuleCollider>();
            if (col == null) col = root.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0, 1f, 0);
            col.radius = 0.4f;
            col.height = 2f;
            MapVisualGenerator.RemoveCollider(body);
            MapVisualGenerator.RemoveCollider(head);
            MapVisualGenerator.RemoveCollider(tool);
        }

        private static void BuildSoldier(GameObject root, Player owner, Color armor)
        {
            ClearPrimitives(root);
            CreatePart(root, PrimitiveType.Capsule, new Vector3(0, 1f, 0), new Vector3(0.8f, 1f, 0.8f), armor);
            CreatePart(root, PrimitiveType.Sphere, new Vector3(0, 2.1f, 0), new Vector3(0.5f, 0.5f, 0.5f), new Color(0.8f, 0.65f, 0.5f));
            CreatePart(root, PrimitiveType.Cube, new Vector3(0.6f, 1.5f, 0), new Vector3(0.08f, 1.5f, 0.08f), new Color(0.6f, 0.6f, 0.65f));
            root.AddComponent<CapsuleCollider>();
        }

        private static void BuildKnight(GameObject root, Player owner)
        {
            ClearPrimitives(root);
            CreatePart(root, PrimitiveType.Capsule, new Vector3(0, 1.2f, 0), new Vector3(1.2f, 1.2f, 1.2f), owner.PlayerColor);
            CreatePart(root, PrimitiveType.Sphere, new Vector3(0, 2.5f, 0), new Vector3(0.6f, 0.6f, 0.6f), new Color(0.75f, 0.75f, 0.8f));
            root.AddComponent<CapsuleCollider>();
        }

        private static GameObject CreatePart(GameObject parent, PrimitiveType type, Vector3 pos, Vector3 scale, Color color)
        {
            var part = GameObject.CreatePrimitive(type);
            part.transform.SetParent(parent.transform);
            part.transform.localPosition = pos;
            part.transform.localScale = scale;
            MapVisualGenerator.SetColor(part, color);
            return part;
        }

        private static void ClearPrimitives(GameObject root)
        {
            var existing = root.GetComponent<Collider>();
            if (existing != null) Object.Destroy(existing);
        }
    }
}
