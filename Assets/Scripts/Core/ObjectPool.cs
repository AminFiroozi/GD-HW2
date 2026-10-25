using System.Collections.Generic;
using UnityEngine;

namespace Game.Core
{
    public class ObjectPool<T> where T : Component
    {
        private readonly T prefab;
        private readonly Transform parent;
        private readonly Queue<T> inactive = new Queue<T>();

        public ObjectPool(T prefab, Transform parent, int prewarmCount = 0)
        {
            this.prefab = prefab;
            this.parent = parent;

            for (int i = 0; i < prewarmCount; i++)
            {
                T instance = CreateInstance();
                instance.gameObject.SetActive(false);
                inactive.Enqueue(instance);
            }
        }

        public T Get()
        {
            T instance = inactive.Count > 0 ? inactive.Dequeue() : CreateInstance();
            instance.gameObject.SetActive(true);
            return instance;
        }

        public void Release(T instance)
        {
            instance.gameObject.SetActive(false);
            inactive.Enqueue(instance);
        }

        private T CreateInstance()
        {
            return Object.Instantiate(prefab, parent);
        }
    }
}
