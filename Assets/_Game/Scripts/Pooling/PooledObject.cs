using UnityEngine;

namespace MathMonsterAdventure.Pooling
{
    /// <summary>
    /// Attached automatically to objects managed by an ObjectPool.
    /// Allows an effect to return itself to the pool without being destroyed.
    /// </summary>
    public class PooledObject : MonoBehaviour
    {
        private ObjectPool ownerPool;

        public void SetOwnerPool(ObjectPool pool)
        {
            ownerPool = pool;
        }

        public void ReturnToPool()
        {
            if (ownerPool != null)
            {
                ownerPool.ReturnObject(gameObject);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}
