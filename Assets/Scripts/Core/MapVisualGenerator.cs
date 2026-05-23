using UnityEngine;

namespace EmpiresRTS.Core
{
    /// <summary>
    /// AoE tarzı harita gorunumu: cimen, agac, tas, altin madeni.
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
            // Ana harita - AoE tarzi yesil zemin
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Terrain";
            ground.transform.SetParent(parent);
            ground.transform.localScale = new Vector3(15, 1, 15);
            SetColor(ground, new Color(0.28f, 0.52f, 0.22f));

            // Cimen lekeleri (mobilde daha az)
            int patchCount = Application.isMobilePlatform ? 12 : 40;
            for (int i = 0; i < patchCount; i++)
            {
                var patch = GameObject.CreatePrimitive(PrimitiveType.Plane);
                patch.name = "GrassPatch";
                patch.transform.SetParent(parent);
                patch.transform.localScale = new Vector3(Random.Range(0.5f, 2f), 1, Random.Range(0.5f, 2f));
                patch.transform.position = new Vector3(
                    Random.Range(-60f, 60f), 0.02f, Random.Range(-60f, 60f));
                SetColor(patch, new Color(0.22f, 0.48f, 0.18f));
                RemoveCollider(patch);
            }

            // Kum/dirt yollari
            for (int i = 0; i < 8; i++)
            {
                var path = GameObject.CreatePrimitive(PrimitiveType.Plane);
                path.name = "Path";
                path.transform.SetParent(parent);
                path.transform.localScale = new Vector3(Random.Range(1f, 3f), 1, Random.Range(4f, 8f));
                path.transform.position = new Vector3(Random.Range(-40f, 40f), 0.03f, Random.Range(-40f, 40f));
                path.transform.rotation = Quaternion.Euler(0, Random.Range(0, 360f), 0);
                SetColor(path, new Color(0.55f, 0.42f, 0.28f));
                RemoveCollider(path);
            }
        }

        private static void CreateDecorations(Transform parent)
        {
            int treeCount = Application.isMobilePlatform ? 20 : 50;
            for (int i = 0; i < treeCount; i++)
            {
                Vector3 pos = new Vector3(Random.Range(-65f, 65f), 0, Random.Range(-65f, 65f));
                if (pos.magnitude < 12f) continue;
                CreateTree(parent, pos);
            }

            for (int i = 0; i < 20; i++)
            {
                Vector3 pos = new Vector3(Random.Range(-65f, 65f), 0, Random.Range(-65f, 65f));
                CreateRock(parent, pos, new Color(0.55f, 0.55f, 0.58f), 0.8f);
            }
        }

        public static GameObject CreateTree(Transform parent, Vector3 position)
        {
            var tree = new GameObject("Tree");
            tree.transform.SetParent(parent);
            tree.transform.position = position;

            var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.transform.SetParent(tree.transform);
            trunk.transform.localScale = new Vector3(0.4f, 1.2f, 0.4f);
            trunk.transform.localPosition = new Vector3(0, 1.2f, 0);
            SetColor(trunk, new Color(0.35f, 0.22f, 0.1f));

            var leaves = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            leaves.transform.SetParent(tree.transform);
            leaves.transform.localScale = new Vector3(2.5f, 2f, 2.5f);
            leaves.transform.localPosition = new Vector3(0, 2.8f, 0);
            SetColor(leaves, new Color(0.15f, 0.55f, 0.15f));

            RemoveCollider(trunk);
            RemoveCollider(leaves);
            var col = tree.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0, 2f, 0);
            col.radius = 1f;
            col.height = 4f;

            return tree;
        }

        public static GameObject CreateRock(Transform parent, Vector3 position, Color color, float scale)
        {
            var rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rock.name = "Rock";
            rock.transform.SetParent(parent);
            rock.transform.position = position + Vector3.up * scale * 0.5f;
            rock.transform.localScale = Vector3.one * scale;
            rock.transform.rotation = Quaternion.Euler(Random.Range(0, 30f), Random.Range(0, 360f), Random.Range(0, 30f));
            SetColor(rock, color);
            return rock;
        }

        public static GameObject CreateGoldMine(Transform parent, Vector3 position)
        {
            var mine = new GameObject("GoldMine");
            mine.transform.SetParent(parent);
            mine.transform.position = position;

            var baseRock = GameObject.CreatePrimitive(PrimitiveType.Cube);
            baseRock.transform.SetParent(mine.transform);
            baseRock.transform.localScale = new Vector3(3f, 1.5f, 3f);
            baseRock.transform.localPosition = new Vector3(0, 0.75f, 0);
            SetColor(baseRock, new Color(0.45f, 0.38f, 0.3f));

            var gold = GameObject.CreatePrimitive(PrimitiveType.Cube);
            gold.transform.SetParent(mine.transform);
            gold.transform.localScale = new Vector3(2f, 0.5f, 2f);
            gold.transform.localPosition = new Vector3(0, 1.6f, 0);
            SetColor(gold, new Color(0.9f, 0.75f, 0.15f));

            var col = mine.AddComponent<BoxCollider>();
            col.center = new Vector3(0, 1f, 0);
            col.size = new Vector3(3, 2, 3);
            RemoveCollider(baseRock);
            RemoveCollider(gold);

            return mine;
        }

        public static GameObject CreateBerryBush(Transform parent, Vector3 position)
        {
            var bush = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bush.name = "BerryBush";
            bush.transform.SetParent(parent);
            bush.transform.position = position + Vector3.up * 0.6f;
            bush.transform.localScale = new Vector3(1.5f, 1f, 1.5f);
            SetColor(bush, new Color(0.2f, 0.65f, 0.15f));
            return bush;
        }

        private static void CreateWater(Transform parent)
        {
            var water = GameObject.CreatePrimitive(PrimitiveType.Plane);
            water.name = "Water";
            water.transform.SetParent(parent);
            water.transform.position = new Vector3(50, 0.01f, 0);
            water.transform.localScale = new Vector3(3, 1, 8);
            SetColor(water, new Color(0.15f, 0.4f, 0.7f, 0.8f));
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
