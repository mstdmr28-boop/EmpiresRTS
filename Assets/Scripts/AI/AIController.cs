using System.Collections.Generic;
using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Data;
using EmpiresRTS.Units;
using EmpiresRTS.Buildings;
using EmpiresRTS.Resources;

namespace EmpiresRTS.AI
{
    public enum AIDifficulty
    {
        Easy,
        Medium,
        Hard
    }

    public class AIController : MonoBehaviour
    {
        [SerializeField] private AIDifficulty difficulty = AIDifficulty.Medium;
        [SerializeField] private float decisionInterval = 2f;

        private Player aiPlayer;
        private GameManager gameManager;
        private float decisionTimer;
        private Building townCenter;
        private readonly List<Villager> villagers = new List<Villager>();

        private int targetVillagerCount = 8;
        private int targetMilitaryCount = 10;

        public void Initialize(Player player, GameManager manager)
        {
            aiPlayer = player;
            gameManager = manager;
            decisionTimer = Random.Range(0f, decisionInterval);
        }

        private void Update()
        {
            if (aiPlayer == null || gameManager == null) return;

            decisionTimer -= Time.deltaTime;
            if (decisionTimer <= 0f)
            {
                decisionTimer = decisionInterval * GetDifficultyMultiplier();
                MakeDecision();
            }
        }

        private float GetDifficultyMultiplier()
        {
            return difficulty switch
            {
                AIDifficulty.Easy => 1.5f,
                AIDifficulty.Hard => 0.7f,
                _ => 1f
            };
        }

        private void MakeDecision()
        {
            RefreshState();

            if (townCenter == null)
                return;

            if (villagers.Count < targetVillagerCount)
            {
                TryTrainVillager();
                return;
            }

            if (aiPlayer.GetResource(ResourceType.Food) < 100)
                AssignVillagersToResource(ResourceType.Food);
            else if (aiPlayer.GetResource(ResourceType.Wood) < 150)
                AssignVillagersToResource(ResourceType.Wood);
            else if (aiPlayer.GetResource(ResourceType.Gold) < 100)
                AssignVillagersToResource(ResourceType.Gold);
            else
                TryMilitaryProduction();
        }

        private void RefreshState()
        {
            villagers.Clear();
            townCenter = null;

            foreach (var building in gameManager.AllBuildings)
            {
                if (building == null || building.Owner != aiPlayer) continue;
                if (building.Data.buildingType == BuildingType.TownCenter)
                    townCenter = building;
            }

            foreach (var unit in gameManager.AllUnits)
            {
                if (unit == null || unit.Owner != aiPlayer) continue;
                if (unit is Villager villager)
                    villagers.Add(villager);
            }
        }

        private void TryTrainVillager()
        {
            var unitData = gameManager.Database?.GetUnitData(UnitType.Villager);
            if (unitData == null) return;
            townCenter.TryQueueUnit(unitData);
        }

        private void AssignVillagersToResource(ResourceType type)
        {
            var node = ResourceManager.Instance?.FindNearestNode(
                townCenter.transform.position, type);

            if (node == null) return;

            foreach (var villager in villagers)
            {
                if (villager.State == VillagerState.Idle)
                    villager.GatherFrom(node);
            }
        }

        private void TryMilitaryProduction()
        {
            Building barracks = null;
            foreach (var building in gameManager.AllBuildings)
            {
                if (building.Owner == aiPlayer && building.Data.buildingType == BuildingType.Barracks)
                {
                    barracks = building;
                    break;
                }
            }

            if (barracks == null)
            {
                TryBuildStructure(BuildingType.Barracks);
                return;
            }

            int militaryCount = 0;
            foreach (var unit in gameManager.AllUnits)
            {
                if (unit.Owner == aiPlayer && unit is MilitaryUnit)
                    militaryCount++;
            }

            if (militaryCount >= targetMilitaryCount)
            {
                LaunchAttack();
                return;
            }

            var militiaData = gameManager.Database?.GetUnitData(UnitType.Militia);
            if (militiaData != null)
                barracks.TryQueueUnit(militiaData);
        }

        private void TryBuildStructure(BuildingType type)
        {
            var data = gameManager.Database?.GetBuildingData(type);
            if (data == null || !aiPlayer.CanAfford(data.GetCosts())) return;

            Vector3 buildPos = townCenter.transform.position + Random.insideUnitSphere * 10f;
            buildPos.y = 0f;

            aiPlayer.SpendResources(data.GetCosts());
            var building = BuildingFactory.CreateBuilding(type, buildPos, aiPlayer, startBuilt: false);

            foreach (var villager in villagers)
            {
                if (villager.State == VillagerState.Idle)
                {
                    villager.BuildAt(building);
                    break;
                }
            }
        }

        private void LaunchAttack()
        {
            Unit target = null;
            float nearestDist = float.MaxValue;

            foreach (var unit in gameManager.AllUnits)
            {
                if (unit == null || !unit.IsAlive || unit.Owner == aiPlayer) continue;

                float dist = Vector3.Distance(townCenter.transform.position, unit.transform.position);
                if (dist < nearestDist)
                {
                    nearestDist = dist;
                    target = unit;
                }
            }

            if (target == null) return;

            foreach (var unit in gameManager.AllUnits)
            {
                if (unit.Owner == aiPlayer && unit is MilitaryUnit military)
                    military.Attack(target);
            }
        }
    }
}
