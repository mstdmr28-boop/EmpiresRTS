#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using EmpiresRTS.Data;

namespace EmpiresRTS.Editor
{
    public static class GameDataCreator
    {
        [MenuItem("EmpiresRTS/Create Default Game Data")]
        public static void CreateAllDefaultData()
        {
            CreateUnitAssets();
            CreateBuildingAssets();
            CreateTechAssets();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("EmpiresRTS: Default game data created in Assets/Data/");
        }

        [MenuItem("EmpiresRTS/Setup Demo Scene")]
        public static void SetupDemoScene()
        {
            if (Object.FindObjectOfType<Core.GameBootstrap>() == null)
            {
                var bootstrap = new GameObject("GameBootstrap");
                bootstrap.AddComponent<Core.GameBootstrap>();
            }

            Debug.Log("EmpiresRTS: Demo scene ready. Press Play to start.");
        }

        private static void CreateUnitAssets()
        {
            CreateUnit(UnitType.Villager, "Villager", 25, 3f, 0, 50, 0, 0, 25f);
            CreateUnit(UnitType.Militia, "Militia", 40, 3.5f, 4, 60, 0, 20, 21f);
            CreateUnit(UnitType.Archer, "Archer", 35, 3f, 4, 35, 25, 0, 27f);
            CreateUnit(UnitType.Spearman, "Spearman", 45, 3.5f, 5, 35, 25, 0, 22f);
            CreateUnit(UnitType.Scout, "Scout", 45, 5f, 3, 80, 0, 0, 30f);
            CreateUnit(UnitType.Knight, "Knight", 100, 4.5f, 12, 60, 0, 75, 30f);
        }

        private static void CreateUnit(UnitType type, string name, int hp, float speed, float dmg,
            int food, int wood, int gold, float trainTime)
        {
            var asset = ScriptableObject.CreateInstance<UnitData>();
            asset.unitType = type;
            asset.displayName = name;
            asset.maxHealth = hp;
            asset.moveSpeed = speed;
            asset.attackDamage = dmg;
            asset.foodCost = food;
            asset.woodCost = wood;
            asset.goldCost = gold;
            asset.trainTime = trainTime;

            if (type == UnitType.Villager)
            {
                asset.gatherRate = 1f;
                asset.carryCapacity = 10f;
            }

            SaveAsset(asset, $"Assets/Data/Units/{name}.asset");
        }

        private static void CreateBuildingAssets()
        {
            CreateBuilding(BuildingType.TownCenter, "Town Center", 500, 275, 0, 0, 100);
            CreateBuilding(BuildingType.House, "House", 100, 30, 0, 0, 0);
            CreateBuilding(BuildingType.Barracks, "Barracks", 300, 175, 0, 0, 0);
            CreateBuilding(BuildingType.LumberCamp, "Lumber Camp", 200, 100, 0, 0, 0);
            CreateBuilding(BuildingType.MiningCamp, "Mining Camp", 200, 100, 0, 0, 0);
            CreateBuilding(BuildingType.Mill, "Mill", 200, 100, 0, 0, 0);
            CreateBuilding(BuildingType.ArcheryRange, "Archery Range", 300, 175, 0, 0, 0);
            CreateBuilding(BuildingType.Stable, "Stable", 300, 175, 0, 0, 0);
            CreateBuilding(BuildingType.WatchTower, "Watch Tower", 500, 25, 0, 0, 125);
        }

        private static void CreateBuilding(BuildingType type, string name, int hp, int wood, int food, int gold, int stone)
        {
            var asset = ScriptableObject.CreateInstance<BuildingData>();
            asset.buildingType = type;
            asset.displayName = name;
            asset.maxHealth = hp;
            asset.woodCost = wood;
            asset.foodCost = food;
            asset.goldCost = gold;
            asset.stoneCost = stone;

            switch (type)
            {
                case BuildingType.TownCenter:
                    asset.canTrainUnits = true;
                    asset.trainableUnits = new[] { UnitType.Villager };
                    asset.acceptedResources = new[]
                    {
                        ResourceType.Food, ResourceType.Wood, ResourceType.Stone, ResourceType.Gold
                    };
                    asset.providesPopulation = 5;
                    break;
                case BuildingType.House:
                    asset.providesPopulation = 5;
                    break;
                case BuildingType.Barracks:
                    asset.canTrainUnits = true;
                    asset.trainableUnits = new[] { UnitType.Militia, UnitType.Spearman };
                    break;
                case BuildingType.LumberCamp:
                    asset.acceptedResources = new[] { ResourceType.Wood };
                    break;
                case BuildingType.MiningCamp:
                    asset.acceptedResources = new[] { ResourceType.Stone, ResourceType.Gold };
                    break;
                case BuildingType.Mill:
                    asset.acceptedResources = new[] { ResourceType.Food };
                    break;
            }

            SaveAsset(asset, $"Assets/Data/Buildings/{name}.asset");
        }

        private static void CreateTechAssets()
        {
            CreateTech(AgeType.Feudal, "Feudal Age", 500, 0, 0, 0);
            CreateTech(AgeType.Castle, "Castle Age", 800, 0, 200, 0);
            CreateTech(AgeType.Imperial, "Imperial Age", 1000, 0, 800, 0);
        }

        private static void CreateTech(AgeType age, string name, int food, int wood, int gold, int stone)
        {
            var asset = ScriptableObject.CreateInstance<TechData>();
            asset.displayName = name;
            asset.targetAge = age;
            asset.foodCost = food;
            asset.woodCost = wood;
            asset.goldCost = gold;
            asset.stoneCost = stone;
            SaveAsset(asset, $"Assets/Data/Tech/{name}.asset");
        }

        private static void SaveAsset(Object asset, string path)
        {
            EnsureDirectory(path);
            AssetDatabase.CreateAsset(asset, path);
        }

        private static void EnsureDirectory(string path)
        {
            var dir = System.IO.Path.GetDirectoryName(path);
            if (!System.IO.Directory.Exists(dir))
                System.IO.Directory.CreateDirectory(dir);
        }
    }
}
#endif
