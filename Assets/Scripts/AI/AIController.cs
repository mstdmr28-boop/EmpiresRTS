using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Data;
using EmpiresRTS.Units;
using EmpiresRTS.Resources;
using EmpiresRTS.Buildings;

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
        [SerializeField] private float decisionInterval = 1.5f;

        private Player aiPlayer;
        private GameManager gameManager;
        private float decisionTimer;
        private Building townCenter;
        private readonly System.Collections.Generic.List<Villager> villagers = new System.Collections.Generic.List<Villager>();

        private int targetVillagerCount = 6;

        public void Initialize(Player player, GameManager manager)
        {
            aiPlayer = player;
            gameManager = manager;
            decisionTimer = Random.Range(0.5f, 1f);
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
                AIDifficulty.Easy => 1.4f,
                AIDifficulty.Hard => 0.75f,
                _ => 1f
            };
        }

        private void MakeDecision()
        {
            RefreshState();
            if (townCenter == null) return;

            AssignVillagersToConstruction();

            int idle = CountIdleVillagers();
            if (idle > 0)
                AssignIdleVillagers();

            if (villagers.Count < targetVillagerCount)
                TryTrainVillager();

            if (aiPlayer.GetResource(ResourceType.Wood) < 120 && CountGathering(ResourceType.Wood) == 0)
                AssignVillagersToResource(ResourceType.Wood);
            else if (aiPlayer.GetResource(ResourceType.Food) < 100 && CountGathering(ResourceType.Food) == 0)
                AssignVillagersToResource(ResourceType.Food);
            else if (aiPlayer.GetResource(ResourceType.Gold) < 80 && CountGathering(ResourceType.Gold) == 0)
                AssignVillagersToResource(ResourceType.Gold);

            TryBuildEconomy();
            TryMilitaryProduction();
        }

        private void RefreshState()
        {
            villagers.Clear();
            townCenter = null;

            foreach (var building in gameManager.AllBuildings)
            {
                if (building == null || building.Owner != aiPlayer) continue;
                if (building.Data != null && building.Data.buildingType == BuildingType.TownCenter)
                    townCenter = building;
            }

            foreach (var unit in gameManager.AllUnits)
            {
                if (unit == null || unit.Owner != aiPlayer) continue;
                if (unit is Villager villager)
                    villagers.Add(villager);
            }
        }

        private void AssignVillagersToConstruction()
        {
            foreach (var building in gameManager.AllBuildings)
            {
                if (building == null || building.Owner != aiPlayer || building.IsConstructed) continue;

                foreach (var villager in villagers)
                {
                    if (villager.IsIdle)
                        villager.BuildAt(building);
                }
            }
        }

        private int CountIdleVillagers()
        {
            int n = 0;
            foreach (var v in villagers)
                if (v.IsIdle) n++;
            return n;
        }

        private int CountGathering(ResourceType type)
        {
            int n = 0;
            foreach (var v in villagers)
                if (!v.IsIdle && v.State == VillagerState.Gathering) n++;
            return n;
        }

        private void AssignIdleVillagers()
        {
            if (HasIncompleteConstruction()) return;

            ResourceType want = ResourceType.Wood;
            if (aiPlayer.GetResource(ResourceType.Food) < aiPlayer.GetResource(ResourceType.Wood))
                want = ResourceType.Food;
            AssignVillagersToResource(want);
        }

        private bool HasIncompleteConstruction()
        {
            foreach (var b in gameManager.AllBuildings)
            {
                if (b != null && b.Owner == aiPlayer && !b.IsConstructed)
                    return true;
            }
            return false;
        }

        private void TryTrainVillager()
        {
            var unitData = UnitFactory.GetUnitData(UnitType.Villager);
            townCenter.TryQueueUnit(unitData);
        }

        private void AssignVillagersToResource(ResourceType type)
        {
            var node = ResourceManager.Instance?.FindNearestNode(townCenter.transform.position, type, 120f);
            if (node == null) return;

            foreach (var villager in villagers)
            {
                if (villager.IsIdle)
                    villager.GatherFrom(node);
            }
        }

        private void TryBuildEconomy()
        {
            if (HasIncompleteConstruction()) return;

            if (!HasBuildingOfType(BuildingType.LumberCamp) && aiPlayer.GetResource(ResourceType.Wood) >= 100)
                TryBuildStructure(BuildingType.LumberCamp);
            else if (!HasBuildingOfType(BuildingType.Mill) && aiPlayer.GetResource(ResourceType.Wood) >= 100)
                TryBuildStructure(BuildingType.Mill);
            else if (!HasBuildingOfType(BuildingType.MiningCamp) && aiPlayer.GetResource(ResourceType.Wood) >= 100)
                TryBuildStructure(BuildingType.MiningCamp);
            else if (!HasBuildingOfType(BuildingType.House) && aiPlayer.GetResource(ResourceType.Wood) >= 30)
                TryBuildStructure(BuildingType.House);
        }

        /// <summary>Insaat halinde veya tamamlanmis — tekrar insaat baslatma.</summary>
        private bool HasBuildingOfType(BuildingType type)
        {
            foreach (var b in gameManager.AllBuildings)
            {
                if (b != null && b.Owner == aiPlayer && b.Data != null && b.Data.buildingType == type)
                    return true;
            }
            return false;
        }

        private bool HasCompletedBuilding(BuildingType type)
        {
            foreach (var b in gameManager.AllBuildings)
            {
                if (b != null && b.Owner == aiPlayer && b.Data != null &&
                    b.Data.buildingType == type && b.IsConstructed)
                    return true;
            }
            return false;
        }

        private void TryMilitaryProduction()
        {
            if (aiPlayer.CurrentAge < AgeType.Feudal) return;

            Building barracks = null;
            foreach (var building in gameManager.AllBuildings)
            {
                if (building.Owner == aiPlayer && building.Data != null &&
                    building.Data.buildingType == BuildingType.Barracks && building.IsConstructed)
                {
                    barracks = building;
                    break;
                }
            }

            if (barracks == null)
            {
                if (!HasBuildingOfType(BuildingType.Barracks) && aiPlayer.GetResource(ResourceType.Wood) >= 175)
                    TryBuildStructure(BuildingType.Barracks);
                return;
            }

            int militaryCount = 0;
            foreach (var unit in gameManager.AllUnits)
            {
                if (unit.Owner == aiPlayer && unit is MilitaryUnit)
                    militaryCount++;
            }

            if (militaryCount >= 8)
            {
                LaunchAttack();
                return;
            }

            var militiaData = UnitFactory.GetUnitData(UnitType.Militia);
            barracks.TryQueueUnit(militiaData);
        }

        private void TryBuildStructure(BuildingType type)
        {
            var data = BuildingFactory.GetBuildingData(type);
            if (data == null || !aiPlayer.CanAfford(data.GetCosts())) return;

            Vector3 buildPos = FindBuildPosition(type);
            if (!MapPlacementValidator.IsValidBuildingSite(buildPos, data.size)) return;

            aiPlayer.SpendResources(data.GetCosts());
            var building = BuildingFactory.CreateBuilding(type, buildPos, aiPlayer, startBuilt: false);

            foreach (var villager in villagers)
            {
                if (villager.IsIdle)
                    villager.BuildAt(building);
            }
        }

        private Vector3 FindBuildPosition(BuildingType type)
        {
            var data = BuildingFactory.GetBuildingData(type);
            Vector3 center = townCenter.transform.position;
            for (int i = 0; i < 24; i++)
            {
                Vector3 pos = MapSettings.ClampToPlayable(
                    center + new Vector3(Random.Range(-22f, 22f), 0, Random.Range(-22f, 22f)));
                pos = new Vector3(Mathf.Round(pos.x / 2f) * 2f, 0f, Mathf.Round(pos.z / 2f) * 2f);
                if (Vector3.Distance(pos, center) >= 6f &&
                    MapPlacementValidator.IsValidBuildingSite(pos, data.size))
                    return pos;
            }
            return MapSettings.ClampToPlayable(center + new Vector3(8f, 0, 8f));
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
