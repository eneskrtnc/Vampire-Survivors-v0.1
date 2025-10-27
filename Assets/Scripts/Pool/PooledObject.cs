using UnityEngine;

public class PooledObject : MonoBehaviour
{
    public PoolManager OriginPool { get; private set; }
    bool attached = false;
    public bool IsInPool;

    internal void AttachToPool(PoolManager pool)
    {
        OriginPool = pool;
        attached = true;
    }

    public void ReturnToPool()
    {
        if (attached && OriginPool != null)
            OriginPool.Despawn(gameObject);
        else
        {
            Debug.LogWarning("Obje farklı bir havuza ait bu yüzden yok edildi");
            Destroy(gameObject);
        }

    }
}
