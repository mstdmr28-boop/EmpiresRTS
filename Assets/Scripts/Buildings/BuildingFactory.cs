using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Data;

namespace EmpiresRTS.Buildings
{
    public static class BuildingFactory
    {
        public static Building CreateBuilding(BuildingType type, Vector3 position, Player owner, bool startBuilt = true)
        {
            var database = GameManager.Instance?.Database;
            var buildingData = database?.GetBuildingData(type);
            if (buildingData == null)
            {
                Debug.LogWarning($"BuildingData not found for {type}. Using fallback values.");
                buildingData = CreateFallbackBuildingData(type);
            }

            var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = $"{type}_{owner.PlayerName}";
            obj.transform.position = position + Vector3.up;
            obj.transform.localScale = new Vector3(
                buildingData.size.x * 2f,
                2f,
                buildingData.size.y * 2f
            );

            var building = obj.AddComponent<Building>();
            var selectable = obj.GetComponent<Selectable>();
            if (selectable == null)
                selectable = obj.AddComponent<Selectable>();

            var spawnPoint = new GameObject("SpawnPoint").transform;
            spawnPoint.SetParent(obj.transform);
            spawnPoint.localPosition = Vector3.forward * 2f;

            building.Initialize(buildingData, owner, startBuilt);
            return building;
        }

        private static BuildingData CreateFallbackBuildingData(BuildingType type)
        {
            var data = ScriptableObject.CreateInstance<BuildingData>();
            data.buildingType = type;
            data.displayName = type.ToString();
            data.maxHealth = 200;
            data.buildTime = 30f;
            data.size = Vector2Int.one;

            switch (type)
            {
                case BuildingType.TownCenter:
                    data.maxHealth = 500;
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
                    data.buildTime = 15f;
                    break;
                case BuildingType.Barracks:
                    data.canTrainUnits = true;
                    data.trainableUnits = new[] { UnitType.Militia, UnitType.Spearman };
                    data.woodCost = 175;
                    break;
                case BuildingType.LumberCamp:
                    data.acceptedResources = new[] { ResourceType.Wood };
                    data.woodCost = 100;
                    break;
                case BuildingType.MiningCamp:
                    data.acceptedResources = new[] { ResourceType.Stone, ResourceType.Gold };
                    data.woodCost = 100;
                    break;
                case BuildingType.Mill:
                    data.acceptedResources = new[] { ResourceType.Food };
                    data.woodCost = 100;
                    break;
            }

            return data;
        }
    }
}
