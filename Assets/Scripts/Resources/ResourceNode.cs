using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Data;

namespace EmpiresRTS.Resources
{
    public class ResourceNode : MonoBehaviour
    {
        [SerializeField] private ResourceType resourceType;
        [SerializeField] private int totalAmount = 500;
        [SerializeField] private int remainingAmount = 500;

        public ResourceType Type => resourceType;
        public int Remaining => remainingAmount;
        public bool IsDepleted => remainingAmount <= 0;
        public Vector3 GatherPosition => transform.position + gatherOffset;

        [SerializeField] private Vector3 gatherOffset = Vector3.zero;

        private void Awake()
        {
            remainingAmount = totalAmount;
        }

        public int Gather(int requested)
        {
            if (IsDepleted) return 0;

            int gathered = Mathf.Min(requested, remainingAmount);
            remainingAmount -= gathered;

            if (IsDepleted)
                gameObject.SetActive(false);

            return gathered;
        }

        public void Initialize(ResourceType type, int amount)
        {
            resourceType = type;
            totalAmount = amount;
            remainingAmount = amount;
            gatherOffset = type == ResourceType.Wood
                ? new Vector3(0, 0, 1.2f)
                : Vector3.zero;
            gameObject.SetActive(true);
        }
    }
}
