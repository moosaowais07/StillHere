using UnityEngine;

public class CarEnemy : MonoBehaviour
{
    public float speed = 9f;
    public float despawnBehindPlayer = 25f;
    public float lifetime = 120f;

    [HideInInspector] public float despawnX = -9999f;
    [HideInInspector] public ObjectPooling pool;

    Transform player;
    float age;

    void OnEnable()
    {
        age = 0f;
        despawnX = -9999f;
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        age += Time.deltaTime;
        transform.Translate(Vector3.left * speed * Time.deltaTime, Space.World);

        if (age > lifetime || transform.position.x < despawnX ||
            (player != null && transform.position.x < player.position.x - despawnBehindPlayer))
            Despawn();
    }

    void OnTriggerStay2D(Collider2D other)
    {
        PlayerHealth health = other.GetComponent<PlayerHealth>();
        if (health != null) health.TakeHit();
    }

    public void Despawn()
    {
        if (!gameObject.activeInHierarchy) return;
        if (pool != null) pool.Release(gameObject);
        else Destroy(gameObject);
    }
}
