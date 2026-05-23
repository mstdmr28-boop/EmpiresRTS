using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Data;

namespace EmpiresRTS.Buildings
{
    public static class BuildingFactory
    {
        public static Building CreateBuilding(BuildingType type, Vector3 position, Player owner, bool startBuilt = true)
        {
            var buildingData = GetBuildingData(type);

            var visual = BuildingVisualFactory.CreateVisual(type, owner);
            visual.name = $"{type}_{owner.PlayerName}";
            float groundY = visual.transform.position.y;
            visual.transform.position = new Vector3(position.x, groundY, position.z);

            if (visual.GetComponent<Selectable>() == null)
                visual.AddComponent<Selectable>();

            var building = visual.AddComponent<Building>();

            var spawnPoint = new GameObject("SpawnPoint").transform;
            spawnPoint.SetParent(visual.transform);
            spawnPoint.localPosition = new Vector3(0, 0, 3f);

            building.Initialize(buildingData, owner, startBuilt);

            if (type == BuildingType.TownCenter && visual.GetComponent<AgeAdvancement>() == null)
                visual.AddComponent<AgeAdvancement>();

            if (HasRallyPoint(type) && visual.GetComponent<BuildingRally>() == null)
                visual.AddComponent<BuildingRally>();

            return building;
        }

        private static bool HasRallyPoint(BuildingType type)
        {
            return type == BuildingType.TownCenter || type == BuildingType.Barracks ||
                   type == BuildingType.ArcheryRange || type == BuildingType.Stable ||
                   type == BuildingType.Castle;
        }

        public static BuildingData GetBuildingData(BuildingType type)
        {
            var database = GameManager.Instance?.Database;
            var buildingData = database?.GetBuildingData(type);
            if (buildingData == null)
                buildingData = CreateFallbackBuildingData(type);
            return buildingData;
        }

        private static BuildingData CreateFallbackBuildingData(BuildingType type)
        {
            var data = ScriptableObject.CreateInstance<BuildingData>();
            data.buildingType = type;
            data.displayName = type.ToString();
            data.maxHealth = 200;
            data.buildTime = 10f;
            data.size = Vector2Int.one;

            switch (type)
            {
                case BuildingType.TownCenter:
                    data.buildTime = 30f;
                    data.maxHealth = 500;
                    data.size = new Vector2Int(3, 3);
                    data.canTrainUnits = true;
                    data.trainableUnits = new[] { UnitType.Villager };
                    data.acceptedResources = new[]
                    {
                        ResourceType.Food, ResourceType.Wood, ResourceType.Stone, ResourceType.Gold
                    };
                    data.providesPopulation = 5;
                    data.woodCost = 275;
                    data.stoneCost = 100;
                    break;
                case BuildingType.House:
                    data.providesPopulation = 5;
                    data.woodCost = 30;
                    data.buildTime = 5f;
                    break;
                case BuildingType.Barracks:
                    data.canTrainUnits = true;
                    data.trainableUnits = new[] { UnitType.Militia, UnitType.Spearman };
                    data.woodCost = 175;
                    data.requiredAge = AgeType.Feudal;
                    data.size = new Vector2Int(2, 2);
                    data.buildTime = 15f;
                    break;
                case BuildingType.LumberCamp:
                    data.acceptedResources = new[] { ResourceType.Wood };
                    data.woodCost = 100;
                    data.buildTime = 10f;
                    break;
                case BuildingType.MiningCamp:
                    data.acceptedResources = new[] { ResourceType.Stone, ResourceType.Gold };
                    data.woodCost = 100;
                    data.buildTime = 10f;
                    break;
                case BuildingType.Mill:
                    data.acceptedResources = new[] { ResourceType.Food };
                    data.woodCost = 100;
                    data.buildTime = 10f;
                    break;
                case BuildingType.ArcheryRange:
                    data.canTrainUnits = true;
                    data.trainableUnits = new[] { UnitType.Archer };
                    data.woodCost = 175;
                    data.requiredAge = AgeType.Castle;
                    data.size = new Vector2Int(2, 2);
                    break;
                case BuildingType.Stable:
                    data.canTrainUnits = true;
                    data.trainableUnits = new[] { UnitType.Knight };
                    data.woodCost = 175;
                    data.goldCost = 50;
                    data.requiredAge = AgeType.Castle;
                    data.size = new Vector2Int(2, 2);
                    data.buildTime = 15f;
                    break;
                case BuildingType.Wall:
                    data.maxHealth = 120;
                    data.woodCost = 5;
                    data.stoneCost = 5;
                    data.size = new Vector2Int(1, 1);
                    data.buildTime = 5f;
                    break;
                case BuildingType.WatchTower:
                    data.maxHealth = 350;
                    data.woodCost = 50;
                    data.stoneCost = 50;
                    data.size = new Vector2Int(1, 1);
                    data.buildTime = 15f;
                    break;
                case BuildingType.Castle:
                    data.maxHealth = 800;
                    data.canTrainUnits = true;
                    data.trainableUnits = new[] { UnitType.Knight, UnitType.Spearman };
                    data.woodCost = 200;
                    data.stoneCost = 200;
                    data.goldCost = 100;
                    data.requiredAge = AgeType.Castle;
                    data.size = new Vector2Int(3, 3);
                    data.buildTime = 30f;
                    break;
            }

            return data;
        }
    }
}
