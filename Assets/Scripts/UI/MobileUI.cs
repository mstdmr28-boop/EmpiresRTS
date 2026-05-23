using System.Collections.Generic;

using UnityEngine;

using EmpiresRTS.Core;

using EmpiresRTS.Data;

using EmpiresRTS.Buildings;

using EmpiresRTS.Units;

using EmpiresRTS.Input;

using EmpiresRTS.Resources;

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

        private GUIStyle infoStyle;

        private GUIStyle tabStyle;

        private GUIStyle tabActiveStyle;

        private GUIStyle iconBtnStyle;

        private GUIStyle iconLabelStyle;

        private GUIStyle toastStyle;

        private GUIStyle titleStyle;

        private bool stylesReady;



        private Rect topBarRect;

        private Rect sidePanelRect;

        private Rect floatBtnRect;



        private enum PopupMode { None, TownCenter, Building, Worker }

        private PopupMode popupMode = PopupMode.None;

        private Building activeBuilding;

        private WorkerTab workerTab = WorkerTab.Gather;



        private ResourceType? pendingGather;

        private bool pendingFish;

        private BuildingType? pendingBuild;

        private readonly List<Villager> pendingWorkers = new List<Villager>();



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

        private BuildingPlacer GetBuildingPlacer()
        {
            if (buildingPlacer == null)
                buildingPlacer = FindObjectOfType<BuildingPlacer>();
            return buildingPlacer;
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



        public static void OpenTownCenterPopup(Building building) => OpenBuildingPopup(building);

        public static void OpenBuildingPopup(Building building)
        {
            if (instance == null || building == null) return;
            instance.activeBuilding = building;
            instance.popupMode = building.Data != null && building.Data.buildingType == BuildingType.TownCenter
                ? PopupMode.TownCenter
                : PopupMode.Building;
            instance.ClearPending();
        }



        public static void OpenWorkerPopup()

        {

            if (instance == null) return;

            instance.popupMode = PopupMode.Worker;

            instance.workerTab = WorkerTab.Gather;

        }



        public static void ClosePopup()

        {

            if (instance == null) return;

            instance.popupMode = PopupMode.None;

            instance.activeBuilding = null;

            instance.ClearPending();

            instance.GetBuildingPlacer()?.CancelPlacementPublic();

        }



        public static bool IsPopupOpen => instance != null && instance.popupMode != PopupMode.None;

        public static bool IsRallyPopupOpen =>
            instance != null && instance.activeBuilding != null &&
            instance.activeBuilding.GetComponent<BuildingRally>() != null &&
            (instance.popupMode == PopupMode.TownCenter || instance.popupMode == PopupMode.Building);

        public static bool TrySetRallyFromMapTap(Vector2 screenPos)
        {
            if (instance == null || instance.activeBuilding == null) return false;
            if (!IsRallyPopupOpen) return false;
            if (HasPendingMapAction) return false;

            var ray = UnityEngine.Camera.main.ScreenPointToRay(screenPos);
            foreach (var hit in Physics.RaycastAll(ray, 500f))
            {
                if (hit.collider == null) continue;
                if (hit.collider.GetComponentInParent<Units.Villager>() != null) return false;
                if (hit.collider.GetComponentInParent<Building>() != null) return false;
            }

            if (!MapInputHelper.TryGetGroundPoint(screenPos, out Vector3 point))
                return false;

            var rally = instance.activeBuilding.GetComponent<BuildingRally>();
            if (rally == null) return false;

            rally.SetRallyPoint(point);
            ShowToast("Flama yerlestirildi");
            return true;
        }

        public static bool HasPendingMapAction =>
            instance != null && (instance.pendingBuild.HasValue || instance.pendingGather.HasValue || instance.pendingFish ||
                                 (instance.GetBuildingPlacer() != null && instance.GetBuildingPlacer().IsPlacing));

        public static bool HandleMapTap(Vector2 screenPos)
        {
            if (instance == null) return false;

            var placer = instance.GetBuildingPlacer();
            if (placer != null && placer.IsPlacing)
            {
                if (placer.TryConfirmAt(screenPos))
                {
                    instance.AssignWorkersToBuilding(placer.LastPlaced);
                    instance.ClearPending();
                }
                return true;
            }

            if (instance.pendingBuild.HasValue && placer == null)
            {
                ShowToast("Insaat sistemi hazir degil");
                return true;
            }

            if (instance.pendingFish || instance.pendingGather.HasValue)
            {
                instance.TryGatherAt(screenPos);
                return true;
            }

            return false;
        }



        public static bool IsTouchOverUI(Vector2 screenPos)

        {

            if (instance == null || !PlatformHelper.UseMobileControls) return false;

            Vector2 g = ToGui(screenPos);

            if (instance.topBarRect.Contains(g)) return true;

            if (instance.floatBtnRect.Contains(g)) return true;

            if (instance.popupMode != PopupMode.None && instance.sidePanelRect.Contains(g)) return true;

            return false;

        }



        private static Vector2 ToGui(Vector2 screenPos) =>

            new Vector2(screenPos.x, Screen.height - screenPos.y);



        private void ClearPending()

        {

            pendingGather = null;

            pendingFish = false;

            pendingBuild = null;

            pendingWorkers.Clear();

            buildingPlacer?.CancelPlacementPublic();

        }



        private void CapturePendingWorkers()

        {

            pendingWorkers.Clear();

            if (selectionManager == null) return;

            foreach (var sel in selectionManager.Selected)

            {

                var v = sel.GetComponent<Villager>();

                if (v != null) pendingWorkers.Add(v);

            }

        }



        private void AssignWorkersToBuilding(Building built)

        {

            if (built == null) return;



            var assigned = false;

            foreach (var v in pendingWorkers)

            {

                if (v == null || !v.IsAlive) continue;

                v.BuildAt(built);

                assigned = true;

            }



            if (assigned) return;



            if (selectionManager != null)

            {

                foreach (var sel in selectionManager.Selected)

                {

                    var v = sel.GetComponent<Villager>();

                    if (v == null) continue;

                    v.BuildAt(built);

                    assigned = true;

                }

            }



            if (assigned) return;



            var player = GameManager.Instance?.HumanPlayer;

            if (player == null) return;



            Villager nearest = null;

            float nearestDist = float.MaxValue;

            foreach (var unit in GameManager.Instance.AllUnits)

            {

                if (unit is Villager v && unit.Owner == player && v.IsIdle)

                {

                    float d = Vector3.Distance(v.transform.position, built.transform.position);

                    if (d < nearestDist)

                    {

                        nearestDist = d;

                        nearest = v;

                    }

                }

            }

            nearest?.BuildAt(built);

        }



        private void TryGatherAt(Vector2 screenPos)

        {

            var ray = UnityEngine.Camera.main.ScreenPointToRay(screenPos);

            if (!Physics.Raycast(ray, out RaycastHit hit, 500f))

            {

                ShowToast("Kaynak bulunamadi");

                return;

            }



            var node = hit.collider.GetComponentInParent<ResourceNode>();

            var workers = GetActiveWorkers();



            foreach (var v in workers)

            {

                if (pendingFish)

                {

                    v.GatherFishAt(WaterZone.NearestLandFrom(hit.point, 3f));

                    ShowToast("Balik tutuyor");

                }

                else if (pendingGather.HasValue)

                {

                    if (node != null && node.Type == pendingGather.Value)

                    {

                        v.GatherFrom(node);

                        ShowToast(Villager.TaskNameForResource(node.Type));

                    }

                    else

                    {

                        var nearest = ResourceManager.Instance?.FindNearestNode(hit.point, pendingGather.Value, 80f);

                        if (nearest != null)

                        {

                            v.GatherFrom(nearest);

                            ShowToast(Villager.TaskNameForResource(pendingGather.Value));

                        }

                        else ShowToast("Yakin kaynak yok");

                    }

                }

            }

            ClearPending();

        }



        private List<Villager> GetActiveWorkers()

        {

            var list = new List<Villager>();

            if (pendingWorkers.Count > 0)

            {

                list.AddRange(pendingWorkers);

                return list;

            }

            if (selectionManager == null) return list;

            foreach (var sel in selectionManager.Selected)

            {

                var v = sel.GetComponent<Villager>();

                if (v != null) list.Add(v);

            }

            return list;

        }



        public void CycleIdleWorker()

        {

            var idle = GetIdleVillagers();

            if (idle.Count == 0) { ShowToast("Bosta isci yok"); return; }

            idleWorkerIndex = (idleWorkerIndex + 1) % idle.Count;

            selectionManager?.ClearSelection();

            selectionManager?.SelectUnit(idle[idleWorkerIndex].Selectable);

            OpenWorkerPopup();

            rtsCamera?.FocusOn(idle[idleWorkerIndex].transform.position);

        }



        public static List<Villager> GetIdleVillagers()

        {

            var list = new List<Villager>();

            var gm = GameManager.Instance;

            if (gm == null) return list;

            foreach (var unit in gm.AllUnits)

            {

                if (unit is Villager v && unit.Owner == gm.HumanPlayer && v.IsIdle)

                    list.Add(v);

            }

            return list;

        }



        private void InitStyles()

        {

            if (stylesReady) return;

            int fs = Mathf.Clamp(Mathf.RoundToInt(Screen.height * 0.022f), 14, 20);

            int infoFs = Mathf.Clamp(Mathf.RoundToInt(Screen.height * 0.030f), 18, 28);

            int iconFs = Mathf.Clamp(Mathf.RoundToInt(Screen.height * 0.018f), 12, 16);



            boxStyle = new GUIStyle(GUI.skin.box) { normal = { background = MakeTex(2, 2, new Color(0.07f, 0.09f, 0.14f, 0.96f)) } };

            labelStyle = new GUIStyle(GUI.skin.label) { fontSize = fs, richText = true, normal = { textColor = Color.white } };

            infoStyle = new GUIStyle(labelStyle) { fontSize = infoFs, wordWrap = true };

            titleStyle = new GUIStyle(infoStyle) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };

            tabStyle = new GUIStyle(GUI.skin.button) { fontSize = iconFs + 2, normal = { textColor = Color.white, background = MakeTex(2, 2, new Color(0.2f, 0.26f, 0.38f)) } };

            tabActiveStyle = new GUIStyle(tabStyle) { normal = { background = MakeTex(2, 2, new Color(0.35f, 0.48f, 0.72f)) } };

            iconBtnStyle = new GUIStyle(GUI.skin.button) { padding = new RectOffset(8, 8, 8, 8), normal = { background = MakeTex(2, 2, new Color(0.16f, 0.22f, 0.34f, 0.98f)) } };

            iconLabelStyle = new GUIStyle(labelStyle) { fontSize = iconFs, alignment = TextAnchor.UpperCenter, wordWrap = true };

            toastStyle = new GUIStyle(GUI.skin.box) { fontSize = fs, alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.yellow, background = MakeTex(2, 2, new Color(0, 0, 0, 0.82f)) } };

            stylesReady = true;

        }



        private static Texture2D MakeTex(int w, int h, Color c)

        {

            var t = new Texture2D(w, h);

            var p = new Color[w * h];

            for (int i = 0; i < p.Length; i++) p[i] = c;

            t.SetPixels(p);

            t.Apply();

            return t;

        }



        private void OnGUI()

        {

            if (!PlatformHelper.UseMobileControls) return;

            InitStyles();



            float sc = Screen.height / 1080f;

            float topH = 44f * sc;

            float btnSize = 76f * sc;



            topBarRect = new Rect(0, 0, Screen.width, topH);

            floatBtnRect = new Rect(Screen.width - btnSize - 14f, Screen.height - btnSize - 14f, btnSize, btnSize);



            DrawMinimalTopBar(topH);



            if (popupMode != PopupMode.None)

            {

                float pw = Mathf.Min(Screen.width * 0.52f, 460f * sc);

                float ph = Screen.height - topH - 20f;

                sidePanelRect = new Rect(10f, topH + 10f, pw, ph);

                DrawSidePanel(sc);

            }



            DrawFloatIdleButton();

            DrawMobileSelectionBox();

            if (pendingBuild.HasValue || pendingGather.HasValue || pendingFish || (buildingPlacer != null && buildingPlacer.IsPlacing))

            {

                string hint = pendingFish ? "Su/kaynak alanina dokun" :

                    pendingGather.HasValue ? "Kaynaga dokun" :

                    pendingBuild.HasValue ? "Insaat yeri sec" : "Haritaya dokun";

                float hintW = sidePanelRect.width > 0 ? sidePanelRect.width : Screen.width * 0.5f;

                float hintX = popupMode != PopupMode.None ? sidePanelRect.x : Screen.width * 0.25f;

                GUI.Box(new Rect(hintX, topH + 6f, hintW, 40f * sc), hint, toastStyle);

            }



            if (toastTimer > 0f)

            {

                float tx = popupMode != PopupMode.None ? sidePanelRect.xMax + 8f : Screen.width * 0.08f;

                float tw = popupMode != PopupMode.None ? Screen.width - tx - 12f : Screen.width * 0.84f;

                if (tw < 120f) { tx = Screen.width * 0.08f; tw = Screen.width * 0.84f; }

                GUI.Box(new Rect(tx, topH + 52f, tw, 44f * sc), toastMessage, toastStyle);

            }

        }



        private void DrawMinimalTopBar(float h)

        {

            GUI.Box(topBarRect, GUIContent.none, boxStyle);

            GUI.Label(new Rect(12, 8, Screen.width - 24, h - 8), "<b>EmpiresRTS</b>", labelStyle);

        }



        private void DrawFloatIdleButton()

        {

            if (GUI.Button(floatBtnRect, GUIContent.none, iconBtnStyle))

                CycleIdleWorker();



            float pad = floatBtnRect.width * 0.18f;

            GUI.DrawTexture(

                new Rect(floatBtnRect.x + pad, floatBtnRect.y + pad, floatBtnRect.width - pad * 2, floatBtnRect.height - pad * 2),

                ProceduralIconAtlas.Get(GameIcon.IdleCycle));

        }

        private void DrawMobileSelectionBox()
        {
            if (selectionManager == null)
                selectionManager = FindObjectOfType<SelectionManager>();
            if (selectionManager == null || !selectionManager.IsMobileBoxSelecting) return;

            var rect = selectionManager.MobileBoxRect;
            float y = Screen.height - rect.yMax;
            var guiRect = new Rect(rect.x, y, rect.width, rect.height);

            Color fill = new Color(0.2f, 0.85f, 0.35f, 0.12f);
            Color border = new Color(0.2f, 0.95f, 0.4f, 0.85f);

            var prev = GUI.color;
            GUI.color = fill;
            GUI.Box(guiRect, GUIContent.none);
            GUI.color = border;
            GUI.Box(new Rect(guiRect.x, guiRect.y, guiRect.width, 2f), GUIContent.none);
            GUI.Box(new Rect(guiRect.x, guiRect.yMax - 2f, guiRect.width, 2f), GUIContent.none);
            GUI.Box(new Rect(guiRect.x, guiRect.y, 2f, guiRect.height), GUIContent.none);
            GUI.Box(new Rect(guiRect.xMax - 2f, guiRect.y, 2f, guiRect.height), GUIContent.none);
            GUI.color = prev;
        }



        private void DrawSidePanel(float sc)

        {

            GUI.Box(sidePanelRect, GUIContent.none, boxStyle);



            float close = 36f * sc;

            if (GUI.Button(new Rect(sidePanelRect.xMax - close - 6, sidePanelRect.y + 6, close, close),

                    ProceduralIconAtlas.Get(GameIcon.Close), iconBtnStyle))

                ClosePopup();



            if (popupMode == PopupMode.TownCenter)

                DrawTownCenterPanel(sc);

            else if (popupMode == PopupMode.Building)

                DrawBuildingPanel(sc);

            else if (popupMode == PopupMode.Worker)

                DrawWorkerPanel(sc);

        }



        private void DrawTownCenterPanel(float sc)

        {

            var player = GameManager.Instance?.HumanPlayer;

            float x = sidePanelRect.x + 14;

            float y = sidePanelRect.y + 14;

            float w = sidePanelRect.width - 28;

            float lineH = 36f * sc;

            float iconSz = 28f * sc;



            GUI.Label(new Rect(x, y, w, lineH), "Merkez Binasi", titleStyle);

            y += lineH + 4;



            if (player != null)

            {

                GUI.Label(new Rect(x, y, w, lineH),

                    $"Nufus: <b>{player.Population}</b> / <b>{player.PopulationCap}</b>", infoStyle);

                y += lineH;

                GUI.Label(new Rect(x, y, w, lineH),

                    $"Cag: <b>{BuildingUnlocks.AgeDisplayName(player.CurrentAge)}</b>", infoStyle);

                y += lineH + 10;



                DrawInfoResRow(ref y, x, w, lineH, iconSz, GameIcon.Food, "Yiyecek", player.GetResource(ResourceType.Food));

                DrawInfoResRow(ref y, x, w, lineH, iconSz, GameIcon.Wood, "Odun", player.GetResource(ResourceType.Wood));

                DrawInfoResRow(ref y, x, w, lineH, iconSz, GameIcon.Stone, "Tas", player.GetResource(ResourceType.Stone));

                DrawInfoResRow(ref y, x, w, lineH, iconSz, GameIcon.Gold, "Altin", player.GetResource(ResourceType.Gold));

                y += 12;

            }

            if (activeBuilding != null)
            {
                DrawProductionQueue(ref y, x, w, lineH, sc);
            }

            GUI.Label(new Rect(x, y, w, lineH * 0.85f),
                "<size=13><i>Haritaya dokun → flama yerlestir</i></size>", infoStyle);
            y += lineH * 0.7f;



            if (DrawMenuIcon(new Rect(x, y, w, 80f * sc), GameIcon.Worker, "Koylu Uret", sc))

                TrainVillager(player);

            y += 88f * sc;



            if (player != null && player.CurrentAge < AgeType.Imperial)

            {

                var next = BuildingUnlocks.GetNextAge(player.CurrentAge);

                if (DrawMenuIcon(new Rect(x, y, w, 80f * sc), GameIcon.AgeUp, "Cag: " + BuildingUnlocks.AgeDisplayName(next), sc))

                    TryAdvanceAge(player);

            }

        }



        private void DrawBuildingPanel(float sc)
        {
            if (activeBuilding == null || activeBuilding.Data == null) return;

            var player = GameManager.Instance?.HumanPlayer;
            var d = activeBuilding.Data;
            float x = sidePanelRect.x + 14;
            float y = sidePanelRect.y + 14;
            float w = sidePanelRect.width - 28;
            float lineH = 36f * sc;
            float iconSz = 28f * sc;

            GUI.DrawTexture(new Rect(x, y + 4, iconSz, iconSz),
                ProceduralIconAtlas.Get(BuildingPopupHelper.GetBuildingIcon(d.buildingType)));
            GUI.Label(new Rect(x + iconSz + 10, y, w - iconSz - 10, lineH),
                BuildingPopupHelper.GetBuildingTitle(d.buildingType), titleStyle);
            y += lineH + 4;

            int hp = activeBuilding.IsConstructed ? d.maxHealth : Mathf.RoundToInt(d.maxHealth * activeBuilding.BuildProgressRatio);
            GUI.Label(new Rect(x, y, w, lineH), $"Can: <b>{hp}</b> / {d.maxHealth}", infoStyle);
            y += lineH;

            string info = BuildingPopupHelper.GetBuildingInfo(activeBuilding);
            if (!string.IsNullOrEmpty(info))
            {
                GUI.Label(new Rect(x, y, w, lineH), info, infoStyle);
                y += lineH + 6;
            }

            DrawProductionQueue(ref y, x, w, lineH, sc);

            if (activeBuilding.GetComponent<BuildingRally>() != null && activeBuilding.IsConstructed)
            {
                GUI.Label(new Rect(x, y, w, lineH * 0.85f),
                    "<size=13><i>Haritaya dokun → flama yerlestir</i></size>", infoStyle);
                y += lineH * 0.7f;
            }

            if (player != null && d.canTrainUnits && activeBuilding.IsConstructed && d.trainableUnits != null)
            {
                y += 8;
                GUI.Label(new Rect(x, y, w, lineH * 0.9f), "Uretim", infoStyle);
                y += lineH;

                foreach (var unitType in d.trainableUnits)
                {
                    var unitData = UnitFactory.GetUnitData(unitType);
                    if (unitData == null) continue;

                    string label = BuildingPopupHelper.GetUnitDisplayName(unitType);
                    if (player.CurrentAge < unitData.requiredAge)
                        label += " (" + BuildingUnlocks.AgeDisplayName(unitData.requiredAge) + ")";

                    if (DrawMenuIcon(new Rect(x, y, w, 72f * sc),
                            BuildingPopupHelper.GetUnitIcon(unitType), label, sc))
                    {
                        BuildingPopupHelper.TryTrainUnit(activeBuilding, player, unitType);
                    }
                    y += 80f * sc;
                }
            }
        }

        private void DrawProductionQueue(ref float y, float x, float w, float lineH, float sc)
        {
            if (activeBuilding == null) return;
            var queue = activeBuilding.Queue;
            if (!queue.IsProducing && queue.QueueCount <= 0) return;

            GUI.Label(new Rect(x, y, w, lineH),
                $"Uretim kuyrugu: <b>{queue.TotalCount}/{ProductionQueue.MaxSize}</b>", infoStyle);
            y += lineH;

            if (queue.IsProducing)
            {
                var bg = new Rect(x, y + 6, w, 14f * sc);
                GUI.Box(bg, GUIContent.none);
                var fill = new Rect(x + 2, y + 8, (w - 4) * queue.Progress, 10f * sc);
                GUI.Box(fill, GUIContent.none);
                y += 22f * sc;
            }
        }



        private void DrawInfoResRow(ref float y, float x, float w, float lineH, float iconSz, GameIcon icon, string name, int val)

        {

            GUI.DrawTexture(new Rect(x, y + 4, iconSz, iconSz), ProceduralIconAtlas.Get(icon));

            GUI.Label(new Rect(x + iconSz + 10, y, w - iconSz - 10, lineH), $"{name}: <b>{val}</b>", infoStyle);

            y += lineH;

        }



        private void DrawWorkerPanel(float sc)

        {

            float x = sidePanelRect.x + 14;

            float y = sidePanelRect.y + 14;

            float w = sidePanelRect.width - 28;

            float tabH = 42f * sc;

            float tabW = w / 3f;



            GUI.Label(new Rect(x, y, w, 32f * sc), "Isci Gorevleri", titleStyle);

            y += 36f * sc;



            if (GUI.Button(new Rect(x, y, tabW - 2, tabH), "Topla", workerTab == WorkerTab.Gather ? tabActiveStyle : tabStyle))

                workerTab = WorkerTab.Gather;

            if (GUI.Button(new Rect(x + tabW, y, tabW - 2, tabH), "Ekonomi", workerTab == WorkerTab.Economy ? tabActiveStyle : tabStyle))

                workerTab = WorkerTab.Economy;

            if (GUI.Button(new Rect(x + tabW * 2, y, tabW - 2, tabH), "Savunma", workerTab == WorkerTab.Military ? tabActiveStyle : tabStyle))

                workerTab = WorkerTab.Military;

            y += tabH + 10;



            var entries = WorkerMenuConfig.GetEntries(workerTab);

            int cols = 3;

            float cell = (w - 8) / cols;

            float cellH = cell * 1.4f;



            for (int i = 0; i < entries.Length; i++)

            {

                int col = i % cols;

                int row = i / cols;

                var e = entries[i];

                var rect = new Rect(x + col * cell, y + row * cellH, cell - 4, cellH - 4);

                if (DrawMenuIcon(rect, e.Icon, e.Label, sc))

                    OnWorkerMenuPick(e);

            }

        }



        private bool DrawMenuIcon(Rect rect, GameIcon icon, string label, float sc = 1f)

        {

            bool clicked = GUI.Button(rect, GUIContent.none, iconBtnStyle);

            float labelH = 38f * sc;

            float isize = Mathf.Min(rect.width * 0.52f, rect.height - labelH - 8f);

            float ix = rect.x + (rect.width - isize) * 0.5f;

            float iy = rect.y + 6f;

            GUI.DrawTexture(new Rect(ix, iy, isize, isize), ProceduralIconAtlas.Get(icon));

            GUI.Label(new Rect(rect.x + 2, iy + isize + 2, rect.width - 4, labelH), label, iconLabelStyle);

            return clicked;

        }



        private void OnWorkerMenuPick(WorkerMenuEntry e)

        {

            var player = GameManager.Instance?.HumanPlayer;

            if (player == null) return;



            CapturePendingWorkers();



            if (e.GatherType.HasValue)

            {

                pendingGather = e.GatherType;

                pendingFish = false;

                pendingBuild = null;

                ShowToast(e.Label + " — kaynaga dokun");

                return;

            }



            if (e.IsFish)

            {

                pendingFish = true;

                pendingGather = null;

                pendingBuild = null;

                ShowToast("Balik — su kenarina dokun");

                return;

            }



            if (e.BuildType.HasValue)

            {

                var type = e.BuildType.Value;

                var data = BuildingFactory.GetBuildingData(type);

                if (!player.CanAfford(data.GetCosts()))
                {
                    var msg = ResourceHelper.GetShortageMessage(player, data.GetCosts());
                    ShowToast(msg ?? "Yeterli kaynak yok!");
                    return;
                }

                pendingBuild = type;

                pendingGather = null;

                pendingFish = false;

                GetBuildingPlacer()?.StartPlacement(data, player);

                ShowToast(e.Label + " — haritaya dokun");

            }

        }



        private void TrainVillager(Player player)

        {

            if (player == null || activeBuilding == null) return;

            var data = UnitFactory.GetUnitData(UnitType.Villager);

            if (data == null) return;

            if (!activeBuilding.Queue.CanEnqueue)
            {
                ShowToast($"Kuyruk dolu ({ProductionQueue.MaxSize}/{ProductionQueue.MaxSize})");
                return;
            }

            if (player.Population + activeBuilding.Queue.TotalCount >= player.PopulationCap)
            {
                ShowToast($"Nufus dolu ({player.Population}/{player.PopulationCap})");
                return;
            }

            if (!player.CanAfford(data.GetCosts()))
            {
                ShowToast(ResourceHelper.GetShortageMessage(player, data.GetCosts()));
                return;
            }

            if (activeBuilding.TryQueueUnit(data))
            {
                int n = activeBuilding.Queue.TotalCount;
                ShowToast($"Koylu uretiliyor ({n}/{ProductionQueue.MaxSize}) — ~{(int)data.trainTime}sn");
            }
            else
            {
                ShowToast("Uretim baslatilamadi");
            }

        }



        private void TryAdvanceAge(Player player)

        {

            if (activeBuilding == null || player == null) return;

            var ageAdv = activeBuilding.GetComponent<AgeAdvancement>();

            if (ageAdv != null && ageAdv.TryAdvanceAge(player, GameManager.Instance?.Database))

            {

                ShowToast("Cag arastirmasi basladi");

                return;
            }

            var db = GameManager.Instance?.Database;
            AgeType nextAge = player.CurrentAge switch
            {
                AgeType.Dark => AgeType.Feudal,
                AgeType.Feudal => AgeType.Castle,
                AgeType.Castle => AgeType.Imperial,
                _ => AgeType.Imperial
            };
            var tech = db != null ? db.GetTechForAge(nextAge) : null;
            if (tech == null) tech = GameDatabase.CreateFallbackTech(nextAge);
            if (tech != null && !player.CanAfford(tech.GetCosts()))
                ShowToast(ResourceHelper.GetShortageMessage(player, tech.GetCosts()));
            else
                ShowToast("Cag arastirmasi baslatilamadi");

        }

    }

}


