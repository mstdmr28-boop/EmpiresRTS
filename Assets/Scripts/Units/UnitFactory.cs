using UnityEngine;
using UnityEngine.AI;
using EmpiresRTS.Core;
using EmpiresRTS.Data;

namespace EmpiresRTS.Units
{
    public static class UnitFactory
    {
        public static Unit CreateUnit(UnitType type, Vector3 position, Player owner)
        {
            var database = GameManager.Instance?.Database;
            var unitData = database?.GetUnitData(type);
            if (unitData == null)
            {
                Debug.LogWarning($"UnitData not found for {type}. Create assets via EmpiresRTS menu.");
                unitData = CreateFallbackUnitData(type);
            }

            var obj = CreateUnitPrimitive(type);
            obj.name = $"{type}_{owner.PlayerName}";
            obj.transform.position = position;

            Unit unit;
            if (type == UnitType.Villager)
                unit = obj.AddComponent<Villager>();
            else
                unit = obj.AddComponent<MilitaryUnit>();

            var agent = obj.GetComponent<NavMeshAgent>();
            if (agent == null)
                agent = obj.AddComponent<NavMeshAgent>();
            agent.radius = 0.5f;
            agent.height = 2f;

            var selectable = obj.AddComponent<Selectable>();
            var indicator = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            indicator.name = "SelectionIndicator";
            indicator.transform.SetParent(obj.transform);
            indicator.transform.localPosition = Vector3.zero;
            indicator.transform.localScale = new Vector3(1.5f, 0.05f, 1.5f);
            var indicatorCollider = indicator.GetComponent<Collider>();
            if (indicatorCollider != null)
                Object.Destroy(indicatorCollider);
            indicator.GetComponent<Renderer>().material.color = new Color(0, 1, 0, 0.5f);
            indicator.SetActive(false);

            unit.Initialize(unitData, owner);
            return unit;
        }

        private static GameObject CreateUnitPrimitive(UnitType type)
        {
            var obj = GameObject.CreatePrimitive(type == UnitType.Knight ? PrimitiveType.Capsule : PrimitiveType.Cylinder);
            obj.transform.localScale = type == UnitType.Villager
                ? new Vector3(0.8f, 1f, 0.8f)
                : new Vector3(1f, 1.2f, 1f);
            return obj;
        }

        private static UnitData CreateFallbackUnitData(UnitType type)
        {
            var data = ScriptableObject.CreateInstance<UnitData>();
            data.unitType = type;
            data.displayName = type.ToString();

            switch (type)
            {
                case UnitType.Villager:
                    data.maxHealth = 25;
                    data.moveSpeed = 3f;
                    data.gatherRate = 1f;
                    data.carryCapacity = 10f;
                    data.foodCost = 50;
                    data.trainTime = 25f;
                    break;
                case UnitType.Militia:
                    data.maxHealth = 40;
                    data.moveSpeed = 3.5f;
                    data.attackDamage = 4f;
                    data.foodCost = 60;
                    data.goldCost = 20;
                    data.trainTime = 21f;
                    break;
                case UnitType.Archer:
                    data.maxHealth = 35;
                    data.attackDamage = 4f;
                    data.attackRange = 5f;
                    data.foodCost = 35;
                    data.woodCost = 25;
                    data.trainTime = 27f;
                    break;
                default:
                    data.maxHealth = 40;
                    data.moveSpeed = 3.5f;
                    data.attackDamage = 5f;
                    break;
            }

            return data;
        }
    }
}
