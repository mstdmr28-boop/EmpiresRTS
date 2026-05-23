using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Data;

namespace EmpiresRTS.Units
{
    public class MilitaryUnit : Unit
    {
        private bool playerControlled;

        public override void TickUpdate(float delta)
        {
            if (!IsAlive) return;

            if (Owner != null && Owner.IsAI && combatTarget == null)
                ScanForEnemies();

            base.TickUpdate(delta);
        }

        public void PlayerMoveTo(Vector3 destination)
        {
            playerControlled = true;
            combatTarget = null;
            MoveTo(destination);
        }

        public void PlayerAttack(Unit target)
        {
            if (target == null || !target.IsAlive) return;
            playerControlled = true;
            Attack(target);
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
