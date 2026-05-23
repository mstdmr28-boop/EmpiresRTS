using System;
using UnityEngine;
using EmpiresRTS.Data;

namespace EmpiresRTS.Data
{
    [CreateAssetMenu(fileName = "BuildingData", menuName = "EmpiresRTS/Building Data")]
    public class BuildingData : ScriptableObject
    {
        public string displayName;
        public BuildingType buildingType;
        public AgeType requiredAge = AgeType.Dark;

        [Header("Stats")]
        public int maxHealth = 200;
        public Vector2Int size = Vector2Int.one;
        public float buildTime = 30f;

        [Header("Costs")]
        public int foodCost;
        public int woodCost;
        public int goldCost;
        public int stoneCost;

        [Header("Population")]
        public int providesPopulation;

        [Header("Production")]
        public bool canTrainUnits;
        public UnitType[] trainableUnits;
        public bool isDropOffPoint;
        public ResourceType[] acceptedResources;

        public ResourceCost[] GetCosts()
        {
            var costs = new System.Collections.Generic.List<ResourceCost>();
            if (foodCost > 0) costs.Add(new ResourceCost(ResourceType.Food, foodCost));
            if (woodCost > 0) costs.Add(new ResourceCost(ResourceType.Wood, woodCost));
            if (goldCost > 0) costs.Add(new ResourceCost(ResourceType.Gold, goldCost));
            if (stoneCost > 0) costs.Add(new ResourceCost(ResourceType.Stone, stoneCost));
            return costs.ToArray();
        }
    }
}
