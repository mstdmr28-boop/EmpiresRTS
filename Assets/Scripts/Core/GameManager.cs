using System.Collections.Generic;
using UnityEngine;
using EmpiresRTS.AI;
using EmpiresRTS.Data;
using EmpiresRTS.Units;
using EmpiresRTS.Buildings;

namespace EmpiresRTS.Core
{
    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        Victory,
        Defeat
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Players")]
        [SerializeField] private int maxPlayers = 4;
        [SerializeField] private List<Player> players = new List<Player>();
        [SerializeField] private Player humanPlayer;

        [Header("References")]
        [SerializeField] private Transform mapRoot;
        [SerializeField] private GameDatabase gameDatabase;

        private GameState gameState = GameState.Playing;
        private readonly List<Unit> allUnits = new List<Unit>();
        private readonly List<Building> allBuildings = new List<Building>();

        public GameState State => gameState;
        public Player HumanPlayer => humanPlayer;
        public IReadOnlyList<Player> Players => players;
        public IReadOnlyList<Unit> AllUnits => allUnits;
        public IReadOnlyList<Building> AllBuildings => allBuildings;
        public GameDatabase Database => gameDatabase;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            InitializeGame();
        }

        private void OnEnable()
        {
            GameEvents.OnPlayerDefeated += HandlePlayerDefeated;
            GameEvents.OnBuildingPlaced += HandleBuildingPlaced;
        }

        private void OnDisable()
        {
            GameEvents.OnPlayerDefeated -= HandlePlayerDefeated;
            GameEvents.OnBuildingPlaced -= HandleBuildingPlaced;
        }

        private void InitializeGame()
        {
            if (players.Count == 0)
            {
                players.AddRange(FindObjectsOfType<Player>());
                humanPlayer = null;
                foreach (var player in players)
                {
                    if (!player.IsAI)
                    {
                        humanPlayer = player;
                        break;
                    }
                }
                if (humanPlayer == null && players.Count > 0)
                    humanPlayer = players[0];
            }

            if (players.Count == 0)
                SetupDefaultPlayers();

            foreach (var player in players)
            {
                if (player.IsAI)
                {
                    var ai = player.GetComponent<AIController>();
                    if (ai == null)
                        ai = player.gameObject.AddComponent<AIController>();
                    ai.Initialize(player, this);
                }
                RefreshPlayerPopulation(player);
            }
        }

        private void HandleBuildingPlaced(Building building)
        {
            if (building?.Owner != null)
                RefreshPlayerPopulation(building.Owner);
        }

        public void RefreshPlayerPopulation(Player player)
        {
            if (player == null) return;

            int pop = 0;
            foreach (var unit in allUnits)
            {
                if (unit != null && unit.Owner == player)
                    pop++;
            }

            int cap = 0;
            foreach (var building in allBuildings)
            {
                if (building == null || building.Owner != player || !building.IsConstructed || building.Data == null)
                    continue;
                cap += building.Data.providesPopulation;
            }
            if (cap < 5) cap = 5;

            player.SetPopulation(pop, cap);
        }

        private void SetupDefaultPlayers()
        {
            var playerColors = new[] { Color.blue, Color.red, Color.green, Color.yellow };

            for (int i = 0; i < 2; i++)
            {
                var playerObj = new GameObject($"Player_{i + 1}");
                playerObj.transform.SetParent(transform);
                var player = playerObj.AddComponent<Player>();
                player.Initialize(i, i == 0 ? "Player" : $"AI {i}", playerColors[i], i > 0);
                players.Add(player);

                if (i == 0) humanPlayer = player;
            }
        }

        public void ProcessGameTick(float delta)
        {
            if (gameState != GameState.Playing) return;

            foreach (var unit in allUnits)
            {
                if (unit != null && unit.IsAlive)
                    unit.TickUpdate(delta);
            }

            foreach (var building in allBuildings)
            {
                if (building != null && building.IsConstructed)
                    building.TickUpdate(delta);
            }
        }

        public void RegisterUnit(Unit unit)
        {
            if (!allUnits.Contains(unit))
                allUnits.Add(unit);
            if (unit?.Owner != null)
                RefreshPlayerPopulation(unit.Owner);
        }

        public void UnregisterUnit(Unit unit)
        {
            var owner = unit?.Owner;
            allUnits.Remove(unit);
            if (owner != null)
                RefreshPlayerPopulation(owner);
            CheckVictoryConditions();
        }

        public void RegisterBuilding(Building building)
        {
            if (!allBuildings.Contains(building))
                allBuildings.Add(building);
        }

        public void UnregisterBuilding(Building building)
        {
            allBuildings.Remove(building);
        }

        public Player GetPlayerById(int id)
        {
            foreach (var player in players)
            {
                if (player.PlayerId == id)
                    return player;
            }
            return null;
        }

        public void SetGameState(GameState state)
        {
            gameState = state;
            GameTick.Instance?.SetPaused(state == GameState.Paused);
        }

        private void HandlePlayerDefeated(Player player)
        {
            players.Remove(player);
            CheckVictoryConditions();
        }

        private void CheckVictoryConditions()
        {
            if (players.Count <= 1 && gameState == GameState.Playing)
            {
                var winner = players.Count == 1 ? players[0] : null;
                if (winner != null)
                {
                    gameState = GameState.Victory;
                    GameEvents.RaisePlayerVictory(winner);
                }
            }
        }

        public bool IsEnemy(Player a, Player b)
        {
            if (a == null || b == null) return false;
            return a.PlayerId != b.PlayerId;
        }
    }
}
