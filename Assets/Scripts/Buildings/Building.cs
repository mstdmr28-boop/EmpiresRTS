using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Data;
using EmpiresRTS.Units;

namespace EmpiresRTS.Buildings
{
    [RequireComponent(typeof(Selectable))]
    public class Building : MonoBehaviour
    {
        [SerializeField] protected BuildingData data;
        [SerializeField] protected Selectable selectable;
        [SerializeField] protected Transform spawnPoint;

        protected float currentHealth;
        protected float buildProgress;
        protected bool isConstructed;
        protected ProductionQueue productionQueue = new ProductionQueue();

        public BuildingData Data => data;
        public Player Owner => selectable != null ? selectable.Owner : null;
        public bool IsConstructed => isConstructed;
        public bool IsAlive => currentHealth > 0;
        public ProductionQueue Queue => productionQueue;
        public Selectable Selectable => selectable;

        protected virtual void Awake()
        {
            if (selectable == null)
                selectable = GetComponent<Selectable>();

            if (spawnPoint == null)
            {
                var spawnTransform = transform.Find("SpawnPoint");
                spawnPoint = spawnTransform != null ? spawnTransform : transform;
            }
        }

        protected virtual void Start()
        {
            GameManager.Instance?.RegisterBuilding(this);
        }

        protected virtual void OnDestroy()
        {
            GameManager.Instance?.UnregisterBuilding(this);
        }

        public virtual void Initialize(BuildingData buildingData, Player owner, bool startBuilt = false)
        {
            data = buildingData;
            if (selectable == null)
                selectable = GetComponent<Selectable>();
            if (selectable == null)
                selectable = gameObject.AddComponent<Selectable>();
            selectable.SetOwner(owner);
            currentHealth = data.maxHealth;

            if (startBuilt)
            {
                isConstructed = true;
                buildProgress = data.buildTime;
            }
            else
            {
                isConstructed = false;
                buildProgress = 0f;
                currentHealth = data.maxHealth * 0.1f;
            }

            UpdateVisuals(owner);
        }

        public void AddBuildProgress(float delta)
        {
            if (isConstructed) return;

            buildProgress += delta;
            float ratio = buildProgress / data.buildTime;
            currentHealth = Mathf.Lerp(data.maxHealth * 0.1f, data.maxHealth, ratio);

            if (buildProgress >= data.buildTime)
            {
                isConstructed = true;
                currentHealth = data.maxHealth;
                GameEvents.RaiseBuildingPlaced(this);
            }
        }

        public virtual void TickUpdate(float delta)
        {
            if (!IsAlive || !isConstructed || !data.canTrainUnits) return;

            if (productionQueue.Tick(delta, out UnitData completed))
                SpawnUnit(completed);
        }

        public bool CanTrainUnit(UnitData unitData)
        {
            if (!isConstructed || !data.canTrainUnits || unitData == null)
                return false;

            if (Owner.CurrentAge < unitData.requiredAge)
                return false;

            foreach (var type in data.trainableUnits)
            {
                if (type == unitData.unitType)
                    return true;
            }
            return false;
        }

        public bool TryQueueUnit(UnitData unitData)
        {
            if (!CanTrainUnit(unitData) || !Owner.CanAfford(unitData.GetCosts()))
                return false;

            Owner.SpendResources(unitData.GetCosts());
            productionQueue.Enqueue(unitData);
            return true;
        }

        protected virtual void SpawnUnit(UnitData unitData)
        {
            if (unitData == null || Owner == null) return;

            Vector3 spawnPos = spawnPoint.position + Random.insideUnitSphere * 2f;
            spawnPos.y = 0f;

            var unitObj = UnitFactory.CreateUnit(unitData.unitType, spawnPos, Owner);
            if (unitObj != null)
                GameEvents.RaiseUnitTrained(unitObj);
        }

        public bool AcceptsResource(ResourceType type)
        {
            if (data.acceptedResources == null) return false;
            foreach (var accepted in data.acceptedResources)
            {
                if (accepted == type) return true;
            }
            return data.buildingType == BuildingType.TownCenter;
        }

        public void TakeDamage(float damage)
        {
            if (!IsAlive) return;
            currentHealth -= damage;
            if (currentHealth <= 0)
                Destroy(gameObject);
        }

        protected void UpdateVisuals(Player owner)
        {
            var renderer = GetComponentInChildren<Renderer>();
            if (renderer != null)
                renderer.material.color = Color.Lerp(owner.PlayerColor, Color.gray, isConstructed ? 0f : 0.5f);
        }
    }
}
