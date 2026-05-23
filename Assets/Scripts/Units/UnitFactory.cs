using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Visuals;
using EmpiresRTS.Data;

namespace EmpiresRTS.Units
{
    public static class UnitFactory
    {
        public static Unit CreateUnit(UnitType type, Vector3 position, Player owner)
        {
            var unitData = GetUnitData(type);

            var obj = new GameObject($"{type}_{owner.PlayerName}");
            obj.transform.position = new Vector3(position.x, 0, position.z);

            UnitVisualFactory.ApplyVisual(obj, type, owner);

            Unit unit;
            if (type == UnitType.Villager)
            {
                unit = obj.AddComponent<Villager>();
                // Prosedural govde varsa animasyon; Kenney billboard yatmasin diye sprite'ta ekleme
                if (obj.transform.Find("UnitSprite") == null && obj.GetComponent<UnitWorkAnimator>() == null)
                    obj.AddComponent<UnitWorkAnimator>();
            }
            else
                unit = obj.AddComponent<MilitaryUnit>();

            var selectable = obj.AddComponent<Selectable>();

            var indicator = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            indicator.name = "SelectionIndicator";
            indicator.transform.SetParent(obj.transform);
            indicator.transform.localPosition = new Vector3(0, 0.1f, 0);
            indicator.transform.localScale = new Vector3(2f, 0.05f, 2f);
            MapVisualGenerator.RemoveCollider(indicator);
            MapVisualGenerator.SetColor(indicator, new Color(0, 1, 0, 0.6f));
            indicator.SetActive(false);

            unit.Initialize(unitData, owner);
            GroundShadow.Attach(obj.transform, 0.65f);
            return unit;
        }

        public static UnitData GetUnitData(UnitType type)
        {
            var database = GameManager.Instance?.Database;
            var unitData = database?.GetUnitData(type);
            if (unitData == null)
                unitData = CreateFallbackUnitData(type);
            return unitData;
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
                    data.moveSpeed = 4f;
                    data.gatherRate = 1f;
                    data.carryCapacity = 10f;
                    data.foodCost = 50;
                    data.trainTime = 25f;
                    break;
                case UnitType.Militia:
                    data.maxHealth = 40;
                    data.moveSpeed = 4f;
                    data.attackDamage = 4f;
                    data.foodCost = 60;
                    data.goldCost = 20;
                    data.trainTime = 21f;
                    break;
                default:
                    data.maxHealth = 40;
                    data.moveSpeed = 4f;
                    data.attackDamage = 5f;
                    break;
            }

            return data;
        }
    }
}
