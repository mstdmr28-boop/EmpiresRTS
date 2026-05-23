using System;
using UnityEngine;
using EmpiresRTS.Data;

namespace EmpiresRTS.Data
{
    [CreateAssetMenu(fileName = "TechData", menuName = "EmpiresRTS/Tech Data")]
    public class TechData : ScriptableObject
    {
        public string displayName;
        public AgeType targetAge;
        public float researchTime = 60f;

        public int foodCost;
        public int woodCost;
        public int goldCost;
        public int stoneCost;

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
