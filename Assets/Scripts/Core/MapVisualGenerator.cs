using UnityEngine;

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

            CreateTerrain(mapRoot);
            CreateDecorations(mapRoot);
            CreateWater(mapRoot);
            return mapRoot;
        }

        private static void CreateTerrain(Transform parent)
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Terrain";
            ground.transform.SetParent(parent);
            ground.transform.localScale = new Vector3(15, 1, 15);
            MaterialHelper.ApplyTexture(ground, new Color(0.28f, 0.52f, 0.22f), MaterialHelper.TextureKind.Grass);

            int patchCount = Application.isMobilePlatform ? 18 : 45;
            for (int i = 0; i < patchCount; i++)
            {
                var patch = GameObject.CreatePrimitive(PrimitiveType.Plane);
                patch.name = "GrassPatch";
                patch.transform.SetParent(parent);
                patch.transform.localScale = new Vector3(Random.Range(0.6f, 2.2f), 1, Random.Range(0.6f, 2.2f));
                patch.transform.position = new Vector3(
                    Random.Range(-60f, 60f), 0.02f, Random.Range(-60f, 60f));
                patch.transform.rotation = Quaternion.Euler(0, Random.Range(0, 360f), 0);
                MaterialHelper.ApplyTexture(patch, new Color(0.2f + Random.Range(0f, 0.08f), 0.48f, 0.16f),
                    MaterialHelper.TextureKind.Grass);
                RemoveCollider(patch);
            }

            for (int i = 0; i < 10; i++)
            {
                var path = GameObject.CreatePrimitive(PrimitiveType.Plane);
                path.name = "Path";
                path.transform.SetParent(parent);
                path.transform.localScale = new Vector3(Random.Range(1.2f, 3.5f), 1, Random.Range(5f, 10f));
                path.transform.position = new Vector3(Random.Range(-45f, 45f), 0.03f, Random.Range(-45f, 45f));
                path.transform.rotation = Quaternion.Euler(0, Random.Range(0, 360f), 0);
                MaterialHelper.ApplyTexture(path, new Color(0.55f, 0.42f, 0.28f), MaterialHelper.TextureKind.Dirt);
                RemoveCollider(path);
            }
        }

        private static void CreateDecorations(Transform parent)
        {
            int treeCount = Application.isMobilePlatform ? 28 : 55;
            for (int i = 0; i < treeCount; i++)
            {
                Vector3 pos = new Vector3(Random.Range(-65f, 65f), 0, Random.Range(-65f, 65f));
                if (pos.magnitude < 14f) continue;
                CreateTree(parent, pos);
            }

            for (int i = 0; i < 24; i++)
            {
                Vector3 pos = new Vector3(Random.Range(-65f, 65f), 0, Random.Range(-65f, 65f));
                CreateRock(parent, pos, new Color(0.52f, 0.54f, 0.56f), Random.Range(0.7f, 1.4f));
            }
        }

        public static GameObject CreateTree(Transform parent, Vector3 position)
        {
            var tree = new GameObject("Tree");
            tree.transform.SetParent(parent);
            tree.transform.position = position;
            tree.transform.rotation = Quaternion.Euler(0, Random.Range(0, 360f), 0);

            var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.transform.SetParent(tree.transform);
            trunk.transform.localScale = new Vector3(0.35f + Random.Range(0f, 0.15f), 1.4f + Random.Range(0f, 0.4f), 0.35f);
            trunk.transform.localPosition = new Vector3(0, 1.3f, 0);
            MaterialHelper.ApplyTexture(trunk, new Color(0.38f, 0.24f, 0.12f), MaterialHelper.TextureKind.Bark);

            var leaves1 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            leaves1.transform.SetParent(tree.transform);
            leaves1.transform.localScale = new Vector3(2.8f, 2.2f, 2.8f);
            leaves1.transform.localPosition = new Vector3(0, 3f, 0);
            MaterialHelper.ApplyTexture(leaves1, new Color(0.12f, 0.52f, 0.14f), MaterialHelper.TextureKind.Leaf);

            var leaves2 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            leaves2.transform.SetParent(tree.transform);
            leaves2.transform.localScale = new Vector3(2f, 1.6f, 2f);
            leaves2.transform.localPosition = new Vector3(Random.Range(-0.3f, 0.3f), 3.8f, Random.Range(-0.3f, 0.3f));
            MaterialHelper.ApplyTexture(leaves2, new Color(0.18f, 0.58f, 0.16f), MaterialHelper.TextureKind.Leaf);

            RemoveCollider(trunk);
            RemoveCollider(leaves1);
            RemoveCollider(leaves2);
            var col = tree.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0, 2.2f, 0);
            col.radius = 1.1f;
            col.height = 4.5f;

            return tree;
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

        public static GameObject CreateGoldMine(Transform parent, Vector3 position)
        {
            var mine = new GameObject("GoldMine");
            mine.transform.SetParent(parent);
            mine.transform.position = position;

            var baseRock = GameObject.CreatePrimitive(PrimitiveType.Cube);
            baseRock.transform.SetParent(mine.transform);
            baseRock.transform.localScale = new Vector3(3.5f, 1.8f, 3.2f);
            baseRock.transform.localPosition = new Vector3(0, 0.9f, 0);
            baseRock.transform.rotation = Quaternion.Euler(0, 12f, 0);
            MaterialHelper.ApplyTexture(baseRock, new Color(0.42f, 0.36f, 0.28f), MaterialHelper.TextureKind.Stone);

            for (int i = 0; i < 4; i++)
            {
                var crystal = GameObject.CreatePrimitive(PrimitiveType.Cube);
                crystal.transform.SetParent(mine.transform);
                crystal.transform.localScale = new Vector3(0.4f, 0.7f + i * 0.1f, 0.25f);
                crystal.transform.localPosition = new Vector3(-0.8f + i * 0.5f, 1.9f + i * 0.08f, 0.2f);
                crystal.transform.rotation = Quaternion.Euler(Random.Range(-15f, 15f), Random.Range(0, 360f), Random.Range(-20f, 20f));
                MaterialHelper.ApplyTexture(crystal, new Color(0.95f, 0.82f, 0.12f), MaterialHelper.TextureKind.Gold);
                RemoveCollider(crystal);
            }

            var entrance = GameObject.CreatePrimitive(PrimitiveType.Cube);
            entrance.transform.SetParent(mine.transform);
            entrance.transform.localScale = new Vector3(1.2f, 1.4f, 0.3f);
            entrance.transform.localPosition = new Vector3(0, 1.1f, 1.55f);
            MaterialHelper.ApplyColor(entrance, new Color(0.08f, 0.06f, 0.05f));

            var col = mine.AddComponent<BoxCollider>();
            col.center = new Vector3(0, 1.2f, 0);
            col.size = new Vector3(3.5f, 2.4f, 3.2f);
            RemoveCollider(baseRock);
            RemoveCollider(entrance);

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
            var water = GameObject.CreatePrimitive(PrimitiveType.Plane);
            water.name = "Water";
            water.transform.SetParent(parent);
            water.transform.position = new Vector3(52, 0.01f, 0);
            water.transform.localScale = new Vector3(3.5f, 1, 9f);
            MaterialHelper.ApplyTexture(water, new Color(0.12f, 0.38f, 0.72f), MaterialHelper.TextureKind.Water);
            RemoveCollider(water);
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
