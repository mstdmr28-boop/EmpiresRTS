using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Data;

namespace EmpiresRTS.Buildings
{
    public static class BuildingVisualFactory
    {
        public static GameObject CreateVisual(BuildingType type, Player owner)
        {
            switch (type)
            {
                case BuildingType.TownCenter: return CreateTownCenter(owner);
                case BuildingType.House: return CreateHouse(owner);
                case BuildingType.Barracks: return CreateBarracks(owner);
                case BuildingType.LumberCamp: return CreateCamp(owner, new Color(0.5f, 0.35f, 0.2f), "LumberCamp");
                case BuildingType.MiningCamp: return CreateCamp(owner, new Color(0.5f, 0.5f, 0.55f), "MiningCamp");
                case BuildingType.Mill: return CreateMill(owner);
                default: return CreateGeneric(owner, type.ToString());
            }
        }

        private static GameObject CreateTownCenter(Player owner)
        {
            var root = new GameObject("TownCenter");
            var baseFloor = CreatePart(root, PrimitiveType.Cube, new Vector3(0, 0.5f, 0), new Vector3(6, 1, 6), new Color(0.6f, 0.55f, 0.45f));
            var walls = CreatePart(root, PrimitiveType.Cube, new Vector3(0, 2f, 0), new Vector3(5, 3, 5), Tint(owner.PlayerColor, 0.7f));
            var roof = CreatePart(root, PrimitiveType.Cube, new Vector3(0, 4f, 0), new Vector3(6.5f, 1.5f, 6.5f), new Color(0.55f, 0.25f, 0.15f));
            var flag = CreatePart(root, PrimitiveType.Cylinder, new Vector3(0, 5.5f, 0), new Vector3(0.15f, 2f, 0.15f), new Color(0.4f, 0.3f, 0.2f));
            var banner = CreatePart(root, PrimitiveType.Cube, new Vector3(0.8f, 6f, 0), new Vector3(1.2f, 0.8f, 0.05f), owner.PlayerColor);
            AddCollider(root, new Vector3(6, 5, 6));
            return root;
        }

        private static GameObject CreateHouse(Player owner)
        {
            var root = new GameObject("House");
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 1f, 0), new Vector3(3, 2, 3), Tint(owner.PlayerColor, 0.8f));
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 2.5f, 0), new Vector3(3.5f, 1, 3.5f), new Color(0.5f, 0.2f, 0.1f));
            AddCollider(root, new Vector3(3, 3, 3));
            return root;
        }

        private static GameObject CreateBarracks(Player owner)
        {
            var root = new GameObject("Barracks");
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 1.5f, 0), new Vector3(5, 3, 4), new Color(0.45f, 0.4f, 0.38f));
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 3.5f, 0), new Vector3(5.5f, 1, 4.5f), new Color(0.4f, 0.15f, 0.1f));
            CreatePart(root, PrimitiveType.Cube, new Vector3(2.8f, 2f, 0), new Vector3(0.3f, 2.5f, 0.3f), owner.PlayerColor);
            AddCollider(root, new Vector3(5, 4, 4));
            return root;
        }

        private static GameObject CreateCamp(Player owner, Color color, string name)
        {
            var root = new GameObject(name);
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 1f, 0), new Vector3(4, 2, 3), color);
            CreatePart(root, PrimitiveType.Cylinder, new Vector3(-1.5f, 2.5f, 0), new Vector3(0.2f, 2f, 0.2f), new Color(0.35f, 0.25f, 0.15f));
            CreatePart(root, PrimitiveType.Cube, new Vector3(-1.5f, 3.5f, 0), new Vector3(2f, 0.1f, 1.5f), new Color(0.6f, 0.5f, 0.3f));
            AddCollider(root, new Vector3(4, 3, 3));
            return root;
        }

        private static GameObject CreateMill(Player owner)
        {
            var root = new GameObject("Mill");
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 1.5f, 0), new Vector3(4, 3, 4), new Color(0.7f, 0.65f, 0.55f));
            CreatePart(root, PrimitiveType.Cylinder, new Vector3(0, 3.5f, 0), new Vector3(3f, 0.5f, 3f), new Color(0.55f, 0.5f, 0.45f));
            AddCollider(root, new Vector3(4, 4, 4));
            return root;
        }

        private static GameObject CreateGeneric(Player owner, string name)
        {
            var root = new GameObject(name);
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 1f, 0), new Vector3(3, 2, 3), Tint(owner.PlayerColor, 0.6f));
            AddCollider(root, new Vector3(3, 2, 3));
            return root;
        }

        private static GameObject CreatePart(GameObject parent, PrimitiveType type, Vector3 localPos, Vector3 scale, Color color)
        {
            var part = GameObject.CreatePrimitive(type);
            part.transform.SetParent(parent.transform);
            part.transform.localPosition = localPos;
            part.transform.localScale = scale;
            MapVisualGenerator.SetColor(part, color);
            MapVisualGenerator.RemoveCollider(part);
            return part;
        }

        private static void AddCollider(GameObject root, Vector3 size)
        {
            var col = root.AddComponent<BoxCollider>();
            col.center = new Vector3(0, size.y * 0.5f, 0);
            col.size = size;
        }

        private static Color Tint(Color c, float factor)
        {
            return new Color(c.r * factor + 0.2f, c.g * factor + 0.2f, c.b * factor + 0.2f);
        }
    }
}
