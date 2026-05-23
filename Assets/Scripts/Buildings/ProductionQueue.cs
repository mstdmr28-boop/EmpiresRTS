using System.Collections.Generic;
using UnityEngine;
using EmpiresRTS.Core;
using EmpiresRTS.Data;

namespace EmpiresRTS.Buildings
{
    public class ProductionQueue
    {
        private readonly Queue<UnitData> queue = new Queue<UnitData>();
        private UnitData current;
        private float progress;

        public bool IsProducing => current != null;
        public UnitData Current => current;
        public float Progress => current != null ? progress / current.trainTime : 0f;
        public int QueueCount => queue.Count;

        public void Enqueue(UnitData unitData) => queue.Enqueue(unitData);

        public bool Tick(float delta, out UnitData completed)
        {
            completed = null;
            if (current == null && queue.Count > 0)
            {
                current = queue.Dequeue();
                progress = 0f;
            }

            if (current == null) return false;

            progress += delta;
            if (progress >= current.trainTime)
            {
                completed = current;
                current = null;
                progress = 0f;
                return true;
            }

            return false;
        }

        public void Clear()
        {
            queue.Clear();
            current = null;
            progress = 0f;
        }
    }
}
