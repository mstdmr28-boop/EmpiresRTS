using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Data;
using EmpiresRTS.Buildings;
using EmpiresRTS.Units;
using EmpiresRTS.Input;

namespace EmpiresRTS.UI
{
    public class MobileUI : MonoBehaviour
    {
        private static MobileUI instance;

        private BuildingPlacer buildingPlacer;
        private SelectionManager selectionManager;
        private GUIStyle boxStyle;
        private GUIStyle labelStyle;
        private GUIStyle buttonStyle;
        private GUIStyle toastStyle;
        private bool stylesReady;

        private Rect topBarRect;
        private Rect bottomBarRect;
        private Rect actionPanelRect;

        private string toastMessage = "";
        private float toastTimer;

        private void Awake()
        {
            instance = this;
        }

        private void Start()
        {
            buildingPlacer = FindObjectOfType<BuildingPlacer>();
            selectionManager = FindObjectOfType<SelectionManager>();
            ShowToast("EmpiresRTS yuklendi! Koylune dokun, sonra agaca git.");
        }

        private void Update()
        {
            if (toastTimer > 0f) toastTimer -= Time.deltaTime;
        }

        private void OnDestroy()
        {
            if (instance == this) instance = null;
        }

        public static void ShowToast(string msg)
        {
            if (instance == null) return;
            instance.toastMessage = msg;
            instance.toastTimer = 4f;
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

            int fontSize = Mathf.Clamp(Mathf.RoundToInt(Screen.height * 0.028f), 18, 32);

            boxStyle = new GUIStyle(GUI.skin.box)
            {
                fontSize = fontSize,
                normal = { background = MakeTex(2, 2, new Color(0.1f, 0.12f, 0.18f, 0.92f)) }
            };
            labelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = fontSize,
                richText = true,
                normal = { textColor = Color.white }
            };
            buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = fontSize,
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white, background = MakeTex(2, 2, new Color(0.25f, 0.35f, 0.55f)) }
            };
            toastStyle = new GUIStyle(GUI.skin.box)
            {
                fontSize = fontSize,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = Color.yellow, background = MakeTex(2, 2, new Color(0, 0, 0, 0.75f)) }
            };
            stylesReady = true;
        }

        private static Texture2D MakeTex(int w, int h, Color col)
        {
            var pix = new Color[w * h];
            for (int i = 0; i < pix.Length; i++) pix[i] = col;
            var tex = new Texture2D(w, h);
            tex.SetPixels(pix);
            tex.Apply();
            return tex;
        }

        private void OnGUI()
        {
            if (!PlatformHelper.UseMobileControls) return;

            InitStyles();

            float scale = Screen.height / 1080f;
            float topH = 100f * scale;
            float bottomH = 140f * scale;
            float sideW = Mathf.Min(220f * scale, Screen.width * 0.35f);

            topBarRect = new Rect(0, 0, Screen.width, topH);
            bottomBarRect = new Rect(0, Screen.height - bottomH, Screen.width, bottomH);
            actionPanelRect = new Rect(0, topH, sideW, Screen.height - topH - bottomH);

            var player = GameManager.Instance?.HumanPlayer;
            DrawTopBar(player, topH);
            DrawSideActions(player);
            DrawBottomBar(bottomH);

            if (toastTimer > 0f)
            {
                GUI.Box(new Rect(Screen.width * 0.1f, topH + 10, Screen.width * 0.8f, 50f * scale), toastMessage, toastStyle);
            }
        }

        private void DrawTopBar(Player player, float height)
        {
            GUI.Box(topBarRect, GUIContent.none, boxStyle);
            GUILayout.BeginArea(new Rect(10, 8, Screen.width - 20, height - 16));
            GUILayout.Label("<b>EmpiresRTS</b>  <size=14>Age of Empires tarzi RTS</size>", labelStyle);
            if (player != null)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label($"Yiyecek: {player.GetResource(ResourceType.Food)}", labelStyle, GUILayout.Width(Screen.width * 0.22f));
                GUILayout.Label($"Odun: {player.GetResource(ResourceType.Wood)}", labelStyle, GUILayout.Width(Screen.width * 0.22f));
                GUILayout.Label($"Tas: {player.GetResource(ResourceType.Stone)}", labelStyle, GUILayout.Width(Screen.width * 0.22f));
                GUILayout.Label($"Altin: {player.GetResource(ResourceType.Gold)}", labelStyle);
                GUILayout.EndHorizontal();
            }
            GUILayout.EndArea();
        }

        private void DrawSideActions(Player player)
        {
            GUI.Box(actionPanelRect, GUIContent.none, boxStyle);
            if (player == null) return;

            float topH = actionPanelRect.y;
            GUILayout.BeginArea(new Rect(8, topH + 8, actionPanelRect.width - 16, actionPanelRect.height - 16));
            GUILayout.Label("<b>Menu</b>", labelStyle);

            if (GUILayout.Button("Koylu Uret", buttonStyle, GUILayout.Height(56)))
            {
                TrainVillager(player);
                ShowToast("Koylu uretiliyor...");
            }

            if (GUILayout.Button("Ev", buttonStyle, GUILayout.Height(56)))
                StartBuild(BuildingType.House, player, "Ev secildi, haritaya dokun");

            if (GUILayout.Button("Kisla", buttonStyle, GUILayout.Height(56)))
                StartBuild(BuildingType.Barracks, player, "Kisla secildi, haritaya dokun");

            if (GUILayout.Button("Oduncu Kampi", buttonStyle, GUILayout.Height(56)))
                StartBuild(BuildingType.LumberCamp, player, "Oduncu kampi secildi");

            if (GUILayout.Button("Degirmen", buttonStyle, GUILayout.Height(56)))
                StartBuild(BuildingType.Mill, player, "Degirmen secildi");

            if (buildingPlacer != null && buildingPlacer.IsPlacing)
            {
                if (GUILayout.Button("IPTAL", buttonStyle, GUILayout.Height(56)))
                    buildingPlacer.CancelPlacementPublic();
            }

            GUILayout.EndArea();
        }

        private void DrawBottomBar(float height)
        {
            GUI.Box(bottomBarRect, GUIContent.none, boxStyle);

            float btnW = (Screen.width - 50) / 4f;
            float y = Screen.height - height + 12f;
            float btnH = height - 24f;

            if (GUI.Button(new Rect(10, y, btnW, btnH), "Sec", buttonStyle))
            {
                selectionManager?.ClearSelection();
                ShowToast("Birime dokunarak sec");
            }

            if (GUI.Button(new Rect(20 + btnW, y, btnW, btnH), "Topla", buttonStyle))
                ShowToast("Koylu sec -> agac/bush/madene dokun");

            if (GUI.Button(new Rect(30 + btnW * 2, y, btnW, btnH), "Git", buttonStyle))
                ShowToast("Birim sec -> haritaya dokun");

            if (GUI.Button(new Rect(40 + btnW * 3, y, btnW, btnH), "Insaat", buttonStyle))
                ShowToast("Soldan bina sec, haritaya dokun");
        }

        private void TrainVillager(Player player)
        {
            foreach (var building in GameManager.Instance.AllBuildings)
            {
                if (building.Owner == player && building.Data.buildingType == BuildingType.TownCenter)
                {
                    var data = UnitFactory.GetUnitData(UnitType.Villager);
                    if (building.TryQueueUnit(data))
                        ShowToast("Koylu uretim kuyrugunda!");
                    else
                        ShowToast("Yeterli kaynak yok!");
                    return;
                }
            }
        }

        private void StartBuild(BuildingType type, Player player, string msg)
        {
            var data = BuildingFactory.GetBuildingData(type);
            if (data == null || buildingPlacer == null) return;

            if (!player.CanAfford(data.GetCosts()))
            {
                ShowToast("Yeterli kaynak yok!");
                return;
            }

            buildingPlacer.StartPlacement(data, player);
            ShowToast(msg);
        }
    }
}
