using System.Collections.Generic;
using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Data;

namespace EmpiresRTS.Resources
{
    public class ResourceManager : MonoBehaviour
    {
        public static ResourceManager Instance { get; private set; }

        private readonly List<ResourceNode> nodes = new List<ResourceNode>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void RegisterNode(ResourceNode node)
        {
            if (!nodes.Contains(node))
                nodes.Add(node);
        }

        public ResourceNode FindNearestNode(Vector3 position, ResourceType type, float maxDistance = 100f)
        {
            ResourceNode nearest = null;
            float nearestDist = maxDistance;

            foreach (var node in nodes)
            {
                if (node == null || node.IsDepleted || node.Type != type)
                    continue;

                float dist = Vector3.Distance(position, node.GatherPosition);
                if (dist < nearestDist)
                {
                    nearestDist = dist;
                    nearest = node;
                }
            }

            return nearest;
        }

        public void SpawnResourceNodes(Transform parent, int countPerType = 5)
        {
            SpawnFoodNodes(parent, countPerType);
            SpawnWoodNodes(parent, countPerType);
            SpawnStoneNodes(parent, countPerType);
            SpawnGoldNodes(parent, countPerType);
        }

        private void SpawnFoodNodes(Transform parent, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Vector3 pos = RandomPosition();
                var bush = MapVisualGenerator.CreateBerryBush(parent, pos);
                var node = bush.AddComponent<ResourceNode>();
                node.Initialize(ResourceType.Food, Random.Range(300, 600));
                RegisterNode(node);
            }
        }

        private void SpawnWoodNodes(Transform parent, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Vector3 pos = RandomPosition();
                var tree = MapVisualGenerator.CreateTree(parent, pos);
                var node = tree.AddComponent<ResourceNode>();
                node.Initialize(ResourceType.Wood, Random.Range(400, 800));
                RegisterNode(node);
            }
        }

        private void SpawnStoneNodes(Transform parent, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Vector3 pos = RandomPosition();
                var quarry = MapVisualGenerator.CreateStoneQuarry(parent, pos);
                var node = quarry.AddComponent<ResourceNode>();
                node.Initialize(ResourceType.Stone, Random.Range(350, 700));
                RegisterNode(node);
            }
        }

        private void SpawnGoldNodes(Transform parent, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Vector3 pos = RandomPosition();
                var mine = MapVisualGenerator.CreateGoldMine(parent, pos);
                var node = mine.AddComponent<ResourceNode>();
                node.Initialize(ResourceType.Gold, Random.Range(500, 900));
                RegisterNode(node);
            }
        }

        public void SpawnMountainWood(Transform parent, int count = 28)
        {
            float inner = MapSettings.PlayableRadius - MapSettings.MountainSafeMargin - 6f;
            float outer = MapSettings.PlayableRadius - 4f;

            for (int i = 0; i < count; i++)
            {
                for (int attempt = 0; attempt < 12; attempt++)
                {
                    float a = Random.Range(0f, 360f) * Mathf.Deg2Rad;
                    float dist = Random.Range(inner, outer);
                    var pos = new Vector3(Mathf.Cos(a) * dist, 0f, Mathf.Sin(a) * dist);
                    if (!MapPlacementValidator.IsValidResourceSpawn(pos))
                        continue;

                    var tree = MapVisualGenerator.CreateTree(parent, pos);
                    var node = tree.AddComponent<ResourceNode>();
                    node.Initialize(ResourceType.Wood, Random.Range(350, 650));
                    RegisterNode(node);
                    break;
                }
            }
        }

        private static Vector3 RandomPosition()
        {
            return MapPlacementValidator.RandomLandPosition(8f);
        }
    }
}
