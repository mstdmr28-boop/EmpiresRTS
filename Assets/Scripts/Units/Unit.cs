using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Data;

namespace EmpiresRTS.Units
{
    [RequireComponent(typeof(Selectable))]
    public class Unit : MonoBehaviour
    {
        [SerializeField] protected UnitData data;
        [SerializeField] protected Selectable selectable;

        protected float currentHealth;
        protected Unit combatTarget;
        protected float attackTimer;
        protected Vector3? moveTarget;
        protected bool isMoving;

        public bool IsMoving => isMoving;

        public UnitData Data => data;
        public Player Owner => selectable != null ? selectable.Owner : null;
        public bool IsAlive => currentHealth > 0;
        public Selectable Selectable => selectable;

        protected virtual void Awake()
        {
            if (selectable == null)
                selectable = GetComponent<Selectable>();
        }

        protected virtual void Start()
        {
            GameManager.Instance?.RegisterUnit(this);
        }

        protected virtual void OnDestroy()
        {
            GameManager.Instance?.UnregisterUnit(this);
        }

        public virtual void Initialize(UnitData unitData, Player owner)
        {
            data = unitData;
            if (selectable == null)
                selectable = GetComponent<Selectable>();
            if (selectable != null)
                selectable.SetOwner(owner);
            currentHealth = data.maxHealth;

            var renderer = GetComponentInChildren<Renderer>();
            if (renderer != null)
                renderer.material.color = owner.PlayerColor;
        }

        public virtual void TickUpdate(float delta)
        {
            if (!IsAlive) return;
            UpdateMovement(delta);
            UpdateCombat(delta);
        }

        public void MoveTo(Vector3 destination)
        {
            if (!IsAlive || data == null) return;
            combatTarget = null;
            destination = WaterZone.NearestLandFrom(destination);
            moveTarget = new Vector3(destination.x, transform.position.y, destination.z);
            isMoving = true;
        }

        public void Stop()
        {
            isMoving = false;
            moveTarget = null;
        }

        public void Attack(Unit target)
        {
            if (!IsAlive || target == null || !target.IsAlive) return;
            combatTarget = target;
            MoveTo(target.transform.position);
        }

        protected void UpdateMovement(float delta)
        {
            if (!isMoving || !moveTarget.HasValue || data == null) return;

            Vector3 target = moveTarget.Value;
            Vector3 next = Vector3.MoveTowards(transform.position, target, data.moveSpeed * delta);
            if (!MapPlacementValidator.CanUnitStandAt(next))
            {
                Stop();
                return;
            }

            transform.position = next;

            if (Vector3.Distance(transform.position, target) < 0.3f)
            {
                isMoving = false;
                moveTarget = null;
            }
        }

        protected virtual void UpdateCombat(float delta)
        {
            if (combatTarget == null || !combatTarget.IsAlive)
            {
                combatTarget = null;
                return;
            }

            float dist = Vector3.Distance(transform.position, combatTarget.transform.position);

            if (dist > data.attackRange)
            {
                MoveTo(combatTarget.transform.position);
                return;
            }

            Stop();
            attackTimer -= delta;
            if (attackTimer <= 0f)
            {
                combatTarget.TakeDamage(data.attackDamage, this);
                attackTimer = data.attackCooldown;
            }
        }

        public virtual void TakeDamage(float damage, Unit attacker)
        {
            if (!IsAlive) return;
            currentHealth -= damage;

            if (currentHealth <= 0)
                Die();
        }

        protected virtual void Die()
        {
            currentHealth = 0;
            Stop();
            Destroy(gameObject, 0.5f);
        }
    }
}
