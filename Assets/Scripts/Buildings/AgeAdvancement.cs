using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Data;

namespace EmpiresRTS.Buildings
{
    /// <summary>
    /// Handles age advancement research at the Town Center.
    /// </summary>
    public class AgeAdvancement : MonoBehaviour
    {
        [SerializeField] private Building townCenter;
        [SerializeField] private TechData currentResearch;

        private float researchProgress;

        public bool IsResearching => currentResearch != null;
        public float ResearchProgress => currentResearch != null
            ? researchProgress / currentResearch.researchTime
            : 0f;

        public bool TryAdvanceAge(Player player, GameDatabase database)
        {
            if (IsResearching || player == null || database == null)
                return false;

            AgeType nextAge = player.CurrentAge switch
            {
                AgeType.Dark => AgeType.Feudal,
                AgeType.Feudal => AgeType.Castle,
                AgeType.Castle => AgeType.Imperial,
                _ => AgeType.Imperial
            };

            if (nextAge == player.CurrentAge)
                return false;

            var tech = database.GetTechForAge(nextAge);
            if (tech == null || !player.CanAfford(tech.GetCosts()))
                return false;

            player.SpendResources(tech.GetCosts());
            currentResearch = tech;
            researchProgress = 0f;
            return true;
        }

        private void Update()
        {
            if (!IsResearching) return;

            researchProgress += Time.deltaTime;
            if (researchProgress >= currentResearch.researchTime)
            {
                townCenter.Owner.AdvanceAge(currentResearch.targetAge);
                currentResearch = null;
                researchProgress = 0f;
            }
        }
    }
}
