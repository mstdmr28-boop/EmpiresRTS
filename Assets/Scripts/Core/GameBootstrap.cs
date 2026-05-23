using UnityEngine;
using Unity.AI.Navigation;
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
    /// Bootstraps a playable demo scene at runtime without manual Inspector setup.
    /// Attach to an empty GameObject in the scene.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private int aiOpponentCount = 1;
        [SerializeField] private int startingVillagers = 3;

        private void Awake()
        {
            SetupScene();
        }

        private void SetupScene()
        {
            var ground = CreateGround();
            BakeNavMesh(ground);

            var systemsObj = new GameObject("GameSystems");
            systemsObj.AddComponent<GameTick>();
            systemsObj.AddComponent<GameManager>();
            systemsObj.AddComponent<GameDatabase>();
            systemsObj.AddComponent<ResourceManager>();

            var networkObj = new GameObject("Network");
            networkObj.AddComponent<Multiplayer.NetworkGameManager>();

            var cameraObj = new GameObject("RTSCamera");
            cameraObj.tag = "MainCamera";
            cameraObj.AddComponent<RTSCamera>();
            cameraObj.transform.position = new Vector3(0, 30, -20);
            cameraObj.transform.rotation = Quaternion.Euler(45, 0, 0);
            cameraObj.AddComponent<AudioListener>();

            var inputObj = new GameObject("Input");
            inputObj.AddComponent<SelectionManager>();
            inputObj.AddComponent<BuildingPlacer>();
            inputObj.AddComponent<MobileInputController>();

            var uiObj = new GameObject("UI");
            uiObj.AddComponent<DemoOverlay>();
            uiObj.AddComponent<MobileUI>();

            var mapRoot = new GameObject("Map");
            ResourceManager.Instance.SpawnResourceNodes(mapRoot.transform, 6);

            SpawnPlayers(mapRoot.transform);
        }

        private GameObject CreateGround()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = new Vector3(20, 1, 20);
            ground.GetComponent<Renderer>().material.color = new Color(0.3f, 0.55f, 0.25f);
            return ground;
        }

        private void BakeNavMesh(GameObject ground)
        {
            var surface = ground.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.All;
            surface.useGeometry = NavMeshCollectGeometry.RenderMeshes;
            surface.BuildNavMesh();
        }

        private void SpawnPlayers(Transform mapRoot)
        {
            var spawnPoints = new[]
            {
                new Vector3(-25, 0, -25),
                new Vector3(25, 0, 25),
                new Vector3(-25, 0, 25),
                new Vector3(25, 0, -25)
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

                var townCenter = BuildingFactory.CreateBuilding(
                    BuildingType.TownCenter,
                    spawnPoints[i],
                    player,
                    startBuilt: true
                );

                for (int v = 0; v < startingVillagers; v++)
                {
                    Vector3 offset = Random.insideUnitSphere * 3f;
                    offset.y = 0;
                    UnitFactory.CreateUnit(UnitType.Villager, spawnPoints[i] + offset, player);
                }
            }
        }
    }
}
