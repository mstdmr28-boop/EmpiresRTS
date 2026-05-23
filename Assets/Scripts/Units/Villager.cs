using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Data;
using EmpiresRTS.Resources;
using EmpiresRTS.Buildings;
using EmpiresRTS.UI;

namespace EmpiresRTS.Units
{
    public enum VillagerState
    {
        Idle,
        Moving,
        Gathering,
        Returning,
        Building,
        Repairing
    }

    public class Villager : Unit
    {
        private VillagerState state = VillagerState.Idle;
        private ResourceNode targetNode;
        private Building targetBuilding;
        private Building dropOffBuilding;
        private float gatherTimer;
        private float carriedAmount;
        private ResourceType carriedType;
        private Vector3 fishTarget;
        private bool fishingMode;
        private UnitWorkAnimator workAnimator;

        public VillagerState State => state;
        public bool IsIdle => state == VillagerState.Idle;

        protected override void Awake()
        {
            base.Awake();
            workAnimator = GetComponent<UnitWorkAnimator>();
        }

        public override void TickUpdate(float delta)
        {
            if (!IsAlive) return;

            UpdateMovement(delta);

            if (state == VillagerState.Moving && fishingMode)
            {
                float dist = Vector3.Distance(transform.position, fishTarget);
                if (dist <= 3f)
                {
                    state = VillagerState.Gathering;
                    gatherTimer = 0f;
                }
            }

            if (state == VillagerState.Moving && targetNode != null)
            {
                float dist = Vector3.Distance(transform.position, targetNode.GatherPosition);
                if (dist <= 2.5f)
                {
                    state = VillagerState.Gathering;
                    gatherTimer = 0f;
                }
            }

            if (state == VillagerState.Moving && targetBuilding != null && !targetBuilding.IsConstructed)
            {
                float dist = Vector3.Distance(transform.position, targetBuilding.transform.position);
                if (dist <= 3f)
                    state = VillagerState.Building;
            }

            switch (state)
            {
                case VillagerState.Gathering:
                    UpdateGathering(delta);
                    break;
                case VillagerState.Returning:
                    UpdateReturning(delta);
                    break;
                case VillagerState.Building:
                    UpdateBuilding(delta);
                    break;
                default:
                    base.TickUpdate(delta);
                    break;
            }

            UpdateWorkAnimation();

            if (state == VillagerState.Moving && !IsMoving && targetNode == null &&
                targetBuilding == null && !fishingMode)
                state = VillagerState.Idle;
        }

        public void MoveToRally(Vector3 destination)
        {
            fishingMode = false;
            targetNode = null;
            targetBuilding = null;
            dropOffBuilding = null;
            state = VillagerState.Moving;
            MoveTo(destination);
        }

        private void UpdateWorkAnimation()
        {
            if (workAnimator == null) return;

            switch (state)
            {
                case VillagerState.Building:
                    workAnimator.SetMode(UnitAnimMode.Build);
                    break;
                case VillagerState.Gathering:
                    if (fishingMode)
                        workAnimator.SetMode(UnitAnimMode.Fish);
                    else if (targetNode != null)
                    {
                        switch (targetNode.Type)
                        {
                            case ResourceType.Wood: workAnimator.SetMode(UnitAnimMode.Chop); break;
                            case ResourceType.Stone:
                            case ResourceType.Gold: workAnimator.SetMode(UnitAnimMode.Mine); break;
                            default: workAnimator.SetMode(UnitAnimMode.Chop); break;
                        }
                    }
                    else workAnimator.SetMode(UnitAnimMode.Chop);
                    break;
                case VillagerState.Moving:
                case VillagerState.Returning:
                    workAnimator.SetMode(UnitAnimMode.Walk);
                    break;
                default:
                    workAnimator.SetMode(UnitAnimMode.Idle);
                    break;
            }
        }

        public void GatherFishAt(Vector3 waterPoint)
        {
            targetNode = null;
            targetBuilding = null;
            fishingMode = true;
            fishTarget = WaterZone.NearestLandFrom(waterPoint, 3f);
            state = VillagerState.Moving;
            combatTarget = null;
            MoveTo(fishTarget);
        }

        public void GatherFrom(ResourceNode node)
        {
            if (node == null || node.IsDepleted) return;

            targetNode = node;
            targetBuilding = null;
            fishingMode = false;
            state = VillagerState.Moving;
            combatTarget = null;
            MoveTo(node.GatherPosition);
        }

        public void BuildAt(Building building)
        {
            if (building == null) return;

            targetBuilding = building;
            fishingMode = false;
            state = VillagerState.Moving;
            combatTarget = null;
            MoveTo(building.transform.position);
        }

        private void UpdateGathering(float delta)
        {
            if (fishingMode && targetNode == null)
            {
                Stop();
                gatherTimer -= delta;
                if (gatherTimer <= 0f)
                {
                    carriedAmount = data != null ? data.carryCapacity : 10f;
                    carriedType = ResourceType.Food;
                    gatherTimer = 2f;
                    fishingMode = false;
                    state = VillagerState.Returning;
                    dropOffBuilding = FindDropOffBuilding(ResourceType.Food);
                    if (dropOffBuilding != null) MoveTo(dropOffBuilding.transform.position);
                    else DepositDirectly();
                }
                return;
            }

            if (targetNode == null || targetNode.IsDepleted)
            {
                SetIdle();
                return;
            }

            float dist = Vector3.Distance(transform.position, targetNode.GatherPosition);
            if (dist > 2f)
            {
                MoveTo(targetNode.GatherPosition);
                return;
            }

            Stop();
            gatherTimer -= delta;
            if (gatherTimer <= 0f)
            {
                int gathered = targetNode.Gather(Mathf.CeilToInt(data.carryCapacity));
                carriedAmount = gathered;
                carriedType = targetNode.Type;
                gatherTimer = 1f / data.gatherRate;

                if (carriedAmount > 0)
                {
                    state = VillagerState.Returning;
                    dropOffBuilding = FindDropOffBuilding(carriedType);
                    if (dropOffBuilding != null)
                        MoveTo(dropOffBuilding.transform.position);
                    else
                    {
                        DepositDirectly();
                        if (targetNode != null && !targetNode.IsDepleted)
                        {
                            state = VillagerState.Gathering;
                            gatherTimer = 0f;
                        }
                        else
                            SetIdle();
                    }
                }
            }
        }

        private void UpdateReturning(float delta)
        {
            if (dropOffBuilding == null)
            {
                DepositDirectly();
                return;
            }

            float dist = Vector3.Distance(transform.position, dropOffBuilding.transform.position);
            if (dist > 3f)
            {
                MoveTo(dropOffBuilding.transform.position);
                return;
            }

            DepositDirectly();

            if (targetNode != null && !targetNode.IsDepleted)
            {
                state = VillagerState.Gathering;
                MoveTo(targetNode.GatherPosition);
            }
            else
            {
                SetIdle();
            }
        }

        private void UpdateBuilding(float delta)
        {
            if (targetBuilding == null || targetBuilding.IsConstructed)
            {
                SetIdle();
                return;
            }

            float dist = Vector3.Distance(transform.position, targetBuilding.transform.position);
            if (dist > 3f)
            {
                state = VillagerState.Moving;
                MoveTo(targetBuilding.transform.position);
                return;
            }

            Stop();
            state = VillagerState.Building;
            float buildRate = Owner != null && Owner.IsAI ? delta * 1.75f : delta;
            targetBuilding.AddBuildProgress(buildRate);
        }

        private void DepositDirectly()
        {
            if (carriedAmount > 0 && Owner != null)
            {
                int amount = Mathf.RoundToInt(carriedAmount);
                Owner.AddResource(carriedType, amount);
                carriedAmount = 0;
                if (Owner == GameManager.Instance?.HumanPlayer)
                    MobileUI.ShowToast($"+{amount} {ResourceLabel(carriedType)}");
            }
        }

        private static string ResourceLabel(ResourceType type)
        {
            switch (type)
            {
                case ResourceType.Food: return "Yiyecek";
                case ResourceType.Wood: return "Odun";
                case ResourceType.Stone: return "Tas";
                case ResourceType.Gold: return "Altin";
                default: return type.ToString();
            }
        }

        private Building FindDropOffBuilding(ResourceType type)
        {
            var buildings = GameManager.Instance?.AllBuildings;
            if (buildings == null) return null;

            Building nearest = null;
            float nearestDist = float.MaxValue;

            foreach (var building in buildings)
            {
                if (building == null || building.Owner != Owner || !building.IsConstructed)
                    continue;
                if (!building.AcceptsResource(type))
                    continue;

                float dist = Vector3.Distance(transform.position, building.transform.position);
                if (dist < nearestDist)
                {
                    nearestDist = dist;
                    nearest = building;
                }
            }

            return nearest;
        }

        public static string TaskNameForResource(ResourceType type)
        {
            switch (type)
            {
                case ResourceType.Food: return "Yiyecek topluyor";
                case ResourceType.Wood: return "Odun kesiyor";
                case ResourceType.Stone: return "Tas cikariyor";
                case ResourceType.Gold: return "Altin cikariyor";
                default: return "Topluyor";
            }
        }

        private void SetIdle()
        {
            state = VillagerState.Idle;
            targetNode = null;
            targetBuilding = null;
            fishingMode = false;
        }
    }
}
