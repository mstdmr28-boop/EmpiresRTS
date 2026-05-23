using UnityEngine;
using EmpiresRTS.Core;

namespace EmpiresRTS.Multiplayer
{
    /// <summary>
    /// Multiplayer foundation: command-based sync for future netcode integration.
    /// Supports Mirror, Netcode for GameObjects, or Photon.
    /// </summary>
    public enum NetworkCommandType
    {
        MoveUnit,
        AttackUnit,
        GatherResource,
        BuildStructure,
        TrainUnit,
        AdvanceAge
    }

    public struct NetworkCommand
    {
        public int tick;
        public int playerId;
        public NetworkCommandType type;
        public int targetId;
        public Vector3 position;
    }

    public class NetworkGameManager : MonoBehaviour
    {
        public static NetworkGameManager Instance { get; private set; }

        [SerializeField] private bool isHost;
        [SerializeField] private int maxPlayers = 4;

        public bool IsHost => isHost;
        public int MaxPlayers => maxPlayers;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void SendCommand(NetworkCommand command)
        {
            // TODO: Integrate with chosen networking solution
            ProcessCommand(command);
        }

        public void ProcessCommand(NetworkCommand command)
        {
            // Deterministic lockstep: all clients execute same commands on same tick
            Debug.Log($"[Network] Tick {command.tick}: {command.type} by Player {command.playerId}");
        }

        public void StartHost()
        {
            isHost = true;
            Debug.Log("[Network] Host started. Integrate Mirror/NGO here.");
        }

        public void JoinGame(string address)
        {
            isHost = false;
            Debug.Log($"[Network] Joining {address}. Integrate networking SDK here.");
        }
    }
}
