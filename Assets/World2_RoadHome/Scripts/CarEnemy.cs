using UnityEditor.EditorTools;
using UnityEngine;

public class CarEnemy : MonoBehaviour
{
    public float speed = 9f;
    public float despawnBehindPlayer = 25f;

    public float lifetime = 60f;

    [HideInInspector] public float despawnX = -9999f;

    [HideInInspector] public ObjectPooling pool;

    Transform player;

    void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) player = p.transform;
        Destroy(gameObject, 120f);
    }

    void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime, Space.World);

        if (transform.position.x < despawnX) { Destroy(gameObject); return; }

        if (player != null && transform.position.x < player.position.x - despawnBehindPlayer)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        PlayerHealth health = other.GetComponent<PlayerHealth>();
        if (health != null) health.TakeHit();
    }

    public void Despawn()
    {
        if (pool != null) pool.Release(gameObject);
        else Destroy(gameObject);
    }
}