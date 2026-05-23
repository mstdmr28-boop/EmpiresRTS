using System.Collections.Generic;
using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Data;
using EmpiresRTS.Buildings;
using EmpiresRTS.Units;
using EmpiresRTS.Input;
using EmpiresRTS.Camera;

namespace EmpiresRTS.UI
{
    public class MobileUI : MonoBehaviour
    {
        private static MobileUI instance;

        private BuildingPlacer buildingPlacer;
        private SelectionManager selectionManager;
        private RTSCamera rtsCamera;

        private GUIStyle boxStyle;
        private GUIStyle labelStyle;
        private GUIStyle buttonStyle;
        private GUIStyle iconButtonStyle;
        private GUIStyle toastStyle;
        private GUIStyle popupTitleStyle;
        private bool stylesReady;

        private Rect topBarRect;
        private Rect bottomBarRect;
        private Rect popupRect;
        private readonly List<Rect> popupButtonRects = new List<Rect>();

        private enum PopupMode { None, TownCenter, BuildMenu }
        private PopupMode popupMode = PopupMode.None;
        private Building activeBuilding;

        private string toastMessage = "";
        private float toastTimer;
        private int idleWorkerIndex;

        private void Awake() => instance = this;

        private void Start()
        {
            buildingPlacer = FindObjectOfType<BuildingPlacer>();
            selectionManager = FindObjectOfType<SelectionManager>();
            rtsCamera = FindObjectOfType<RTSCamera>();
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

        public static void OpenTownCenterPopup(Building building)
        {
            if (instance == null || building == null) return;
            instance.activeBuilding = building;
            instance.popupMode = PopupMode.TownCenter;
        }

        public static void ClosePopup()
        {
            if (instance == null) return;
            instance.popupMode = PopupMode.None;
            instance.activeBuilding = null;
        }

        public static bool IsPopupOpen => instance != null && instance.popupMode != PopupMode.None;

        public static bool IsTouchOverUI(Vector2 screenPos)
        {
            if (instance == null || !PlatformHelper.UseMobileControls) return false;

            Vector2 guiPos = new Vector2(screenPos.x, Screen.height - screenPos.y);
            if (instance.topBarRect.Contains(guiPos) || instance.bottomBarRect.Contains(guiPos))
                return true;

            if (instance.popupMode != PopupMode.None && instance.popupRect.Contains(guiPos))
                return true;

            return false;
        }

        public void CycleIdleWorker()
        {
            var idle = GetIdleVillagers();
            if (idle.Count == 0)
            {
                ShowToast("Bosta isci yok");
                return;
            }

            idleWorkerIndex = (idleWorkerIndex + 1) % idle.Count;
            var villager = idle[idleWorkerIndex];
            selectionManager?.ClearSelection();
            selectionManager?.SelectUnit(villager.Selectable);
            rtsCamera?.FocusOn(villager.transform.position);
            ShowToast($"Isci secildi ({idleWorkerIndex + 1}/{idle.Count})");
        }

        public static List<Villager> GetIdleVillagers()
        {
            var list = new List<Villager>();
            var gm = GameManager.Instance;
            if (gm == null) return list;

            foreach (var unit in gm.AllUnits)
            {
                if (unit == null || unit.Owner != gm.HumanPlayer) continue;
                if (unit is Villager v && v.IsIdle)
                    list.Add(v);
            }
            return list;
        }

        private void InitStyles()
        {
            if (stylesReady) return;

            int fontSize = Mathf.Clamp(Mathf.RoundToInt(Screen.height * 0.028f), 18, 32);

            boxStyle = new GUIStyle(GUI.skin.box)
            {
                fontSize = fontSize,
                normal = { background = MakeTex(2, 2, new Color(0.08f, 0.1f, 0.16f, 0.94f)) }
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
                normal = { textColor = Color.white, background = MakeTex(2, 2, new Color(0.22f, 0.32f, 0.52f)) }
            };
            iconButtonStyle = new GUIStyle(GUI.skin.button)
            {
                padding = new RectOffset(4, 4, 4, 4),
                normal = { background = MakeTex(2, 2, new Color(0.18f, 0.24f, 0.38f, 0.95f)) }
            };
            toastStyle = new GUIStyle(GUI.skin.box)
            {
                fontSize = fontSize,
                alignment = TextAnchor.MiddleCenter,
                normal = { textColor = Color.yellow, background = MakeTex(2, 2, new Color(0, 0, 0, 0.78f)) }
            };
            popupTitleStyle = new GUIStyle(labelStyle)
            {
                fontSize = fontSize + 4,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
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
            float topH = 90f * scale;
            float bottomH = 120f * scale;

            topBarRect = new Rect(0, 0, Screen.width, topH);
            bottomBarRect = new Rect(0, Screen.height - bottomH, Screen.width, bottomH);

            var player = GameManager.Instance?.HumanPlayer;
            DrawTopBar(player, topH);
            DrawBottomIconBar(bottomH);

            if (popupMode != PopupMode.None)
            {
                float pw = Mathf.Min(340f * scale, Screen.width * 0.45f);
                float ph = Mathf.Min(420f * scale, Screen.height * 0.55f);
                popupRect = new Rect(Screen.width - pw - 12f, topH + 12f, pw, ph);
                DrawPopup(player, scale);
            }

            if (toastTimer > 0f)
                GUI.Box(new Rect(Screen.width * 0.1f, topH + 8, Screen.width * 0.8f, 48f * scale), toastMessage, toastStyle);
        }

        private void DrawTopBar(Player player, float height)
        {
            GUI.Box(topBarRect, GUIContent.none, boxStyle);
            GUILayout.BeginArea(new Rect(10, 6, Screen.width - 20, height - 12));
            GUILayout.Label("<b>EmpiresRTS</b>  <size=14>" + (player != null ? BuildingUnlocks.AgeDisplayName(player.CurrentAge) : "") + "</size>", labelStyle);
            if (player != null)
            {
                GUILayout.BeginHorizontal();
                DrawResourceChip(GameIcon.Food, player.GetResource(ResourceType.Food));
                DrawResourceChip(GameIcon.Wood, player.GetResource(ResourceType.Wood));
                DrawResourceChip(GameIcon.Stone, player.GetResource(ResourceType.Stone));
                DrawResourceChip(GameIcon.Gold, player.GetResource(ResourceType.Gold));
                GUILayout.EndHorizontal();
            }
            GUILayout.EndArea();
        }

        private void DrawResourceChip(GameIcon icon, int amount)
        {
            float w = Screen.width * 0.22f;
            Rect r = GUILayoutUtility.GetRect(w, 28);
            float isize = 22f;
            GUI.DrawTexture(new Rect(r.x, r.y + 2, isize, isize), ProceduralIconAtlas.Get(icon));
            GUI.Label(new Rect(r.x + isize + 4, r.y, w - isize - 4, 28), amount.ToString(), labelStyle);
        }

        private void DrawBottomIconBar(float height)
        {
            GUI.Box(bottomBarRect, GUIContent.none, boxStyle);
            float btn = height - 20f;
            float y = Screen.height - height + 10f;
            float gap = 12f;
            float totalW = btn * 5 + gap * 4;
            float x = (Screen.width - totalW) * 0.5f;

            if (DrawIconButton(new Rect(x, y, btn, btn), GameIcon.IdleCycle, "Isci"))
                CycleIdleWorker();
            x += btn + gap;

            if (DrawIconButton(new Rect(x, y, btn, btn), GameIcon.Build, "Insaat"))
            {
                popupMode = PopupMode.BuildMenu;
                activeBuilding = null;
            }
            x += btn + gap;

            if (DrawIconButton(new Rect(x, y, btn, btn), GameIcon.Move, "Git"))
            {
                ShowToast("Birim sec -> haritaya dokun");
                selectionManager?.ClearSelection();
            }
            x += btn + gap;

            if (DrawIconButton(new Rect(x, y, btn, btn), GameIcon.Worker, "Sec"))
                ShowToast("Birime dokunarak sec");
            x += btn + gap;

            if (GUI.Button(new Rect(x, y, btn, btn), "+", buttonStyle))
                rtsCamera?.ZoomPinch(-80f);
        }

        private bool DrawIconButton(Rect rect, GameIcon icon, string tooltip)
        {
            bool clicked = GUI.Button(rect, GUIContent.none, iconButtonStyle);
            float pad = rect.width * 0.15f;
            GUI.DrawTexture(new Rect(rect.x + pad, rect.y + pad, rect.width - pad * 2, rect.height - pad * 2),
                ProceduralIconAtlas.Get(icon));
            GUI.Label(new Rect(rect.x, rect.yMax - 18, rect.width, 16), tooltip, new GUIStyle(labelStyle)
            {
                fontSize = Mathf.RoundToInt(Screen.height * 0.018f),
                alignment = TextAnchor.MiddleCenter
            });
            return clicked;
        }

        private void DrawPopup(Player player, float scale)
        {
            popupButtonRects.Clear();
            GUI.Box(popupRect, GUIContent.none, boxStyle);

            float closeSize = 36f * scale;
            if (GUI.Button(new Rect(popupRect.xMax - closeSize - 6, popupRect.y + 6, closeSize, closeSize),
                    ProceduralIconAtlas.Get(GameIcon.Close), iconButtonStyle))
                ClosePopup();

            GUILayout.BeginArea(new Rect(popupRect.x + 10, popupRect.y + 10, popupRect.width - 20, popupRect.height - 20));

            if (popupMode == PopupMode.TownCenter)
                DrawTownCenterPopup(player, scale);
            else if (popupMode == PopupMode.BuildMenu)
                DrawBuildMenuPopup(player, scale);

            GUILayout.EndArea();
        }

        private void DrawTownCenterPopup(Player player, float scale)
        {
            GUILayout.Label("Merkez Binasi", popupTitleStyle);
            GUILayout.Space(8);

            if (DrawPopupIconRow(GameIcon.Worker, "Koylu Uret (50 Yiyecek)", scale))
                TrainVillager(player);

            var nextAge = player != null ? BuildingUnlocks.GetNextAge(player.CurrentAge) : AgeType.Imperial;
            string ageLabel = player != null && player.CurrentAge >= AgeType.Imperial
                ? "Maksimum Cag"
                : $"Cag Atla -> {BuildingUnlocks.AgeDisplayName(nextAge)}";

            if (player != null && player.CurrentAge < AgeType.Imperial)
            {
                if (DrawPopupIconRow(GameIcon.AgeUp, ageLabel, scale))
                    TryAdvanceAge(player);
            }

            if (activeBuilding != null && activeBuilding.Queue != null)
            {
                GUILayout.Space(8);
                GUILayout.Label($"Uretim kuyrugu: {activeBuilding.Queue.QueueCount}", labelStyle);
            }
        }

        private void DrawBuildMenuPopup(Player player, float scale)
        {
            if (player == null) return;

            GUILayout.Label("Insaat Menusu", popupTitleStyle);
            GUILayout.Label($"<size=14>{BuildingUnlocks.AgeDisplayName(player.CurrentAge)} binalari</size>", labelStyle);
            GUILayout.Space(6);

            var available = BuildingUnlocks.GetAvailableBuildings(player.CurrentAge);
            int cols = 2;
            float btnH = 72f * scale;
            for (int i = 0; i < available.Count; i++)
            {
                var type = available[i];
                if (i % cols == 0) GUILayout.BeginHorizontal();

                var icon = ProceduralIconAtlas.IconForBuilding(type);
                string name = BuildingUnlocks.GetDisplayName(type);
                if (DrawPopupIconRow(icon, name, scale, btnH))
                    StartBuild(type, player);

                if (i % cols == cols - 1 || i == available.Count - 1)
                    GUILayout.EndHorizontal();
            }

            if (buildingPlacer != null && buildingPlacer.IsPlacing)
            {
                GUILayout.Space(8);
                if (GUILayout.Button("Insaati Iptal", buttonStyle, GUILayout.Height(48f * scale)))
                    buildingPlacer.CancelPlacementPublic();
            }
        }

        private bool DrawPopupIconRow(GameIcon icon, string label, float scale, float height = 0f)
        {
            if (height <= 0f) height = 64f * scale;
            Rect row = GUILayoutUtility.GetRect(popupRect.width - 40, height);
            popupButtonRects.Add(row);

            bool clicked = GUI.Button(row, GUIContent.none, iconButtonStyle);
            float isize = height * 0.55f;
            GUI.DrawTexture(new Rect(row.x + 8, row.y + (row.height - isize) * 0.5f, isize, isize),
                ProceduralIconAtlas.Get(icon));
            GUI.Label(new Rect(row.x + isize + 16, row.y, row.width - isize - 24, row.height), label, labelStyle);
            return clicked;
        }

        private void TrainVillager(Player player)
        {
            if (player == null || activeBuilding == null) return;
            var data = UnitFactory.GetUnitData(UnitType.Villager);
            if (activeBuilding.TryQueueUnit(data))
                ShowToast("Koylu uretim kuyrugunda!");
            else
                ShowToast("Yeterli kaynak veya nufus yok!");
        }

        private void TryAdvanceAge(Player player)
        {
            if (activeBuilding == null) return;
            var ageAdv = activeBuilding.GetComponent<AgeAdvancement>();
            if (ageAdv == null)
            {
                ShowToast("Cag atlama hazir degil");
                return;
            }

            var db = GameManager.Instance?.Database;
            if (ageAdv.TryAdvanceAge(player, db))
            {
                ShowToast("Cag arastirmasi basladi!");
                ClosePopup();
            }
            else
                ShowToast("Yeterli kaynak yok veya arastirma devam ediyor");
        }

        private void StartBuild(BuildingType type, Player player)
        {
            var data = BuildingFactory.GetBuildingData(type);
            if (data == null || buildingPlacer == null) return;

            if (!BuildingUnlocks.IsUnlocked(type, player.CurrentAge))
            {
                ShowToast("Bu bina henuz acilmadi!");
                return;
            }

            if (!player.CanAfford(data.GetCosts()))
            {
                ShowToast("Yeterli kaynak yok!");
                return;
            }

            buildingPlacer.StartPlacement(data, player);
            ShowToast($"{BuildingUnlocks.GetDisplayName(type)} secildi — haritaya dokun");
            ClosePopup();
        }
    }
}
