using System.Collections.Generic;
using UnityEngine;

public class PooledPieces : MonoBehaviour
{
    public ObjectPooling pool;
    public GameObject piece;
    public float spacing = 4f;
    public float startX = -6f;
    public float endX = 260f;
    public float y = -3.9f;
    public float behindCamera = 14f;
    public float aheadCamera = 24f;

    readonly Dictionary<int, GameObject> active = new Dictionary<int, GameObject>();
    readonly List<int> toRemove = new List<int>();
    Transform cam;

    void Start()
    {
        cam = Camera.main.transform;
    }

    void LateUpdate()
    {
        int maxIndex = Mathf.FloorToInt((endX - startX) / spacing);
        int first = Mathf.Max(0, Mathf.FloorToInt((cam.position.x - behindCamera - startX) / spacing));
        int last = Mathf.Min(maxIndex, Mathf.FloorToInt((cam.position.x + aheadCamera - startX) / spacing));

        toRemove.Clear();
        foreach (KeyValuePair<int, GameObject> kv in active)
        {
            if (kv.Key < first || kv.Key > last) toRemove.Add(kv.Key);
        }
        foreach (int i in toRemove)
        {
            pool.Release(active[i]);
            active.Remove(i);
        }

        for (int i = first; i <= last; i++)
        {
            if (!active.ContainsKey(i))
            {
                Vector3 pos = new Vector3(startX + i * spacing, y, 0f);
                active[i] = pool.Get(piece, pos, Quaternion.identity);
            }
        }
    }
}