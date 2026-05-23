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
            var types = new[] { ResourceType.Food, ResourceType.Wood, ResourceType.Stone, ResourceType.Gold };
            var colors = new Dictionary<ResourceType, Color>
            {
                { ResourceType.Food, new Color(0.2f, 0.8f, 0.2f) },
                { ResourceType.Wood, new Color(0.4f, 0.25f, 0.1f) },
                { ResourceType.Stone, new Color(0.6f, 0.6f, 0.6f) },
                { ResourceType.Gold, new Color(1f, 0.85f, 0.2f) }
            };

            float mapSize = 80f;
            int index = 0;

            foreach (var type in types)
            {
                for (int i = 0; i < countPerType; i++)
                {
                    var obj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    obj.name = $"Resource_{type}_{i}";
                    obj.transform.SetParent(parent);
                    obj.transform.localScale = new Vector3(2f, 1.5f, 2f);

                    float angle = (index * 137.5f) * Mathf.Deg2Rad;
                    float radius = 15f + (index % countPerType) * 8f;
                    obj.transform.position = new Vector3(
                        Mathf.Cos(angle) * radius,
                        0.75f,
                        Mathf.Sin(angle) * radius
                    );

                    var renderer = obj.GetComponent<Renderer>();
                    if (renderer != null)
                        renderer.material.color = colors[type];

                    var node = obj.AddComponent<ResourceNode>();
                    node.Initialize(type, Random.Range(300, 800));
                    RegisterNode(node);
                    index++;
                }
            }
        }
    }
}
