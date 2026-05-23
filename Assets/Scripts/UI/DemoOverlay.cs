using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Data;
using EmpiresRTS.Buildings;
using EmpiresRTS.Units;

namespace EmpiresRTS.UI
{
    /// <summary>
    /// Canvas gerektirmeyen anında çalışan demo arayüzü.
    /// Kaynaklar, kontroller ve hızlı komutlar gösterir.
    /// </summary>
    public class DemoOverlay : MonoBehaviour
    {
        private BuildingPlacer buildingPlacer;
        private GUIStyle boxStyle;
        private GUIStyle labelStyle;
        private bool stylesReady;

        private void Start()
        {
            buildingPlacer = FindObjectOfType<BuildingPlacer>();
        }

        private void InitStyles()
        {
            if (stylesReady) return;
            boxStyle = new GUIStyle(GUI.skin.box)
            {
                fontSize = 14,
                alignment = TextAnchor.UpperLeft
            };
            labelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 14,
                richText = true
            };
            stylesReady = true;
        }

        private void OnGUI()
        {
            if (PlatformHelper.UseMobileControls) return;

            InitStyles();

            var player = GameManager.Instance?.HumanPlayer;
            if (player == null) return;

            DrawResourcePanel(player);
            DrawControlPanel();
            DrawActionPanel(player);
            DrawVersionBadge();
        }

        private void DrawResourcePanel(Player player)
        {
            GUILayout.BeginArea(new Rect(10, 10, 260, 130), boxStyle);
            GUILayout.Label("<b>EmpiresRTS v0.1 — Demo</b>", labelStyle);
            GUILayout.Label($"Yiyecek: {player.GetResource(ResourceType.Food)}", labelStyle);
            GUILayout.Label($"Odun: {player.GetResource(ResourceType.Wood)}", labelStyle);
            GUILayout.Label($"Taş: {player.GetResource(ResourceType.Stone)}", labelStyle);
            GUILayout.Label($"Altın: {player.GetResource(ResourceType.Gold)}", labelStyle);
            GUILayout.Label($"Nüfus: {player.Population}/{player.PopulationCap}  |  Çağ: {player.CurrentAge}", labelStyle);
            GUILayout.EndArea();
        }

        private void DrawControlPanel()
        {
            GUILayout.BeginArea(new Rect(10, Screen.height - 170, 340, 160), boxStyle);
            GUILayout.Label("<b>Kontroller</b>", labelStyle);
            GUILayout.Label("Sol tık: Seç  |  Sürükle: Kutu seç", labelStyle);
            GUILayout.Label("Sağ tık: Hareket / topla / inşa", labelStyle);
            GUILayout.Label("WASD: Kamera  |  Tekerlek: Zoom", labelStyle);
            GUILayout.Label("Q/E: Döndür  |  ESC: Bina iptal", labelStyle);
            GUILayout.EndArea();
        }

        private void DrawActionPanel(Player player)
        {
            if (buildingPlacer == null) return;

            GUILayout.BeginArea(new Rect(Screen.width - 210, 10, 200, 220), boxStyle);
            GUILayout.Label("<b>Hızlı Komutlar</b>", labelStyle);

            if (GUILayout.Button("Köylü Üret (Town Center)"))
                TrainVillager(player);

            if (GUILayout.Button("Ev İnşa Et"))
                StartBuild(BuildingType.House, player);

            if (GUILayout.Button("Kışla İnşa Et"))
                StartBuild(BuildingType.Barracks, player);

            if (GUILayout.Button("Oduncu Kampı"))
                StartBuild(BuildingType.LumberCamp, player);

            if (GUILayout.Button("Değirmen"))
                StartBuild(BuildingType.Mill, player);

            if (buildingPlacer.IsPlacing && GUILayout.Button("İptal (ESC)"))
                buildingPlacer.CancelPlacementPublic();

            GUILayout.EndArea();
        }

        private void DrawVersionBadge()
        {
            GUILayout.BeginArea(new Rect(Screen.width - 160, Screen.height - 30, 150, 25));
            GUILayout.Label("v0.1.0 — Faz 1 Demo", labelStyle);
            GUILayout.EndArea();
        }

        private void Update()
        {
            if (UnityEngine.Input.GetKeyDown(KeyCode.Escape) && buildingPlacer != null && buildingPlacer.IsPlacing)
                buildingPlacer.CancelPlacementPublic();
        }

        private void TrainVillager(Player player)
        {
            foreach (var building in GameManager.Instance.AllBuildings)
            {
                if (building.Owner == player && building.Data.buildingType == BuildingType.TownCenter)
                {
                    var data = GameManager.Instance.Database?.GetUnitData(UnitType.Villager);
                    if (data != null)
                        building.TryQueueUnit(data);
                    return;
                }
            }
        }

        private void StartBuild(BuildingType type, Player player)
        {
            var data = GameManager.Instance?.Database?.GetBuildingData(type);
            if (data != null && buildingPlacer != null)
                buildingPlacer.StartPlacement(data, player);
        }
    }
}
