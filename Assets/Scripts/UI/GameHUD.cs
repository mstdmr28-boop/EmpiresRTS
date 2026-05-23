using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Data;
using EmpiresRTS.Buildings;

namespace EmpiresRTS.UI
{
    /// <summary>
    /// Canvas tabanli HUD (ileride genisletilecek). Demo icin DemoOverlay/MobileUI kullanilir.
    /// </summary>
    public class GameHUD : MonoBehaviour
    {
        [SerializeField] private BuildingPlacer buildingPlacer;
        private Player humanPlayer;

        private void OnEnable()
        {
            GameEvents.OnResourceChanged += OnResourceChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnResourceChanged -= OnResourceChanged;
        }

        private void Start()
        {
            humanPlayer = GameManager.Instance?.HumanPlayer;
            if (buildingPlacer == null)
                buildingPlacer = FindObjectOfType<BuildingPlacer>();
        }

        private void OnResourceChanged(Player player, ResourceType type, int amount)
        {
            // Canvas UI baglandiginda guncellenecek
        }

        public void OnBuildHouse() => StartBuild(BuildingType.House);
        public void OnBuildBarracks() => StartBuild(BuildingType.Barracks);

        private void StartBuild(BuildingType type)
        {
            if (buildingPlacer == null || humanPlayer == null) return;
            var data = GameManager.Instance?.Database?.GetBuildingData(type);
            if (data != null)
                buildingPlacer.StartPlacement(data, humanPlayer);
        }
    }
}
