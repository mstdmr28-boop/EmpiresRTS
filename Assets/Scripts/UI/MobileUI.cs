using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Data;
using EmpiresRTS.Buildings;
using EmpiresRTS.Units;
using EmpiresRTS.Input;

namespace EmpiresRTS.UI
{
    /// <summary>
    /// Mobil cihazlar icin buyuk dokunmatik butonlu arayuz.
    /// </summary>
    public class MobileUI : MonoBehaviour
    {
        private static MobileUI instance;

        private BuildingPlacer buildingPlacer;
        private SelectionManager selectionManager;
        private GUIStyle boxStyle;
        private GUIStyle labelStyle;
        private GUIStyle buttonStyle;
        private bool stylesReady;

        private Rect topBarRect;
        private Rect bottomBarRect;
        private Rect actionPanelRect;

        private void Awake()
        {
            instance = this;
        }

        private void Start()
        {
            buildingPlacer = FindObjectOfType<BuildingPlacer>();
            selectionManager = FindObjectOfType<SelectionManager>();
        }

        private void OnDestroy()
        {
            if (instance == this) instance = null;
        }

        public static bool IsTouchOverUI(Vector2 screenPos)
        {
            if (instance == null || !PlatformHelper.UseMobileControls) return false;

            Vector2 guiPos = new Vector2(screenPos.x, Screen.height - screenPos.y);
            return instance.topBarRect.Contains(guiPos) ||
                   instance.bottomBarRect.Contains(guiPos) ||
                   instance.actionPanelRect.Contains(guiPos);
        }

        private void InitStyles()
        {
            if (stylesReady) return;

            int fontSize = Mathf.RoundToInt(Screen.height * 0.022f);
            fontSize = Mathf.Clamp(fontSize, 16, 28);

            boxStyle = new GUIStyle(GUI.skin.box) { fontSize = fontSize };
            labelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = fontSize,
                richText = true,
                normal = { textColor = Color.white }
            };
            buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = fontSize,
                fontStyle = FontStyle.Bold
            };
            stylesReady = true;
        }

        private void OnGUI()
        {
            if (!PlatformHelper.UseMobileControls) return;

            InitStyles();

            var player = GameManager.Instance?.HumanPlayer;
            if (player == null) return;

            float scale = Screen.height / 1080f;
            float topH = 90f * scale;
            float bottomH = 130f * scale;
            float sideW = 200f * scale;

            topBarRect = new Rect(0, 0, Screen.width, topH);
            bottomBarRect = new Rect(0, Screen.height - bottomH, Screen.width, bottomH);
            actionPanelRect = new Rect(Screen.width - sideW, topH, sideW, Screen.height - topH - bottomH);

            DrawTopBar(player, topH);
            DrawSideActions(player, sideW, topH, bottomH);
            DrawBottomBar(player, bottomH);
        }

        private void DrawTopBar(Player player, float height)
        {
            GUI.Box(topBarRect, GUIContent.none, boxStyle);

            float pad = 12f;
            GUILayout.BeginArea(new Rect(pad, pad, Screen.width - pad * 2, height - pad * 2));
            GUILayout.Label("<b>EmpiresRTS Mobil</b>", labelStyle);

            GUILayout.BeginHorizontal();
            GUILayout.Label($"🍖{player.GetResource(ResourceType.Food)}", labelStyle, GUILayout.Width(Screen.width * 0.18f));
            GUILayout.Label($"🪵{player.GetResource(ResourceType.Wood)}", labelStyle, GUILayout.Width(Screen.width * 0.18f));
            GUILayout.Label($"🪨{player.GetResource(ResourceType.Stone)}", labelStyle, GUILayout.Width(Screen.width * 0.18f));
            GUILayout.Label($"🪙{player.GetResource(ResourceType.Gold)}", labelStyle, GUILayout.Width(Screen.width * 0.18f));
            GUILayout.Label($"👥{player.Population}/{player.PopulationCap}", labelStyle);
            GUILayout.EndHorizontal();
            GUILayout.EndArea();
        }

        private void DrawSideActions(Player player, float width, float topH, float bottomH)
        {
            GUI.Box(actionPanelRect, GUIContent.none, boxStyle);

            GUILayout.BeginArea(new Rect(Screen.width - width + 8, topH + 8, width - 16, Screen.height - topH - bottomH - 16));
            GUILayout.Label("<b>Insaat</b>", labelStyle);

            if (GUILayout.Button("Koylu Uret", buttonStyle, GUILayout.Height(52)))
                TrainVillager(player);

            if (GUILayout.Button("Ev", buttonStyle, GUILayout.Height(52)))
                StartBuild(BuildingType.House, player);

            if (GUILayout.Button("Kisla", buttonStyle, GUILayout.Height(52)))
                StartBuild(BuildingType.Barracks, player);

            if (GUILayout.Button("Oduncu", buttonStyle, GUILayout.Height(52)))
                StartBuild(BuildingType.LumberCamp, player);

            if (GUILayout.Button("Degirmen", buttonStyle, GUILayout.Height(52)))
                StartBuild(BuildingType.Mill, player);

            if (buildingPlacer != null && buildingPlacer.IsPlacing)
            {
                if (GUILayout.Button("Iptal", buttonStyle, GUILayout.Height(52)))
                    buildingPlacer.CancelPlacementPublic();
            }

            GUILayout.EndArea();
        }

        private void DrawBottomBar(Player player, float height)
        {
            GUI.Box(bottomBarRect, GUIContent.none, boxStyle);

            float btnW = (Screen.width - 40) / 4f;
            float y = Screen.height - height + 15f;

            if (GUI.Button(new Rect(10, y, btnW, height - 30), "Sec", buttonStyle))
                selectionManager?.ClearSelection();

            if (GUI.Button(new Rect(20 + btnW, y, btnW, height - 30), "Topla", buttonStyle))
                ShowHint("Koylu sec, kaynaga dokun");

            if (GUI.Button(new Rect(30 + btnW * 2, y, btnW, height - 30), "Hareket", buttonStyle))
                ShowHint("Birim sec, haritaya dokun");

            if (GUI.Button(new Rect(40 + btnW * 3, y, btnW, height - 30), "Insaat", buttonStyle))
                ShowHint("Sag panelden bina sec");
        }

        private void ShowHint(string msg)
        {
            Debug.Log($"[Mobil] {msg}");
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
