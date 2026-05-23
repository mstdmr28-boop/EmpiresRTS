using System;
using System.Collections.Generic;
using UnityEngine;
using EmpiresRTS.Data;
using EmpiresRTS.Units;
using EmpiresRTS.Buildings;

namespace EmpiresRTS.Core
{
    public static class GameEvents
    {
        public static event Action<Player> OnPlayerDefeated;
        public static event Action<Player> OnPlayerVictory;
        public static event Action<Player, ResourceType, int> OnResourceChanged;
        public static event Action<Player, AgeType> OnAgeAdvanced;
        public static event Action<Selectable> OnSelectionChanged;
        public static event Action<Building> OnBuildingPlaced;
        public static event Action<Unit> OnUnitTrained;

        public static void RaisePlayerDefeated(Player player) => OnPlayerDefeated?.Invoke(player);
        public static void RaisePlayerVictory(Player player) => OnPlayerVictory?.Invoke(player);
        public static void RaiseResourceChanged(Player player, ResourceType type, int amount) =>
            OnResourceChanged?.Invoke(player, type, amount);
        public static void RaiseAgeAdvanced(Player player, AgeType age) => OnAgeAdvanced?.Invoke(player, age);
        public static void RaiseSelectionChanged(Selectable selectable) => OnSelectionChanged?.Invoke(selectable);
        public static void RaiseBuildingPlaced(Building building) => OnBuildingPlaced?.Invoke(building);
        public static void RaiseUnitTrained(Unit unit) => OnUnitTrained?.Invoke(unit);
    }

    public class Player : MonoBehaviour
    {
        [SerializeField] private int playerId;
        [SerializeField] private string playerName = "Player";
        [SerializeField] private Color playerColor = Color.blue;
        [SerializeField] private bool isAI;
        [SerializeField] private AgeType currentAge = AgeType.Dark;

        private readonly Dictionary<ResourceType, int> resources = new Dictionary<ResourceType, int>();
        private int population;
        private int populationCap = 5;

        public int PlayerId => playerId;
        public string PlayerName => playerName;
        public Color PlayerColor => playerColor;
        public bool IsAI => isAI;
        public AgeType CurrentAge => currentAge;
        public int Population => population;
        public int PopulationCap => populationCap;

        public void Initialize(int id, string name, Color color, bool ai = false)
        {
            playerId = id;
            playerName = name;
            playerColor = color;
            isAI = ai;

            resources.Clear();
            foreach (ResourceType type in Enum.GetValues(typeof(ResourceType)))
                resources[type] = 200;
        }

        public int GetResource(ResourceType type) =>
            resources.TryGetValue(type, out int amount) ? amount : 0;

        public void AddResource(ResourceType type, int amount)
        {
            if (amount <= 0) return;
            resources[type] = GetResource(type) + amount;
            GameEvents.RaiseResourceChanged(this, type, resources[type]);
        }

        public bool SpendResources(ResourceCost[] costs)
        {
            if (!CanAfford(costs)) return false;

            foreach (var cost in costs)
                resources[cost.type] = GetResource(cost.type) - cost.amount;

            foreach (var cost in costs)
                GameEvents.RaiseResourceChanged(this, cost.type, GetResource(cost.type));

            return true;
        }

        public bool CanAfford(ResourceCost[] costs)
        {
            foreach (var cost in costs)
            {
                if (GetResource(cost.type) < cost.amount)
                    return false;
            }
            return true;
        }

        public void SetPopulation(int current, int cap)
        {
            population = current;
            populationCap = cap;
        }

        public void AdvanceAge(AgeType newAge)
        {
            if (newAge <= currentAge) return;
            currentAge = newAge;
            GameEvents.RaiseAgeAdvanced(this, newAge);
        }
    }
}
