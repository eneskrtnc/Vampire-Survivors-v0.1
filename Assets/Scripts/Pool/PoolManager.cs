using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    public GameObject prefab;
    public int initialSize;
    [SerializeField] private int maxSize;
    int totalCreated = 0;
    readonly Queue<PooledObject> queue = new Queue<PooledObject>();
    public Transform container;
    void Awake()
    {
        if (!container)
            container = transform;
        if (!prefab)
        {
            Debug.LogWarning("Prefab atanmadı");
            return;
        }
        if (maxSize > 0 && initialSize > maxSize)
            Debug.LogWarning("prewarm sayısı maxsize'dan büyük");

        Prewarm(initialSize);
    }
    void Prewarm(int count)
    {
        for (int i = 0; i < count; i++)
            EnqueueNewInstance();
    }
    public void Despawn(GameObject go)
    {
        if (!go) return;

        var po = go.GetComponent<PooledObject>();
        if (!po || po.OriginPool != this)
        {
            go.SetActive(false);
            Debug.LogWarning("Obje farklı bir havuza ait");
            po.OriginPool.Despawn(go);
            return;
        }


        if (po.IsInPool)
        {
            Debug.LogWarning("zaten poolda tekrardan sıraya alma");
            return;
        }
        else
        {
            go.SetActive(false);
            go.transform.SetParent(container, false);
            queue.Enqueue(po);
            po.IsInPool = true;
        }
    }
    public GameObject Spawn(Vector2 pos, Quaternion rot, Transform parent = null)
    {
        if (queue.Count == 0)
        {
            var created = EnqueueNewInstance();
            if (!created)
            {
                Debug.LogWarning("Havuz tükendi ve maxSize'a ulaşıldı");
                return null;
            }
        }

        var po = queue.Dequeue();
        po.IsInPool = false;
        var go = po.gameObject;
        if (parent)
            go.transform.SetParent(parent, false);
        go.transform.SetPositionAndRotation(pos, rot);
        go.SetActive(true);
        return go;
    }

    PooledObject EnqueueNewInstance()
    {
        if (maxSize > 0 && totalCreated >= maxSize)
            return null;

        var go = Instantiate(prefab, container, false);
        go.SetActive(false);
        var po = go.GetComponent<PooledObject>();
        if (!po)
            po = go.AddComponent<PooledObject>();
        po.AttachToPool(this);

        totalCreated++;
        queue.Enqueue(po);
        po.IsInPool = true;
        return po;
    }
}
