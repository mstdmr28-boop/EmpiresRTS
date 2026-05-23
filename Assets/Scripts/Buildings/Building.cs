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

        public float BuildProgressRatio => data != null && data.buildTime > 0f ? buildProgress / data.buildTime : 1f;

        public virtual void Initialize(BuildingData buildingData, Player owner, bool startBuilt = false)
        {
            data = buildingData;
            if (selectable == null)
                selectable = GetComponent<Selectable>();
            if (selectable == null)
                selectable = gameObject.AddComponent<Selectable>();
            selectable.SetOwner(owner);
            currentHealth = data.maxHealth;

            var constructionVisual = GetComponent<BuildingConstructionVisual>();
            if (constructionVisual == null)
                constructionVisual = gameObject.AddComponent<BuildingConstructionVisual>();

            if (startBuilt)
            {
                isConstructed = true;
                buildProgress = data.buildTime;
                constructionVisual.SetCompleteImmediate();
            }
            else
            {
                isConstructed = false;
                buildProgress = 0f;
                currentHealth = data.maxHealth * 0.1f;
                constructionVisual.BeginConstruction();
            }

            UpdateVisuals(owner);
        }

        public void AddBuildProgress(float delta)
        {
            if (isConstructed) return;

            buildProgress += delta;
            float ratio = buildProgress / data.buildTime;
            currentHealth = Mathf.Lerp(data.maxHealth * 0.1f, data.maxHealth, ratio);

            var constructionVisual = GetComponent<BuildingConstructionVisual>();
            constructionVisual?.SetProgress(ratio);

            if (buildProgress >= data.buildTime)
            {
                isConstructed = true;
                currentHealth = data.maxHealth;
                constructionVisual?.OnComplete();
                UpdateVisuals(Owner);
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
                {
                    if (Owner.Population + productionQueue.TotalCount >= Owner.PopulationCap)
                        return false;
                    return true;
                }
            }
            return false;
        }

        public bool TryQueueUnit(UnitData unitData)
        {
            if (!CanTrainUnit(unitData) || !Owner.CanAfford(unitData.GetCosts()))
                return false;

            if (!productionQueue.CanEnqueue)
                return false;

            Owner.SpendResources(unitData.GetCosts());
            productionQueue.Enqueue(unitData);
            return true;
        }

        protected virtual void SpawnUnit(UnitData unitData)
        {
            if (unitData == null || Owner == null) return;

            Vector3 spawnPos = spawnPoint.position;
            spawnPos.y = 0f;

            var unitObj = UnitFactory.CreateUnit(unitData.unitType, spawnPos, Owner);
            if (unitObj == null) return;

            var rally = GetComponent<BuildingRally>();
            if (rally != null && unitObj is Villager villager)
                villager.MoveToRally(rally.GetRallyPoint());
            else if (rally != null)
                unitObj.MoveTo(rally.GetRallyPoint());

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
            if (!isConstructed || owner == null) return;

            foreach (var renderer in GetComponentsInChildren<Renderer>())
            {
                if (renderer == null || renderer.gameObject.name.StartsWith("Construction")) continue;
                if (renderer.sharedMaterial == null) continue;

                var mat = renderer.material;
                if (mat != null && mat.HasProperty("_Color"))
                    mat.color = Color.Lerp(mat.color, owner.PlayerColor, 0.08f);
            }
        }
    }
}
