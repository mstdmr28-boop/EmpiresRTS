using System;
using UnityEngine;
using EmpiresRTS.Data;

namespace EmpiresRTS.Data
{
    [Serializable]
    public struct ResourceCost
    {
        public ResourceType type;
        public int amount;

        public ResourceCost(ResourceType type, int amount)
        {
            this.type = type;
            this.amount = amount;
        }
    }

    [CreateAssetMenu(fileName = "UnitData", menuName = "EmpiresRTS/Unit Data")]
    public class UnitData : ScriptableObject
    {
        public string displayName;
        public UnitType unitType;
        public AgeType requiredAge = AgeType.Dark;

        [Header("Stats")]
        public int maxHealth = 40;
        public float moveSpeed = 3.5f;
        public float attackDamage = 5f;
        public float attackRange = 1.5f;
        public float attackCooldown = 1.5f;
        public float sightRange = 10f;

        [Header("Economy")]
        public int foodCost;
        public int woodCost;
        public int goldCost;
        public int stoneCost;
        public float trainTime = 15f;

        [Header("Gathering")]
        public float gatherRate = 1f;
        public float carryCapacity = 10f;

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
