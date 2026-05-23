using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Data;
using EmpiresRTS.Visuals;

namespace EmpiresRTS.Buildings
{
    public static class BuildingVisualFactory
    {
        public static GameObject CreateVisual(BuildingType type, Player owner)
        {
            GameObject visual = null;

            if (VisualSettings.UseKayKit3D)
            {
                var kayKit = KayKitVisualLibrary.TrySpawnBuilding(type, owner);
                if (kayKit != null && IsRenderable(kayKit))
                {
                    AddColliderForType(kayKit, type);
                    visual = kayKit;
                }
                else if (kayKit != null)
                {
                    Object.Destroy(kayKit);
                }
            }

            if (visual == null)
            {
                visual = CreateProcedural(type, owner);
            }

            float shadowR = type switch
            {
                BuildingType.TownCenter => 3.2f,
                BuildingType.Castle => 3.2f,
                BuildingType.House => 1.6f,
                BuildingType.Wall => 1.0f,
                _ => 2.2f,
            };
            GroundShadow.Attach(visual.transform, shadowR);

            return visual;
        }

        private static GameObject CreateProcedural(BuildingType type, Player owner)
        {
            switch (type)
            {
                case BuildingType.TownCenter: return CreateTownCenter(owner);
                case BuildingType.House: return CreateHouse(owner);
                case BuildingType.Barracks: return CreateBarracks(owner);
                case BuildingType.LumberCamp: return CreateLumberCamp(owner);
                case BuildingType.MiningCamp: return CreateMiningCamp(owner);
                case BuildingType.Mill: return CreateMill(owner);
                case BuildingType.ArcheryRange: return CreateArcheryRange(owner);
                case BuildingType.Stable: return CreateStable(owner);
                case BuildingType.Wall: return CreateWall(owner);
                case BuildingType.WatchTower: return CreateWatchTower(owner);
                case BuildingType.Castle: return CreateCastle(owner);
                default: return CreateGeneric(owner, type.ToString());
            }
        }

        private static void AddColliderForType(GameObject root, BuildingType type)
        {
            if (root.GetComponent<Collider>() != null) return;

            Vector3 size = type switch
            {
                BuildingType.TownCenter => new Vector3(7, 5, 7),
                BuildingType.Castle => new Vector3(7, 6, 7),
                BuildingType.House => new Vector3(3.5f, 3, 3.5f),
                BuildingType.Wall => new Vector3(2.2f, 2.4f, 0.8f),
                BuildingType.WatchTower => new Vector3(3, 5, 3),
                _ => new Vector3(5, 4, 5),
            };

            var col = root.AddComponent<BoxCollider>();
            col.center = new Vector3(0, size.y * 0.5f, 0);
            col.size = size;
        }

        private static GameObject CreateTownCenter(Player owner)
        {
            var root = new GameObject("TownCenter");
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 0.4f, 0), new Vector3(7, 0.8f, 7), new Color(0.58f, 0.52f, 0.42f), MaterialHelper.TextureKind.Stone);
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 2.2f, 0), new Vector3(5.5f, 3.2f, 5.5f), Tint(owner.PlayerColor, 0.65f), MaterialHelper.TextureKind.Stone);
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 4.5f, 0), new Vector3(6.5f, 1.2f, 6.5f), new Color(0.52f, 0.22f, 0.12f), MaterialHelper.TextureKind.Wood);
            CreatePart(root, PrimitiveType.Cylinder, new Vector3(0, 5.8f, 0), new Vector3(0.12f, 2.5f, 0.12f), new Color(0.4f, 0.28f, 0.15f), MaterialHelper.TextureKind.Wood);
            CreatePart(root, PrimitiveType.Cube, new Vector3(0.9f, 6.5f, 0), new Vector3(1.4f, 0.9f, 0.06f), owner.PlayerColor, MaterialHelper.TextureKind.Grass);
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 1.2f, 2.6f), new Vector3(1.4f, 2.2f, 0.2f), new Color(0.15f, 0.1f, 0.08f), MaterialHelper.TextureKind.Wood);
            AddCollider(root, new Vector3(7, 6, 7));
            return root;
        }

        private static GameObject CreateHouse(Player owner)
        {
            var root = new GameObject("House");
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 1.1f, 0), new Vector3(3.2f, 2.2f, 3.2f), Tint(owner.PlayerColor, 0.75f), MaterialHelper.TextureKind.Wood);
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 2.8f, 0), new Vector3(3.8f, 0.8f, 3.8f), new Color(0.48f, 0.18f, 0.1f), MaterialHelper.TextureKind.Wood);
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 0.9f, 1.55f), new Vector3(0.8f, 1.4f, 0.15f), new Color(0.12f, 0.08f, 0.06f), MaterialHelper.TextureKind.Wood);
            AddCollider(root, new Vector3(3.5f, 3.2f, 3.5f));
            return root;
        }

        private static GameObject CreateBarracks(Player owner)
        {
            var root = new GameObject("Barracks");
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 1.6f, 0), new Vector3(5.2f, 3.2f, 4.2f), new Color(0.42f, 0.38f, 0.36f), MaterialHelper.TextureKind.Stone);
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 3.5f, 0), new Vector3(5.8f, 0.8f, 4.8f), new Color(0.35f, 0.12f, 0.08f), MaterialHelper.TextureKind.Wood);
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 1.2f, 2.05f), new Vector3(1.6f, 2.4f, 0.2f), new Color(0.1f, 0.08f, 0.06f), MaterialHelper.TextureKind.Wood);
            CreatePart(root, PrimitiveType.Cube, new Vector3(2.6f, 2.2f, 0), new Vector3(0.25f, 3f, 0.25f), owner.PlayerColor, MaterialHelper.TextureKind.Wood);
            AddCollider(root, new Vector3(5.5f, 4.2f, 4.5f));
            return root;
        }

        private static GameObject CreateLumberCamp(Player owner)
        {
            var root = new GameObject("LumberCamp");
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 0.8f, 0), new Vector3(4.5f, 1.6f, 3.5f), new Color(0.48f, 0.32f, 0.18f), MaterialHelper.TextureKind.Wood);
            for (int i = 0; i < 3; i++)
            {
                CreatePart(root, PrimitiveType.Cylinder, new Vector3(-1.5f + i * 1.5f, 0.6f, 1.8f),
                    new Vector3(0.25f, 0.5f, 0.25f), new Color(0.4f, 0.25f, 0.12f), MaterialHelper.TextureKind.Bark);
            }
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 2.2f, 0), new Vector3(3f, 0.15f, 2.5f), new Color(0.55f, 0.42f, 0.25f), MaterialHelper.TextureKind.Wood);
            CreatePart(root, PrimitiveType.Cube, new Vector3(1.8f, 1.5f, 0), new Vector3(0.15f, 2f, 0.15f), new Color(0.5f, 0.35f, 0.15f), MaterialHelper.TextureKind.Wood);
            AddCollider(root, new Vector3(5f, 3f, 4f));
            return root;
        }

        private static GameObject CreateMiningCamp(Player owner)
        {
            var root = new GameObject("MiningCamp");
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 1f, 0), new Vector3(4.2f, 2f, 3.5f), new Color(0.5f, 0.52f, 0.55f), MaterialHelper.TextureKind.Stone);
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 2.4f, 0), new Vector3(4.8f, 0.5f, 4f), new Color(0.38f, 0.14f, 0.1f), MaterialHelper.TextureKind.Wood);
            CreatePart(root, PrimitiveType.Cube, new Vector3(-1.5f, 1.2f, 1.6f), new Vector3(1f, 0.8f, 0.6f), new Color(0.92f, 0.78f, 0.15f), MaterialHelper.TextureKind.Gold);
            CreatePart(root, PrimitiveType.Cylinder, new Vector3(1.5f, 0.5f, -1f), new Vector3(0.6f, 0.4f, 0.6f), new Color(0.45f, 0.28f, 0.12f), MaterialHelper.TextureKind.Wood);
            AddCollider(root, new Vector3(5f, 3.2f, 4.2f));
            return root;
        }

        private static GameObject CreateCamp(Player owner, Color color, string name, MaterialHelper.TextureKind tex)
        {
            var root = new GameObject(name);
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 1.1f, 0), new Vector3(4.2f, 2.2f, 3.2f), color, tex);
            CreatePart(root, PrimitiveType.Cylinder, new Vector3(-1.6f, 2.8f, 0), new Vector3(0.18f, 2.4f, 0.18f), new Color(0.35f, 0.22f, 0.12f), MaterialHelper.TextureKind.Bark);
            CreatePart(root, PrimitiveType.Cube, new Vector3(-1.6f, 4f, 0), new Vector3(2.2f, 0.12f, 1.6f), new Color(0.58f, 0.48f, 0.28f), MaterialHelper.TextureKind.Wood);
            AddCollider(root, new Vector3(4.5f, 3.2f, 3.5f));
            return root;
        }

        private static GameObject CreateMill(Player owner)
        {
            var root = new GameObject("Mill");
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 1.6f, 0), new Vector3(4.5f, 3.2f, 4.5f), new Color(0.68f, 0.62f, 0.52f), MaterialHelper.TextureKind.Stone);
            CreatePart(root, PrimitiveType.Cylinder, new Vector3(0, 3.8f, 0), new Vector3(3.2f, 0.5f, 3.2f), new Color(0.82f, 0.78f, 0.68f), MaterialHelper.TextureKind.Wood);
            for (int i = 0; i < 4; i++)
            {
                float ang = i * 90f * Mathf.Deg2Rad;
                CreatePart(root, PrimitiveType.Cube, new Vector3(Mathf.Cos(ang) * 2.2f, 4.5f, Mathf.Sin(ang) * 2.2f),
                    new Vector3(0.15f, 1.8f, 0.4f), new Color(0.55f, 0.48f, 0.4f), MaterialHelper.TextureKind.Wood);
            }
            AddCollider(root, new Vector3(4.8f, 4.5f, 4.8f));
            return root;
        }

        private static GameObject CreateArcheryRange(Player owner)
        {
            var root = new GameObject("ArcheryRange");
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 1.2f, 0), new Vector3(5f, 2.4f, 4f), new Color(0.32f, 0.48f, 0.32f), MaterialHelper.TextureKind.Wood);
            CreatePart(root, PrimitiveType.Cylinder, new Vector3(2f, 1.5f, 0), new Vector3(0.08f, 2.5f, 0.08f), new Color(0.55f, 0.35f, 0.15f), MaterialHelper.TextureKind.Wood);
            AddCollider(root, new Vector3(5.2f, 3f, 4.2f));
            return root;
        }

        private static GameObject CreateStable(Player owner)
        {
            var root = new GameObject("Stable");
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 1.4f, 0), new Vector3(5.5f, 2.8f, 4.5f), new Color(0.52f, 0.38f, 0.22f), MaterialHelper.TextureKind.Wood);
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 3.2f, 0), new Vector3(6f, 0.6f, 5f), new Color(0.4f, 0.15f, 0.1f), MaterialHelper.TextureKind.Wood);
            AddCollider(root, new Vector3(6f, 3.5f, 5f));
            return root;
        }

        private static GameObject CreateWall(Player owner)
        {
            var root = new GameObject("Wall");
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 0.9f, 0), new Vector3(2f, 1.8f, 0.6f), new Color(0.52f, 0.5f, 0.48f), MaterialHelper.TextureKind.Stone);
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 2.1f, 0), new Vector3(2.2f, 0.35f, 0.7f), Tint(owner.PlayerColor, 0.5f), MaterialHelper.TextureKind.Stone);
            AddCollider(root, new Vector3(2.2f, 2.4f, 0.8f));
            return root;
        }

        private static GameObject CreateWatchTower(Player owner)
        {
            var root = new GameObject("WatchTower");
            CreatePart(root, PrimitiveType.Cylinder, new Vector3(0, 1.8f, 0), new Vector3(2.2f, 3.6f, 2.2f), new Color(0.48f, 0.46f, 0.44f), MaterialHelper.TextureKind.Stone);
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 3.8f, 0), new Vector3(2.8f, 0.5f, 2.8f), new Color(0.38f, 0.14f, 0.1f), MaterialHelper.TextureKind.Wood);
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 4.5f, 0.9f), new Vector3(0.5f, 0.8f, 0.15f), new Color(0.12f, 0.08f, 0.06f), MaterialHelper.TextureKind.Wood);
            AddCollider(root, new Vector3(3f, 5f, 3f));
            return root;
        }

        private static GameObject CreateCastle(Player owner)
        {
            var root = new GameObject("Castle");
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 1.2f, 0), new Vector3(6.5f, 2.4f, 6.5f), new Color(0.5f, 0.48f, 0.46f), MaterialHelper.TextureKind.Stone);
            CreatePart(root, PrimitiveType.Cube, new Vector3(-2.8f, 3.2f, -2.8f), new Vector3(1.8f, 4f, 1.8f), Tint(owner.PlayerColor, 0.55f), MaterialHelper.TextureKind.Stone);
            CreatePart(root, PrimitiveType.Cube, new Vector3(2.8f, 3.2f, -2.8f), new Vector3(1.8f, 4f, 1.8f), Tint(owner.PlayerColor, 0.55f), MaterialHelper.TextureKind.Stone);
            CreatePart(root, PrimitiveType.Cube, new Vector3(-2.8f, 3.2f, 2.8f), new Vector3(1.8f, 4f, 1.8f), Tint(owner.PlayerColor, 0.55f), MaterialHelper.TextureKind.Stone);
            CreatePart(root, PrimitiveType.Cube, new Vector3(2.8f, 3.2f, 2.8f), new Vector3(1.8f, 4f, 1.8f), Tint(owner.PlayerColor, 0.55f), MaterialHelper.TextureKind.Stone);
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 4.5f, 0), new Vector3(4f, 1.2f, 4f), new Color(0.35f, 0.12f, 0.08f), MaterialHelper.TextureKind.Wood);
            AddCollider(root, new Vector3(7f, 6f, 7f));
            return root;
        }

        private static GameObject CreateGeneric(Player owner, string name)
        {
            var root = new GameObject(name);
            CreatePart(root, PrimitiveType.Cube, new Vector3(0, 1f, 0), new Vector3(3, 2, 3), Tint(owner.PlayerColor, 0.6f), MaterialHelper.TextureKind.Stone);
            AddCollider(root, new Vector3(3, 2, 3));
            return root;
        }

        private static GameObject CreatePart(GameObject parent, PrimitiveType type, Vector3 localPos, Vector3 scale, Color color, MaterialHelper.TextureKind tex)
        {
            var part = GameObject.CreatePrimitive(type);
            part.transform.SetParent(parent.transform);
            part.transform.localPosition = localPos;
            part.transform.localScale = scale;
            MaterialHelper.ApplyTexture(part, color, tex);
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

        /// <summary>KayKit mesh var ama materyal/bounds yoksa prosedurala dus.</summary>
        internal static bool IsRenderable(GameObject root)
        {
            if (root == null) return false;

            bool hasRenderer = false;
            foreach (var rend in root.GetComponentsInChildren<Renderer>(true))
            {
                if (rend == null || !rend.enabled) continue;
                hasRenderer = true;
                if (rend.sharedMaterial == null) return false;
                if (rend.bounds.size.sqrMagnitude < 0.01f) return false;
            }

            return hasRenderer;
        }
    }
}
