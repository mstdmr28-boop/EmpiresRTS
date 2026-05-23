using System.Collections;
using UnityEngine;
using EmpiresRTS.Data;
using EmpiresRTS.Units;
using EmpiresRTS.Buildings;
using EmpiresRTS.Resources;
using EmpiresRTS.Camera;
using EmpiresRTS.Input;
using EmpiresRTS.UI;

namespace EmpiresRTS.Core
{
  /// <summary>
  /// Tek giris noktasi - sahne ve BootManager buradan baslar.
  /// </summary>
  public class GameBootstrap : MonoBehaviour
  {
    private static bool isStarting;

    [SerializeField] private int aiOpponentCount = 1;
    [SerializeField] private int startingVillagers = 3;
    [SerializeField] private Vector3 playerSpawn = new Vector3(-126f, 0, -126f);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoStart()
    {
      if (isStarting) return;
      if (FindObjectOfType<GameBootstrap>() != null) return;

      var go = new GameObject("GameBootstrap");
      go.AddComponent<GameBootstrap>();
    }

    private void Awake()
    {
      if (isStarting)
      {
        Destroy(gameObject);
        return;
      }
      isStarting = true;
      DontDestroyOnLoad(gameObject);

      BootManager.EnsureBootUI();
      StartCoroutine(InitializeGameRoutine());
    }

    private IEnumerator InitializeGameRoutine()
    {
      BootManager.SetStatus("EmpiresRTS\nYukleniyor...");
      yield return new WaitForSeconds(0.1f);

      CleanupExtraCameras();
      yield return null;

      string error = null;
      try
      {
        BuildGameWorld();
      }
      catch (System.Exception ex)
      {
        error = ex.Message;
        Debug.LogError("[EmpiresRTS] " + ex);
      }

      yield return null;

      if (!string.IsNullOrEmpty(error))
        BootManager.ShowError(error);
      else
      {
        BootManager.FinishLoading();
        MobileUI.ShowToast("Koylune dokun!");
      }
    }

    private void CleanupExtraCameras()
    {
      foreach (var cam in FindObjectsOfType<UnityEngine.Camera>())
      {
        if (cam.GetComponent<RTSCamera>() != null) continue;
        if (cam.gameObject.name == "BootCamera") continue;
        Destroy(cam.gameObject);
      }
    }

    private void BuildGameWorld()
    {
      BootManager.SetStatus("Kamera hazirlaniyor...");

      var camObj = new GameObject("RTSCamera");
      camObj.tag = "MainCamera";
      var rtsCam = camObj.AddComponent<RTSCamera>();
      var bootCam = GameObject.Find("BootCamera");
      if (bootCam != null) Destroy(bootCam);
      if (camObj.GetComponent<AudioListener>() == null)
        camObj.AddComponent<AudioListener>();

      EnsureLighting();
      MaterialHelper.WarmupShaders();

      BootManager.SetStatus("Harita olusturuluyor...");
      var mapRoot = new GameObject("Map").transform;
      MapVisualGenerator.Generate(mapRoot);

      var systems = new GameObject("GameSystems");
      systems.AddComponent<GameTick>();
      systems.AddComponent<GameManager>();
      systems.AddComponent<GameDatabase>();
      systems.AddComponent<ResourceManager>();

      var input = new GameObject("Input");
      input.AddComponent<SelectionManager>();
      input.AddComponent<BuildingPlacer>();
      input.AddComponent<MobileInputController>();

      var ui = new GameObject("UI");
      ui.AddComponent<MobileUI>();

      ResourceManager.Instance.SpawnResourceNodes(mapRoot, 14);
      ResourceManager.Instance.SpawnMountainWood(mapRoot, 28);
      SpawnPlayers(mapRoot);

      rtsCam.FocusOn(playerSpawn);
    }

    private void EnsureLighting()
    {
      if (FindObjectOfType<Light>() == null)
      {
        var sun = new GameObject("Sun");
        var light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.25f;
        light.shadows = Application.isMobilePlatform ? LightShadows.None : LightShadows.Soft;
        light.shadowStrength = 0.45f;
        light.color = new Color(1f, 0.96f, 0.88f);
        sun.transform.rotation = Quaternion.Euler(50, -30, 0);
      }
      RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.52f);
      RenderSettings.fog = true;
      RenderSettings.fogMode = FogMode.Linear;
      RenderSettings.fogColor = new Color(0.58f, 0.72f, 0.82f);
      RenderSettings.fogStartDistance = MapSettings.PlayableRadius * 0.85f;
      RenderSettings.fogEndDistance = MapSettings.VisualRadius * 0.95f;
      QualitySettings.shadows = Application.isMobilePlatform ? ShadowQuality.Disable : ShadowQuality.All;
      QualitySettings.shadowDistance = 45f;
    }

    private void SpawnPlayers(Transform mapRoot)
    {
      var colors = new[] { Color.blue, Color.red };
      var spawns = new[] { EnsureLandSpawn(playerSpawn), EnsureLandSpawn(new Vector3(126f, 0, 126f)) };

      for (int i = 0; i <= aiOpponentCount && i < 2; i++)
      {
        var pObj = new GameObject($"Player_{i}");
        pObj.transform.SetParent(mapRoot);
        var player = pObj.AddComponent<Player>();
        player.Initialize(i, i == 0 ? "Sen" : "Dusman", colors[i], i > 0);
        if (i > 0) pObj.AddComponent<AI.AIController>();

        MapVisualGenerator.CreateBaseMarker(mapRoot, spawns[i], colors[i], i == 0 ? "Sen" : "Dusman");
        BuildingFactory.CreateBuilding(BuildingType.TownCenter, spawns[i], player, true);

        for (int v = 0; v < startingVillagers; v++)
        {
          var off = new Vector3(Random.Range(-3f, 3f), 0, Random.Range(-3f, 3f));
          UnitFactory.CreateUnit(UnitType.Villager, spawns[i] + off, player);
        }
      }
    }

    private static Vector3 EnsureLandSpawn(Vector3 pos)
    {
      if (MapPlacementValidator.IsValidBuildingSite(pos, new Vector2Int(3, 3)))
        return pos;

      for (int i = 0; i < 30; i++)
      {
        var candidate = MapSettings.ClampToPlayable(pos + new Vector3(Random.Range(-12f, 12f), 0, Random.Range(-12f, 12f)));
        if (MapPlacementValidator.IsValidBuildingSite(candidate, new Vector2Int(3, 3)))
          return candidate;
      }
      return new Vector3(-126f, 0, -126f);
    }
  }
}
