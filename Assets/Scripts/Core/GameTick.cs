using UnityEngine;

namespace EmpiresRTS.Core
{
    /// <summary>
    /// Fixed-tick simulation for deterministic RTS gameplay.
    /// </summary>
    public class GameTick : MonoBehaviour
    {
        public static GameTick Instance { get; private set; }

        [SerializeField] private float tickRate = 20f;
        [SerializeField] private bool pauseSimulation;

        private float tickInterval;
        private float tickAccumulator;
        private int currentTick;

        public int CurrentTick => currentTick;
        public float TickDelta => 1f / tickRate;
        public bool IsPaused => pauseSimulation;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            tickInterval = 1f / tickRate;
        }

        private void Update()
        {
            if (pauseSimulation) return;

            tickAccumulator += Time.deltaTime;
            while (tickAccumulator >= tickInterval)
            {
                tickAccumulator -= tickInterval;
                currentTick++;
                ProcessTick();
            }
        }

        private void ProcessTick()
        {
            // Tick-based systems register via GameManager
            GameManager.Instance?.ProcessGameTick(TickDelta);
        }

        public void SetPaused(bool paused) => pauseSimulation = paused;
    }
}
