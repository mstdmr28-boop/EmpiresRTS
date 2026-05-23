using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Data;

namespace EmpiresRTS.Units
{
    public class MilitaryUnit : Unit
    {
        public override void TickUpdate(float delta)
        {
            if (!IsAlive) return;

            if (combatTarget == null)
                ScanForEnemies();

            base.TickUpdate(delta);
        }

        private void ScanForEnemies()
        {
            if (data == null || Owner == null) return;

            Unit nearestEnemy = null;
            float nearestDist = data.sightRange;

            var allUnits = GameManager.Instance?.AllUnits;
            if (allUnits == null) return;

            foreach (var unit in allUnits)
            {
                if (unit == null || !unit.IsAlive || unit.Owner == Owner)
                    continue;

                float dist = Vector3.Distance(transform.position, unit.transform.position);
                if (dist < nearestDist)
                {
                    nearestDist = dist;
                    nearestEnemy = unit;
                }
            }

            if (nearestEnemy != null)
                Attack(nearestEnemy);
        }
    }
}
