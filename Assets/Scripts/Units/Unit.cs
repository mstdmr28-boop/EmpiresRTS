using UnityEngine;
using UnityEngine.AI;
using EmpiresRTS.Core;
using EmpiresRTS.Data;

namespace EmpiresRTS.Units
{
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(Selectable))]
    public class Unit : MonoBehaviour
    {
        [SerializeField] protected UnitData data;
        [SerializeField] protected Selectable selectable;

        protected NavMeshAgent agent;
        protected float currentHealth;
        protected Unit combatTarget;
        protected float attackTimer;

        public UnitData Data => data;
        public Player Owner => selectable != null ? selectable.Owner : null;
        public bool IsAlive => currentHealth > 0;
        public Selectable Selectable => selectable;

        protected virtual void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            if (selectable == null)
                selectable = GetComponent<Selectable>();

            if (data != null)
            {
                currentHealth = data.maxHealth;
                agent.speed = data.moveSpeed;
                agent.stoppingDistance = data.attackRange * 0.8f;
            }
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
            selectable.SetOwner(owner);
            currentHealth = data.maxHealth;
            agent.speed = data.moveSpeed;

            var renderer = GetComponentInChildren<Renderer>();
            if (renderer != null)
                renderer.material.color = owner.PlayerColor;
        }

        public virtual void TickUpdate(float delta)
        {
            if (!IsAlive) return;
            UpdateCombat(delta);
        }

        public void MoveTo(Vector3 destination)
        {
            if (!IsAlive || agent == null) return;
            combatTarget = null;
            agent.isStopped = false;
            agent.SetDestination(destination);
        }

        public void Stop()
        {
            if (agent == null) return;
            agent.isStopped = true;
            agent.ResetPath();
        }

        public void Attack(Unit target)
        {
            if (!IsAlive || target == null || !target.IsAlive) return;
            combatTarget = target;
            MoveTo(target.transform.position);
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
                agent.SetDestination(combatTarget.transform.position);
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
