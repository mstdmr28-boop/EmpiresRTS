using UnityEngine;
using EmpiresRTS.Visuals;
using EmpiresRTS.Buildings;

namespace EmpiresRTS.Core
{
    /// <summary>
    /// AoE tarzi harita — gelistirilmis prosedural gorseller.
    /// </summary>
    public static class MapVisualGenerator
    {
        public static Transform Generate(Transform parent)
        {
            var mapRoot = new GameObject("VisualMap").transform;
            mapRoot.SetParent(parent);

            CreateInfiniteTerrain(mapRoot);
            CreateMountainBorder(mapRoot);
            CreateDecorations(mapRoot);
            CreateWater(mapRoot);
            return mapRoot;
        }

        private static void CreateInfiniteTerrain(Transform parent)
        {
            float r = MapSettings.VisualRadius;
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "InfiniteTerrain";
            ground.transform.SetParent(parent);
            ground.transform.localScale = new Vector3(r / 5f, 1, r / 5f);
            MaterialHelper.ApplyTexture(ground, new Color(0.32f, 0.58f, 0.24f), MaterialHelper.TextureKind.Grass);

            // Uzak alan — daha koyu cimen (sonsuz hissi)
            for (int ring = 0; ring < 3; ring++)
            {
                var outer = GameObject.CreatePrimitive(PrimitiveType.Plane);
                outer.name = "OuterGrass_" + ring;
                outer.transform.SetParent(parent);
                float scale = (r + 40f + ring * 60f) / 5f;
                outer.transform.localScale = new Vector3(scale, 1, scale);
                outer.transform.position = new Vector3(0, -0.01f - ring * 0.005f, 0);
                MaterialHelper.ApplyTexture(outer, new Color(0.18f, 0.42f, 0.15f), MaterialHelper.TextureKind.Grass);
                RemoveCollider(outer);
            }

            int patchCount = Application.isMobilePlatform ? 90 : 160;
            for (int i = 0; i < patchCount; i++)
            {
                Vector3 pos = new Vector3(Random.Range(-r, r), 0.02f, Random.Range(-r, r));
                var patch = GameObject.CreatePrimitive(PrimitiveType.Plane);
                patch.name = "GrassPatch";
                patch.transform.SetParent(parent);
                patch.transform.localScale = new Vector3(Random.Range(0.8f, 3f), 1, Random.Range(0.8f, 3f));
                patch.transform.position = pos;
                patch.transform.rotation = Quaternion.Euler(0, Random.Range(0, 360f), 0);
                MaterialHelper.ApplyTexture(patch, new Color(0.2f, 0.48f, 0.16f), MaterialHelper.TextureKind.Grass);
                RemoveCollider(patch);
            }
        }

        private static void CreateMountainBorder(Transform parent)
        {
            float r = MapSettings.PlayableRadius - 5f;
            int segments = Application.isMobilePlatform ? 56 : 80;

            for (int i = 0; i < segments; i++)
            {
                float a0 = (i / (float)segments) * Mathf.PI * 2f;
                float a1 = ((i + 1) / (float)segments) * Mathf.PI * 2f;
                float midA = (a0 + a1) * 0.5f;
                float chord = 2f * r * Mathf.Sin((a1 - a0) * 0.5f);
                float width = chord * 1.45f;
                float height = 16f + Mathf.PerlinNoise(i * 0.11f, 0.4f) * 8f;

                Vector3 center = new Vector3(Mathf.Cos(midA) * r, 0f, Mathf.Sin(midA) * r);
                CreateMountainRidgeWall(parent, center, midA, width, height);
            }

            for (int i = 0; i < segments; i++)
            {
                float a = (i / (float)segments) * Mathf.PI * 2f;
                float outerR = r + 10f + Mathf.PerlinNoise(i * 0.08f, 1.2f) * 14f;
                Vector3 pos = new Vector3(Mathf.Cos(a) * outerR, 0f, Mathf.Sin(a) * outerR);
                CreateMountainBackdropPeak(parent, pos, a, 20f + Mathf.PerlinNoise(i * 0.2f, 2f) * 10f);
            }

            SpawnMountainForest(parent, r - 8f);
        }

        private static void CreateMountainRidgeWall(Transform parent, Vector3 center, float angle, float width, float height)
        {
            var ridge = new GameObject("Mountain");
            ridge.transform.SetParent(parent);
            ridge.transform.position = center;
            ridge.transform.rotation = Quaternion.Euler(0f, angle * Mathf.Rad2Deg, 0f);

            AddMountainMass(ridge.transform, new Vector3(0f, height * 0.28f, 0f),
                new Vector3(width, height * 0.56f, width * 0.62f), new Color(0.26f, 0.28f, 0.3f));
            AddMountainMass(ridge.transform, new Vector3(0f, height * 0.58f, 0f),
                new Vector3(width * 0.84f, height * 0.34f, width * 0.52f), new Color(0.3f, 0.32f, 0.34f));
            AddMountainMass(ridge.transform, new Vector3(0f, height * 0.8f, 0f),
                new Vector3(width * 0.58f, height * 0.26f, width * 0.42f), new Color(0.35f, 0.37f, 0.39f));
            AddMountainMass(ridge.transform, new Vector3(0f, height * 0.94f, 0f),
                new Vector3(width * 0.38f, height * 0.1f, width * 0.3f), new Color(0.68f, 0.72f, 0.76f));

            var col = ridge.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, height * 0.34f, 0f);
            col.size = new Vector3(width * 1.08f, height * 0.72f, width * 0.72f);
            ridge.AddComponent<MountainBlocker>();
        }

        private static void CreateMountainBackdropPeak(Transform parent, Vector3 position, float angle, float height)
        {
            var peak = new GameObject("MountainBackdrop");
            peak.transform.SetParent(parent);
            peak.transform.position = position;
            peak.transform.rotation = Quaternion.Euler(0f, angle * Mathf.Rad2Deg, 0f);

            float w = height * 0.55f;
            AddMountainMass(peak.transform, new Vector3(0f, height * 0.35f, 0f),
                new Vector3(w, height * 0.65f, w * 0.7f), new Color(0.22f, 0.24f, 0.27f));
            AddMountainMass(peak.transform, new Vector3(0f, height * 0.78f, 0f),
                new Vector3(w * 0.65f, height * 0.32f, w * 0.5f), new Color(0.3f, 0.32f, 0.35f));
            AddMountainMass(peak.transform, new Vector3(0f, height * 0.96f, 0f),
                new Vector3(w * 0.42f, height * 0.12f, w * 0.35f), new Color(0.62f, 0.66f, 0.7f));
        }

        private static void AddMountainMass(Transform parent, Vector3 localPos, Vector3 scale, Color color)
        {
            var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = "MountainRock";
            part.transform.SetParent(parent);
            part.transform.localPosition = localPos;
            part.transform.localScale = scale;
            MaterialHelper.ApplyTexture(part, color, MaterialHelper.TextureKind.Stone);
            RemoveCollider(part);
        }

        public static void SpawnMountainForest(Transform parent, float radius)
        {
            int count = Application.isMobilePlatform ? 130 : 200;
            for (int i = 0; i < count; i++)
            {
                float a = Random.Range(0f, 360f) * Mathf.Deg2Rad;
                float dist = radius - Random.Range(-3f, 10f);
                var pos = new Vector3(Mathf.Cos(a) * dist, 0f, Mathf.Sin(a) * dist);
                if (pos.magnitude > MapSettings.PlayableRadius - MapSettings.MountainSafeMargin - 2f)
                    continue;

                var tree = CreateTree(parent, pos);
                tree.transform.localScale = Vector3.one * Random.Range(0.65f, 1.05f);
            }
        }

        private static void CreatePlayableBorder(Transform parent)
        {
            // Eski kazik sinir kaldirildi — daglar kullaniliyor.
        }

        private static void CreateDecorations(Transform parent)
        {
            float vr = MapSettings.VisualRadius;
            int treeCount = Application.isMobilePlatform ? 180 : 280;
            for (int i = 0; i < treeCount; i++)
            {
                Vector3 pos = new Vector3(Random.Range(-vr, vr), 0, Random.Range(-vr, vr));
                if (pos.magnitude < 50f) continue;
                if (pos.magnitude > MapSettings.PlayableRadius - 14f) continue;
                CreateTree(parent, pos);
            }

            for (int i = 0; i < 60; i++)
            {
                Vector3 pos = new Vector3(Random.Range(-vr, vr), 0, Random.Range(-vr, vr));
                if (pos.magnitude < MapSettings.PlayableRadius) continue;
                CreateRock(parent, pos, new Color(0.52f, 0.54f, 0.56f), Random.Range(0.7f, 1.4f));
            }
        }

        public static GameObject CreateTree(Transform parent, Vector3 position)
        {
            if (VisualSettings.UseKayKit3D)
            {
                var kayKit = KayKitVisualLibrary.TrySpawnTree();
                if (kayKit != null && BuildingVisualFactory.IsRenderable(kayKit))
                {
                    kayKit.transform.SetParent(parent);
                    kayKit.transform.position = new Vector3(position.x, kayKit.transform.position.y, position.z);
                    GroundShadow.Attach(kayKit.transform, 1.6f);
                    return kayKit;
                }

                if (kayKit != null)
                    Object.Destroy(kayKit);
            }

            return CreateProceduralTree(parent, position);
        }

        private static GameObject CreateProceduralTree(Transform parent, Vector3 position)
        {
            var tree = new GameObject("Tree");
            tree.transform.SetParent(parent);
            tree.transform.position = position;
            tree.transform.rotation = Quaternion.Euler(0, Random.Range(0, 360f), 0);

            float scale = Random.Range(0.85f, 1.2f);
            tree.transform.localScale = Vector3.one * scale;

            if (Random.value < 0.35f)
                BuildPineTree(tree.transform);
            else
                BuildOakTree(tree.transform);

            var col = tree.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0, 2.4f, 0);
            col.radius = 1.2f;
            col.height = 5f;

            GroundShadow.Attach(tree.transform, 1.4f);
            return tree;
        }

        private static void BuildOakTree(Transform root)
        {
            float trunkH = 1.5f + Random.Range(0f, 0.5f);
            var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.transform.SetParent(root);
            trunk.transform.localScale = new Vector3(0.42f, trunkH, 0.42f);
            trunk.transform.localPosition = new Vector3(0, trunkH, 0);
            MaterialHelper.ApplyTexture(trunk, new Color(0.42f, 0.26f, 0.13f), MaterialHelper.TextureKind.Bark);
            RemoveCollider(trunk);

            Color leafA = new Color(0.14f, 0.55f, 0.16f);
            Color leafB = new Color(0.22f, 0.62f, 0.18f);
            float baseY = trunkH * 2f + 0.5f;

            AddLeafCluster(root, new Vector3(0, baseY, 0), new Vector3(3.2f, 2.6f, 3.2f), leafA);
            AddLeafCluster(root, new Vector3(0.5f, baseY + 1.2f, 0.3f), new Vector3(2.4f, 2f, 2.4f), leafB);
            AddLeafCluster(root, new Vector3(-0.4f, baseY + 0.8f, -0.5f), new Vector3(2f, 1.6f, 2f), leafA);
            AddLeafCluster(root, new Vector3(0.2f, baseY + 2f, -0.2f), new Vector3(1.6f, 1.3f, 1.6f), leafB);
        }

        private static void BuildPineTree(Transform root)
        {
            var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.transform.SetParent(root);
            trunk.transform.localScale = new Vector3(0.32f, 2.2f, 0.32f);
            trunk.transform.localPosition = new Vector3(0, 2.2f, 0);
            MaterialHelper.ApplyTexture(trunk, new Color(0.38f, 0.24f, 0.12f), MaterialHelper.TextureKind.Bark);
            RemoveCollider(trunk);

            Color pine = new Color(0.1f, 0.48f, 0.14f);
            Color pineLight = new Color(0.16f, 0.54f, 0.17f);
            for (int i = 0; i < 4; i++)
            {
                var layer = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                layer.transform.SetParent(root);
                float y = 3.5f + i * 1.3f;
                float w = 2.8f - i * 0.55f;
                layer.transform.localScale = new Vector3(w, 1.1f, w);
                layer.transform.localPosition = new Vector3(0, y, 0);
                MaterialHelper.ApplyTexture(layer, i % 2 == 0 ? pine : pineLight, MaterialHelper.TextureKind.Leaf);
                RemoveCollider(layer);
            }

            var tip = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            tip.transform.SetParent(root);
            tip.transform.localScale = Vector3.one * 0.9f;
            tip.transform.localPosition = new Vector3(0, 8.2f, 0);
            MaterialHelper.ApplyTexture(tip, pineLight, MaterialHelper.TextureKind.Leaf);
            RemoveCollider(tip);
        }

        private static void AddLeafCluster(Transform root, Vector3 pos, Vector3 scale, Color color)
        {
            var leaves = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            leaves.transform.SetParent(root);
            leaves.transform.localPosition = pos;
            leaves.transform.localScale = scale;
            MaterialHelper.ApplyTexture(leaves, color, MaterialHelper.TextureKind.Leaf);
            RemoveCollider(leaves);
        }

        public static GameObject CreateRock(Transform parent, Vector3 position, Color color, float scale)
        {
            var rock = new GameObject("Rock");
            rock.transform.SetParent(parent);
            rock.transform.position = position;

            int chunks = Random.Range(2, 4);
            for (int i = 0; i < chunks; i++)
            {
                var part = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                part.transform.SetParent(rock.transform);
                float s = scale * Random.Range(0.5f, 1f);
                part.transform.localScale = new Vector3(s * 1.2f, s * 0.8f, s);
                part.transform.localPosition = new Vector3(Random.Range(-0.3f, 0.3f), s * 0.35f, Random.Range(-0.3f, 0.3f));
                part.transform.rotation = Quaternion.Euler(Random.Range(0, 25f), Random.Range(0, 360f), Random.Range(0, 25f));
                MaterialHelper.ApplyTexture(part, color, MaterialHelper.TextureKind.Stone);
                RemoveCollider(part);
            }

            var col = rock.AddComponent<SphereCollider>();
            col.center = new Vector3(0, scale * 0.35f, 0);
            col.radius = scale * 0.6f;
            return rock;
        }

        public static GameObject CreateStoneQuarry(Transform parent, Vector3 position)
        {
            return CreateLayeredMine(parent, position, "StoneQuarry",
                new Color(0.5f, 0.52f, 0.56f), MaterialHelper.TextureKind.StoneMine, 4.8f);
        }

        public static GameObject CreateGoldMine(Transform parent, Vector3 position)
        {
            return CreateLayeredMine(parent, position, "GoldMine",
                new Color(0.44f, 0.38f, 0.3f), MaterialHelper.TextureKind.GoldMine, 4.5f);
        }

        private static GameObject CreateLayeredMine(Transform parent, Vector3 position, string name,
            Color baseColor, MaterialHelper.TextureKind textureKind, float height)
        {
            var mine = new GameObject(name);
            mine.transform.SetParent(parent);
            mine.transform.position = position;
            mine.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

            int layers = Random.Range(4, 6);
            for (int l = 0; l < layers; l++)
            {
                var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
                part.name = "MineRock";
                part.transform.SetParent(mine.transform);
                float layerScale = height * (1f - l * 0.13f) * Random.Range(0.8f, 1.05f);
                part.transform.localScale = new Vector3(layerScale * 1.25f, layerScale * 0.72f, layerScale);
                part.transform.localPosition = new Vector3(
                    Random.Range(-0.5f, 0.5f),
                    l * layerScale * 0.4f + layerScale * 0.32f,
                    Random.Range(-0.5f, 0.5f));
                part.transform.rotation = Quaternion.Euler(
                    Random.Range(-10f, 10f), Random.Range(0f, 360f), Random.Range(-10f, 10f));
                MaterialHelper.ApplyTexture(part, baseColor, textureKind);
                RemoveCollider(part);
            }

            var cave = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            cave.transform.SetParent(mine.transform);
            cave.transform.localScale = new Vector3(1.5f, 1.1f, 0.9f);
            cave.transform.localPosition = new Vector3(0f, height * 0.28f, height * 0.38f);
            MaterialHelper.ApplyColor(cave, new Color(0.1f, 0.08f, 0.07f));
            RemoveCollider(cave);

            var col = mine.AddComponent<SphereCollider>();
            col.center = new Vector3(0f, height * 0.35f, 0f);
            col.radius = height * 0.45f;
            return mine;
        }

        public static GameObject CreateBerryBush(Transform parent, Vector3 position)
        {
            var bush = new GameObject("BerryBush");
            bush.transform.SetParent(parent);
            bush.transform.position = position + Vector3.up * 0.5f;

            var body = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            body.name = "BushBody";
            body.transform.SetParent(bush.transform);
            body.transform.localScale = new Vector3(1.6f, 1.1f, 1.6f);
            body.transform.localPosition = Vector3.up * 0.4f;
            MaterialHelper.ApplyTexture(body, new Color(0.18f, 0.62f, 0.14f), MaterialHelper.TextureKind.Leaf);

            for (int i = 0; i < 6; i++)
            {
                var berry = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                berry.transform.SetParent(bush.transform);
                berry.transform.localScale = Vector3.one * 0.18f;
                float a = i * 60f * Mathf.Deg2Rad;
                berry.transform.localPosition = new Vector3(Mathf.Cos(a) * 0.5f, 0.55f + Random.Range(0f, 0.3f), Mathf.Sin(a) * 0.5f);
                MaterialHelper.ApplyColor(berry, new Color(0.85f, 0.12f, 0.18f));
                RemoveCollider(berry);
            }

            RemoveCollider(body);
            var col = bush.AddComponent<SphereCollider>();
            col.center = new Vector3(0, 0.6f, 0);
            col.radius = 0.9f;
            return bush;
        }

        private static void CreateWater(Transform parent)
        {
            var waterRoot = new GameObject("WaterArea");
            waterRoot.transform.SetParent(parent);
            waterRoot.transform.position = WaterZone.Center;

            var deep = GameObject.CreatePrimitive(PrimitiveType.Plane);
            deep.name = "WaterDeep";
            deep.transform.SetParent(waterRoot.transform);
            deep.transform.localPosition = new Vector3(0f, -0.12f, 0f);
            deep.transform.localScale = new Vector3(3.65f, 1f, 9.25f);
            MaterialHelper.ApplyTexture(deep, new Color(0.05f, 0.2f, 0.42f), MaterialHelper.TextureKind.Water);
            RemoveCollider(deep);

            var water = GameObject.CreatePrimitive(PrimitiveType.Plane);
            water.name = "WaterSurface";
            water.transform.SetParent(waterRoot.transform);
            water.transform.localPosition = new Vector3(0f, 0.02f, 0f);
            water.transform.localScale = new Vector3(3.5f, 1f, 9f);
            MaterialHelper.ApplyTexture(water, new Color(0.1f, 0.42f, 0.78f), MaterialHelper.TextureKind.Water);
            water.AddComponent<WaterShimmer>();
            RemoveCollider(water);

            var blocker = new GameObject("WaterBlocker");
            blocker.transform.SetParent(waterRoot.transform);
            blocker.transform.localPosition = Vector3.zero;
            var box = blocker.AddComponent<BoxCollider>();
            box.size = new Vector3(WaterZone.HalfExtents.x * 2f, 0.6f, WaterZone.HalfExtents.y * 2f);
            box.center = new Vector3(0f, 0.3f, 0f);
            blocker.AddComponent<WaterBlocker>();
        }

        public static void CreateBaseMarker(Transform parent, Vector3 position, Color color, string label)
        {
            // Spawn isaretleyicileri kaldirildi.
        }

        public static void SetColor(GameObject obj, Color color)
        {
            MaterialHelper.ApplyColor(obj, color);
        }

        public static void RemoveCollider(GameObject obj)
        {
            var col = obj.GetComponent<Collider>();
            if (col != null) Object.Destroy(col);
        }
    }
}
