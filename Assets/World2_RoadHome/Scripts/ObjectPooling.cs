using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ObjectPooling : MonoBehaviour
{
    readonly Dictionary<GameObject, ObjectPool<GameObject>> pools =
        new Dictionary<GameObject, ObjectPool<GameObject>>();
    readonly Dictionary<GameObject, GameObject> prefabOf =
        new Dictionary<GameObject, GameObject>();

    public GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (!pools.TryGetValue(prefab, out ObjectPool<GameObject> pool))
        {
            pool = new ObjectPool<GameObject>(
                () =>
                {
                    GameObject o = Instantiate(prefab, transform);
                    prefabOf[o] = prefab;
                    return o;
                },
                o => o.SetActive(true),
                o => o.SetActive(false),
                o => Destroy(o),
                false, 10, 100);
            pools[prefab] = pool;
        }

        GameObject obj = pool.Get();
        obj.transform.SetPositionAndRotation(position, rotation);
        return obj;
    }

    public void Release(GameObject obj)
    {
        if (prefabOf.TryGetValue(obj, out GameObject prefab) && pools.TryGetValue(prefab, out ObjectPool<GameObject> pool))
            pool.Release(obj);
        else
            Destroy(obj);
    }
}