using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Data;

namespace EmpiresRTS.AI
{
    /// <summary>
    /// Coordinates multiple AI players and difficulty settings.
    /// </summary>
    public class AIManager : MonoBehaviour
    {
        [SerializeField] private AIDifficulty defaultDifficulty = AIDifficulty.Medium;

        public void SetDifficultyForAll(AIDifficulty difficulty)
        {
            foreach (var ai in FindObjectsOfType<AIController>())
            {
                // Difficulty is serialized; future: expose runtime setter
            }
        }
    }
}
