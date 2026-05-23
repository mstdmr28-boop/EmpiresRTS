using System.Collections.Generic;
using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Data;

namespace EmpiresRTS.Visuals
{
    /// <summary>
    /// KayKit Medieval Hexagon Pack (CC0) — Resources/KayKit altindan model yukler.
    /// Materyal atanamazsa veya mesh gorunmuyorsa null doner (procedural fallback).
    /// </summary>
    public static class KayKitVisualLibrary
    {
        private static readonly Dictionary<BuildingType, string> BuildingModels = new Dictionary<BuildingType, string>
        {
            { BuildingType.TownCenter, "building_church" },
            { BuildingType.House, "building_home_A" },
            { BuildingType.LumberCamp, "building_lumbermill" },
            { BuildingType.MiningCamp, "building_mine" },
            { BuildingType.Mill, "building_windmill" },
            { BuildingType.Barracks, "building_barracks" },
            { BuildingType.ArcheryRange, "building_archeryrange" },
            { BuildingType.Stable, "building_market" },
            { BuildingType.WatchTower, "building_tower_A" },
            { BuildingType.Wall, "wall_straight" },
            { BuildingType.Castle, "building_castle" },
        };

        private static readonly Dictionary<BuildingType, float> BuildingScales = new Dictionary<BuildingType, float>
        {
            { BuildingType.TownCenter, 2.0f },
            { BuildingType.House, 1.65f },
            { BuildingType.LumberCamp, 1.7f },
            { BuildingType.MiningCamp, 1.7f },
            { BuildingType.Mill, 1.7f },
            { BuildingType.Barracks, 1.75f },
            { BuildingType.ArcheryRange, 1.7f },
            { BuildingType.Stable, 1.7f },
            { BuildingType.WatchTower, 1.65f },
            { BuildingType.Wall, 1.5f },
            { BuildingType.Castle, 2.1f },
        };

        public static GameObject TrySpawnBuilding(BuildingType type, Player owner)
        {
            if (!VisualSettings.UseKayKit3D) return null;
            if (!BuildingModels.TryGetValue(type, out string baseName)) return null;

            string faction = GetFactionFolder(owner, type);
            string path = faction == "Neutral"
                ? $"KayKit/Buildings/Neutral/{baseName}"
                : $"KayKit/Buildings/{faction}/{baseName}_{faction.ToLower()}";

            var prefab = UnityEngine.Resources.Load<GameObject>(path);
            if (prefab == null && faction != "Blue")
                prefab = UnityEngine.Resources.Load<GameObject>($"KayKit/Buildings/Blue/{baseName}_blue");
            if (prefab == null) return null;

            var obj = Object.Instantiate(prefab);
            obj.name = type.ToString();
            obj.transform.position = Vector3.zero;

            float scale = BuildingScales.TryGetValue(type, out float s) ? s : 1.15f;
            obj.transform.localScale = Vector3.one * scale;

            StripMeshColliders(obj);
            ApplyKayKitMaterial(obj, owner != null ? owner.PlayerColor : Color.white);

            if (!HasMeshGeometry(obj))
            {
                Object.Destroy(obj);
                return null;
            }

            SnapBottomToGround(obj);
            return obj;
        }

        public static GameObject TrySpawnTree()
        {
            if (!VisualSettings.UseKayKit3D) return null;

            string[] candidates =
            {
                "KayKit/Nature/tree_single_A",
                "KayKit/Nature/trees_A_medium",
                "KayKit/Nature/trees_B_medium",
                "KayKit/Nature/trees_A_small",
            };

            string path = candidates[Random.Range(0, candidates.Length)];
            var prefab = UnityEngine.Resources.Load<GameObject>(path);
            if (prefab == null) return null;

            var obj = Object.Instantiate(prefab);
            obj.name = "Tree";
            obj.transform.position = Vector3.zero;
            float sc = Random.Range(0.85f, 1.15f);
            obj.transform.localScale = Vector3.one * sc;
            obj.transform.rotation = Quaternion.Euler(0, Random.Range(0, 360f), 0);

            StripMeshColliders(obj);
            ApplyKayKitMaterial(obj, new Color(0.35f, 0.62f, 0.28f));

            if (!HasMeshGeometry(obj))
            {
                Object.Destroy(obj);
                return null;
            }

            SnapBottomToGround(obj);

            var cap = obj.AddComponent<CapsuleCollider>();
            cap.center = new Vector3(0, 1.5f, 0);
            cap.radius = 0.8f;
            cap.height = 3f;
            return obj;
        }

        public static bool TryApplyBillboardUnit(GameObject unitObj, UnitType type)
        {
            string spriteName = type switch
            {
                UnitType.Villager => "villager",
                UnitType.Militia => "militia",
                UnitType.Spearman => "spearman",
                UnitType.Archer => "archer",
                UnitType.Knight => "knight",
                _ => "villager"
            };

            var tex = UnityEngine.Resources.Load<Texture2D>($"Kenney/Units/{spriteName}");
            if (tex == null) return false;

            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = "UnitSprite";
            quad.transform.SetParent(unitObj.transform, false);
            quad.transform.localPosition = new Vector3(0, 1.35f, 0);
            quad.transform.localScale = new Vector3(2.2f, 2.2f, 1f);
            MapVisualGenerator.RemoveCollider(quad);

            var mat = CreateSpriteMaterial(tex);
            if (mat == null)
            {
                Object.Destroy(quad);
                return false;
            }

            quad.GetComponent<Renderer>().sharedMaterial = mat;
            quad.AddComponent<BillboardSprite>();

            if (unitObj.GetComponent<CapsuleCollider>() == null)
            {
                var col = unitObj.AddComponent<CapsuleCollider>();
                col.center = new Vector3(0, 0.9f, 0);
                col.radius = 0.4f;
                col.height = 1.8f;
            }

            return true;
        }

        private static string GetFactionFolder(Player owner, BuildingType type)
        {
            if (type == BuildingType.Wall) return "Neutral";
            if (owner == null) return "Blue";
            if (owner.PlayerId == 0) return "Blue";
            return "Red";
        }

        private static Texture2D LoadKayKitAtlas()
        {
            string[] paths =
            {
                "KayKit/hexagons_medieval",
                "KayKit/Buildings/Blue/hexagons_medieval",
                "KayKit/Nature/hexagons_medieval",
            };

            foreach (var path in paths)
            {
                var tex = UnityEngine.Resources.Load<Texture2D>(path);
                if (tex != null) return tex;
            }

            return null;
        }

        private static Material CreateKayKitMaterial(Color tint, Texture2D atlas)
        {
            var mat = MaterialHelper.CreateTexturedMaterial(Color.white, MaterialHelper.TextureKind.Stone);
            if (mat == null)
                mat = MaterialHelper.CreateColoredMaterial(tint);

            if (mat == null) return null;

            if (atlas != null && mat.HasProperty("_MainTex"))
                mat.mainTexture = atlas;

            if (mat.HasProperty("_Color"))
                mat.color = Color.Lerp(Color.white, tint, 0.12f);

            if (mat.HasProperty("_Cull"))
                mat.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Off);

            return mat;
        }

        private static Material CreateSpriteMaterial(Texture2D tex)
        {
            var mat = MaterialHelper.CreateTexturedMaterial(Color.white, MaterialHelper.TextureKind.Grass);
            if (mat == null)
                mat = MaterialHelper.CreateColoredMaterial(Color.white);

            if (mat == null) return null;

            mat.mainTexture = tex;
            if (mat.HasProperty("_Color"))
                mat.color = Color.white;

            if (mat.HasProperty("_Cull"))
                mat.SetInt("_Cull", (int)UnityEngine.Rendering.CullMode.Off);

            return mat;
        }

        private static void ApplyKayKitMaterial(GameObject root, Color tint)
        {
            var atlas = LoadKayKitAtlas();

            foreach (var rend in root.GetComponentsInChildren<Renderer>(true))
            {
                if (rend == null) continue;
                rend.enabled = true;

                var mat = CreateKayKitMaterial(tint, atlas);
                if (mat == null)
                    mat = MaterialHelper.CreateColoredMaterial(Color.Lerp(new Color(0.62f, 0.58f, 0.52f), tint, 0.35f));

                if (mat != null)
                    rend.sharedMaterial = mat;
            }
        }

        private static bool HasMeshGeometry(GameObject root)
        {
            foreach (var mf in root.GetComponentsInChildren<MeshFilter>())
            {
                if (mf != null && mf.sharedMesh != null && mf.sharedMesh.vertexCount > 0)
                    return true;
            }

            foreach (var smr in root.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                if (smr != null && smr.sharedMesh != null)
                    return true;
            }

            return false;
        }

        private static void SnapBottomToGround(GameObject root)
        {
            var renderers = root.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return;

            var bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);

            float lift = -bounds.min.y;
            if (Mathf.Abs(lift) > 0.001f)
                root.transform.position += Vector3.up * lift;
        }

        private static void StripMeshColliders(GameObject root)
        {
            foreach (var col in root.GetComponentsInChildren<Collider>())
                Object.Destroy(col);
        }
    }
}
