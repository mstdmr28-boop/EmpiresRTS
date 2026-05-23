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

            CreateInfiniteTerrain(mapRoot);
            CreatePlayableBorder(mapRoot);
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
            MaterialHelper.ApplyTexture(ground, new Color(0.26f, 0.5f, 0.2f), MaterialHelper.TextureKind.Grass);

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

            int patchCount = Application.isMobilePlatform ? 35 : 70;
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

        private static void CreatePlayableBorder(Transform parent)
        {
            float r = MapSettings.PlayableRadius;
            int segments = 48;
            for (int i = 0; i < segments; i++)
            {
                float a0 = i * Mathf.PI * 2f / segments;
                float a1 = (i + 1) * Mathf.PI * 2f / segments;
                var p0 = new Vector3(Mathf.Cos(a0) * r, 0.05f, Mathf.Sin(a0) * r);
                var p1 = new Vector3(Mathf.Cos(a1) * r, 0.05f, Mathf.Sin(a1) * r);
                var mid = (p0 + p1) * 0.5f;
                var post = GameObject.CreatePrimitive(PrimitiveType.Cube);
                post.name = "BorderPost";
                post.transform.SetParent(parent);
                post.transform.position = mid;
                post.transform.localScale = new Vector3(0.4f, 1.2f, 0.4f);
                post.transform.LookAt(p1);
                MaterialHelper.ApplyTexture(post, new Color(0.55f, 0.48f, 0.35f), MaterialHelper.TextureKind.Wood);
                RemoveCollider(post);
            }

            var sign = GameObject.CreatePrimitive(PrimitiveType.Cube);
            sign.name = "PlayableZoneMarker";
            sign.transform.SetParent(parent);
            sign.transform.position = new Vector3(0, 0.5f, r - 3f);
            sign.transform.localScale = new Vector3(8f, 1f, 0.3f);
            MaterialHelper.ApplyColor(sign, new Color(0.85f, 0.75f, 0.2f, 0.7f));
            RemoveCollider(sign);
        }

        private static void CreateDecorations(Transform parent)
        {
            float vr = MapSettings.VisualRadius;
            int treeCount = Application.isMobilePlatform ? 40 : 80;
            for (int i = 0; i < treeCount; i++)
            {
                Vector3 pos = new Vector3(Random.Range(-vr, vr), 0, Random.Range(-vr, vr));
                if (pos.magnitude < 14f) continue;
                CreateTree(parent, pos);
            }

            for (int i = 0; i < 30; i++)
            {
                Vector3 pos = new Vector3(Random.Range(-vr, vr), 0, Random.Range(-vr, vr));
                if (pos.magnitude < MapSettings.PlayableRadius) continue;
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

        public static GameObject CreateStoneQuarry(Transform parent, Vector3 position)
        {
            var quarry = new GameObject("StoneQuarry");
            quarry.transform.SetParent(parent);
            quarry.transform.position = position;

            var hill = GameObject.CreatePrimitive(PrimitiveType.Cube);
            hill.transform.SetParent(quarry.transform);
            hill.transform.localScale = new Vector3(4f, 2f, 3.5f);
            hill.transform.localPosition = new Vector3(0, 1f, 0);
            hill.transform.rotation = Quaternion.Euler(0, 20f, 0);
            MaterialHelper.ApplyTexture(hill, new Color(0.48f, 0.5f, 0.53f), MaterialHelper.TextureKind.Stone);

            for (int i = 0; i < 5; i++)
            {
                var slab = GameObject.CreatePrimitive(PrimitiveType.Cube);
                slab.transform.SetParent(quarry.transform);
                slab.transform.localScale = new Vector3(0.8f, 0.3f, 0.6f);
                slab.transform.localPosition = new Vector3(-1.2f + i * 0.6f, 2.2f, 0.5f);
                slab.transform.rotation = Quaternion.Euler(Random.Range(-10f, 10f), Random.Range(0, 360f), Random.Range(-8f, 8f));
                MaterialHelper.ApplyTexture(slab, new Color(0.55f, 0.57f, 0.6f), MaterialHelper.TextureKind.Stone);
                RemoveCollider(slab);
            }

            var cart = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cart.transform.SetParent(quarry.transform);
            cart.transform.localScale = new Vector3(1.2f, 0.5f, 0.8f);
            cart.transform.localPosition = new Vector3(2f, 0.25f, 1.5f);
            MaterialHelper.ApplyTexture(cart, new Color(0.45f, 0.28f, 0.12f), MaterialHelper.TextureKind.Wood);
            RemoveCollider(cart);
            RemoveCollider(hill);

            var col = quarry.AddComponent<BoxCollider>();
            col.center = new Vector3(0, 1.2f, 0);
            col.size = new Vector3(4.5f, 2.5f, 4f);
            return quarry;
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
