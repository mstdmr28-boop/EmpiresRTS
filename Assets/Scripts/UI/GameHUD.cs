using UnityEngine;
using UnityEngine.UI;
using TMPro;
using EmpiresRTS.Core;
using EmpiresRTS.Data;
using EmpiresRTS.Buildings;

namespace EmpiresRTS.UI
{
    public class GameHUD : MonoBehaviour
    {
        [Header("Resource Labels")]
        [SerializeField] private TextMeshProUGUI foodText;
        [SerializeField] private TextMeshProUGUI woodText;
        [SerializeField] private TextMeshProUGUI stoneText;
        [SerializeField] private TextMeshProUGUI goldText;
        [SerializeField] private TextMeshProUGUI populationText;
        [SerializeField] private TextMeshProUGUI ageText;

        [Header("Build Buttons")]
        [SerializeField] private BuildingPlacer buildingPlacer;

        private Player humanPlayer;

        private void OnEnable()
        {
            GameEvents.OnResourceChanged += UpdateResourceDisplay;
            GameEvents.OnAgeAdvanced += UpdateAgeDisplay;
        }

        private void OnDisable()
        {
            GameEvents.OnResourceChanged -= UpdateResourceDisplay;
            GameEvents.OnAgeAdvanced -= UpdateAgeDisplay;
        }

        private void Start()
        {
            humanPlayer = GameManager.Instance?.HumanPlayer;
            RefreshAll();
        }

        private void RefreshAll()
        {
            if (humanPlayer == null) return;

            UpdateResourceDisplay(humanPlayer, ResourceType.Food, humanPlayer.GetResource(ResourceType.Food));
            UpdateResourceDisplay(humanPlayer, ResourceType.Wood, humanPlayer.GetResource(ResourceType.Wood));
            UpdateResourceDisplay(humanPlayer, ResourceType.Stone, humanPlayer.GetResource(ResourceType.Stone));
            UpdateResourceDisplay(humanPlayer, ResourceType.Gold, humanPlayer.GetResource(ResourceType.Gold));
            UpdateAgeDisplay(humanPlayer, humanPlayer.CurrentAge);
            UpdatePopulation();
        }

        private void UpdateResourceDisplay(Player player, ResourceType type, int amount)
        {
            if (player != humanPlayer) return;

            switch (type)
            {
                case ResourceType.Food: SetText(foodText, amount); break;
                case ResourceType.Wood: SetText(woodText, amount); break;
                case ResourceType.Stone: SetText(stoneText, amount); break;
                case ResourceType.Gold: SetText(goldText, amount); break;
            }
        }

        private void UpdateAgeDisplay(Player player, AgeType age)
        {
            if (player != humanPlayer) return;
            SetText(ageText, age.ToString());
        }

        private void UpdatePopulation()
        {
            if (humanPlayer == null) return;
            SetText(populationText, $"{humanPlayer.Population}/{humanPlayer.PopulationCap}");
        }

        private static void SetText(TextMeshProUGUI text, object value)
        {
            if (text != null)
                text.text = value.ToString();
        }

        public void OnBuildHouse() => StartBuild(BuildingType.House);
        public void OnBuildBarracks() => StartBuild(BuildingType.Barracks);
        public void OnBuildLumberCamp() => StartBuild(BuildingType.LumberCamp);
        public void OnBuildMiningCamp() => StartBuild(BuildingType.MiningCamp);
        public void OnBuildMill() => StartBuild(BuildingType.Mill);

        private void StartBuild(BuildingType type)
        {
            if (buildingPlacer == null || humanPlayer == null) return;

            var data = GameManager.Instance?.Database?.GetBuildingData(type);
            if (data != null)
                buildingPlacer.StartPlacement(data, humanPlayer);
        }

        public void OnTrainVillager()
        {
            var townCenter = FindPlayerTownCenter();
            var villagerData = GameManager.Instance?.Database?.GetUnitData(UnitType.Villager);
            if (townCenter != null && villagerData != null)
                townCenter.TryQueueUnit(villagerData);
        }

        private Building FindPlayerTownCenter()
        {
            foreach (var building in GameManager.Instance.AllBuildings)
            {
                if (building.Owner == humanPlayer && building.Data.buildingType == BuildingType.TownCenter)
                    return building;
            }
            return null;
        }
    }
}
