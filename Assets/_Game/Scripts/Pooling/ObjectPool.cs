using System.Collections.Generic;
using UnityEngine;

namespace MathMonsterAdventure.Pooling
{
    /// <summary>
    /// Simple, beginner-friendly object pool that reuses GameObjects
    /// (such as reward stars and floating score text) instead of repeatedly
    /// calling Instantiate and Destroy during gameplay.
    /// </summary>
    public class ObjectPool : MonoBehaviour
    {
        [SerializeField] private GameObject prefab;
        [SerializeField] private int initialSize = 8;
        [SerializeField] private Transform poolParent;

        private readonly Queue<GameObject> availableObjects = new Queue<GameObject>();

        public int AvailableCount => availableObjects.Count;

        private void Awake()
        {
            if (poolParent == null)
            {
                poolParent = transform;
            }

            PrewarmPool();
        }

        /// <summary>
        /// Creates the starting batch of inactive objects before gameplay begins.
        /// </summary>
        private void PrewarmPool()
        {
            if (prefab == null)
            {
                Debug.LogWarning($"ObjectPool on '{name}' is missing its prefab reference.");
                return;
            }

            for (int i = 0; i < initialSize; i++)
            {
                GameObject obj = CreateNewPooledObject();
                obj.SetActive(false);
                availableObjects.Enqueue(obj);
            }
        }

        private GameObject CreateNewPooledObject()
        {
            GameObject obj = Instantiate(prefab, poolParent);
            PooledObject marker = obj.GetComponent<PooledObject>();
            if (marker == null)
            {
                marker = obj.AddComponent<PooledObject>();
            }
            marker.SetOwnerPool(this);
            return obj;
        }

        /// <summary>
        /// Gets an object from the pool, places it at the requested position, and enables it.
        /// </summary>
        public GameObject GetObject(Vector3 worldPosition, Transform parentOverride = null)
        {
            if (prefab == null)
            {
                return null;
            }

            GameObject obj = availableObjects.Count > 0
                ? availableObjects.Dequeue()
                : CreateNewPooledObject();

            if (parentOverride != null)
            {
                obj.transform.SetParent(parentOverride, false);
            }
            else if (poolParent != null)
            {
                obj.transform.SetParent(poolParent, false);
            }

            obj.transform.position = worldPosition;
            obj.SetActive(true);
            return obj;
        }

        /// <summary>
        /// Disables the object and places it back in the queue for future reuse.
        /// </summary>
        public void ReturnObject(GameObject obj)
        {
            if (obj == null)
            {
                return;
            }

            obj.SetActive(false);

            if (poolParent != null && obj.transform.parent != poolParent)
            {
                obj.transform.SetParent(poolParent, false);
            }

            if (!availableObjects.Contains(obj))
            {
                availableObjects.Enqueue(obj);
            }
        }
    }
}
