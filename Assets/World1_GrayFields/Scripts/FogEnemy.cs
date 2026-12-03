
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class FogEnemy : MonoBehaviour
{
    public int health = 2;
    public float damageCooldown = 1f;

    public float moveSpeed = 1.5f;
    public float patrolDistance = 2f;

    [SerializeField, Min(0f)] private float detectionRadius = 5f;
    [SerializeField, Min(0f)] private float chaseSpeed = 2.5f;
    [SerializeField, Min(0f)] private float chaseDistanceFromSpawn = 4f;
    [SerializeField] private Material particleMaterial;

    private float nextDamageTime = 0f;
    private Rigidbody2D body;
    private Transform player;
    private Vector2 startPosition;
    private bool movingRight = true;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        startPosition = body.position;
    }

    private void Start()
    {
        if (particleMaterial != null)
            GrayFields.EnemyParticles.CreateTrail(transform, particleMaterial, storm: false);

        GrayFields.PlayerHealth playerHealth = FindFirstObjectByType<GrayFields.PlayerHealth>();
        if (playerHealth != null)
            player = playerHealth.transform;
    }

    private void FixedUpdate()
    {
        if (player != null)
        {
            Vector2 playerPosition = player.position;
            float distanceFromSpawn = Mathf.Abs(playerPosition.x - startPosition.x);
            if (distanceFromSpawn <= chaseDistanceFromSpawn &&
                (playerPosition - body.position).sqrMagnitude <= detectionRadius * detectionRadius)
            {
                MoveTowards(new Vector2(playerPosition.x, startPosition.y), chaseSpeed);
                return;
            }
        }

        float targetX = startPosition.x + (movingRight ? patrolDistance : -patrolDistance);
        Vector2 target = new Vector2(targetX, startPosition.y);
        if (MoveTowards(target, moveSpeed) == target)
            movingRight = !movingRight;
    }

    private Vector2 MoveTowards(Vector2 target, float speed)
    {
        Vector2 nextPosition = Vector2.MoveTowards(body.position, target, speed * Time.fixedDeltaTime);
        body.MovePosition(nextPosition);
        return nextPosition;
    }

    public void TakeDamage()
    {
        if (health <= 0)
            return;

        health = health - 1;
        if (particleMaterial != null)
            GrayFields.EnemyParticles.PlayBurst(transform.position, particleMaterial, storm: false, defeated: health <= 0);

        Debug.Log("Fog enemy hit! Health left: " + health);

        if (health <= 0)
        {
            Debug.Log("Fog enemy defeated!");
            Destroy(gameObject);
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (Time.time < nextDamageTime)
        {
            return;
        }

        GrayFields.PlayerHealth player = other.GetComponent<GrayFields.PlayerHealth>();

        if (player != null)
        {
            player.TakeDamage();
            nextDamageTime = Time.time + damageCooldown;
        }
    }
}
