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
  public class GameBootstrap : MonoBehaviour
  {
    [SerializeField] private int aiOpponentCount = 1;
    [SerializeField] private int startingVillagers = 4;
    [SerializeField] private Vector3 playerSpawn = new Vector3(-15, 0, -15);

    private void Start()
    {
      StartCoroutine(InitializeGameRoutine());
    }

    private IEnumerator InitializeGameRoutine()
    {
      BootManager.SetStatus("Harita olusturuluyor...");
      yield return null;

      CleanupDefaultScene();
      yield return null;

      string error = null;
      try
      {
        SetupScene();
      }
      catch (System.Exception ex)
      {
        Debug.LogError("[EmpiresRTS] Baslatma hatasi: " + ex);
        error = ex.Message;
      }

      yield return null;

      if (error != null)
        BootManager.ShowError(error);
      else
      {
        BootManager.FinishLoading();
        MobileUI.ShowToast("Koylune dokun, agaca veya caliya git!");
      }
    }

    private void CleanupDefaultScene()
    {
      foreach (var cam in Object.FindObjectsOfType<UnityEngine.Camera>())
      {
        if (cam.gameObject.name == "BootCamera") continue;
        if (cam.GetComponent<RTSCamera>() == null)
          Destroy(cam.gameObject);
      }
    }

    private void SetupScene()
    {
      EnsureLighting();

      var cameraObj = new GameObject("RTSCamera");
      cameraObj.tag = "MainCamera";
      var rtsCam = cameraObj.AddComponent<RTSCamera>();
      if (UnityEngine.Camera.main != null && UnityEngine.Camera.main.gameObject.name == "BootCamera")
        Destroy(UnityEngine.Camera.main.gameObject);
      cameraObj.AddComponent<AudioListener>();

      var mapRoot = new GameObject("Map").transform;
      MapVisualGenerator.Generate(mapRoot);

      var systemsObj = new GameObject("GameSystems");
      systemsObj.AddComponent<GameTick>();
      systemsObj.AddComponent<GameManager>();
      systemsObj.AddComponent<GameDatabase>();
      systemsObj.AddComponent<ResourceManager>();

      new GameObject("Network").AddComponent<Multiplayer.NetworkGameManager>();

      var inputObj = new GameObject("Input");
      inputObj.AddComponent<SelectionManager>();
      inputObj.AddComponent<BuildingPlacer>();
      inputObj.AddComponent<MobileInputController>();

      var uiObj = new GameObject("UI");
      uiObj.AddComponent<DemoOverlay>();
      uiObj.AddComponent<MobileUI>();

      ResourceManager.Instance.SpawnResourceNodes(mapRoot, PlatformHelper.IsMobile ? 5 : 8);
      SpawnPlayers(mapRoot);

      rtsCam.FocusOn(playerSpawn);
    }

    private void EnsureLighting()
    {
      Light existing = Object.FindObjectOfType<Light>();
      if (existing == null)
      {
        var lightObj = new GameObject("Sun");
        var light = lightObj.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.3f;
        light.color = new Color(1f, 0.95f, 0.85f);
        lightObj.transform.rotation = Quaternion.Euler(55, -35, 0);
      }

      RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
      RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.62f);
    }

    private void SpawnPlayers(Transform mapRoot)
    {
      var spawnPoints = new[]
      {
        playerSpawn,
        new Vector3(15, 0, 15),
        new Vector3(-15, 0, 15),
        new Vector3(15, 0, -15)
      };

      var colors = new[] { Color.blue, Color.red, Color.green, Color.yellow };
      int playerCount = 1 + aiOpponentCount;

      for (int i = 0; i < playerCount && i < 4; i++)
      {
        var playerObj = new GameObject($"Player_{i + 1}");
        playerObj.transform.SetParent(mapRoot);
        var player = playerObj.AddComponent<Player>();
        player.Initialize(i, i == 0 ? "Player" : $"AI {i}", colors[i], i > 0);

        if (i > 0)
          playerObj.AddComponent<AI.AIController>();

        BuildingFactory.CreateBuilding(BuildingType.TownCenter, spawnPoints[i], player, startBuilt: true);

        for (int v = 0; v < startingVillagers; v++)
        {
          Vector3 offset = new Vector3(Random.Range(-4f, 4f), 0, Random.Range(-4f, 4f));
          UnitFactory.CreateUnit(UnitType.Villager, spawnPoints[i] + offset, player);
        }
      }
    }
  }
}
