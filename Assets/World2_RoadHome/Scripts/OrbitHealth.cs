using System.Collections.Generic;
using UnityEngine;

public class OrbitHealth : MonoBehaviour
{
    public GameObject orbPrefab;
    public GameObject releasedOrbPrefab;
    public float radius = 1.1f;
    public float speed = 90f;
    public float squash = 0.7f;

    PlayerHealth health;
    Collider2D col;
    List<Transform> orbs = new List<Transform>();
    List<float> angles = new List<float>();
    float baseAngle;

    void Start()
    {
        health = GetComponent<PlayerHealth>();
        col = GetComponent<Collider2D>();

        for (int i = 0; i < health.maxOrbs; i++)
        {
            orbs.Add(Instantiate(orbPrefab).transform);
            angles.Add(i * 360f / health.maxOrbs);
        }
    }

    void Update()
    {
        baseAngle += speed * Time.deltaTime;

        while (orbs.Count > health.currentOrbs && orbs.Count > 0)
        {
            int last = orbs.Count - 1;
            if (releasedOrbPrefab != null)
                Instantiate(releasedOrbPrefab, orbs[last].position, Quaternion.identity);
            Destroy(orbs[last].gameObject);
            orbs.RemoveAt(last);
            angles.RemoveAt(last);
        }

        Vector3 center = col.bounds.center;

        for (int i = 0; i < orbs.Count; i++)
        {
            float desired = baseAngle + i * 360f / orbs.Count;
            angles[i] = Mathf.LerpAngle(angles[i], desired, 5f * Time.deltaTime);

            float rad = angles[i] * Mathf.Deg2Rad;
            orbs[i].position = center + new Vector3(Mathf.Cos(rad) * radius,
                                                    Mathf.Sin(rad) * radius * squash, 0f);
        }
    }
}