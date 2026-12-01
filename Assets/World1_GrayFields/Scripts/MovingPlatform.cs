
using UnityEngine;

[DefaultExecutionOrder(-10)]
public class MovingPlatform : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;

    [SerializeField, Min(0f)] private float synchronizedLegDuration;
    [SerializeField, Min(0f)] private float synchronizedStartDelay;

    public bool CarriesPlayer => synchronizedLegDuration > 0f;
    public float HorizontalVelocity { get; private set; }

    private Rigidbody2D rb;
    private Vector2 target;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (pointB != null)
            target = pointB.position;
    }

    void FixedUpdate()
    {
        if (pointA == null || pointB == null)
            return;

        if (CarriesPlayer)
        {
            float cycleTime = Mathf.Repeat(Time.fixedTime - synchronizedStartDelay, 2f * synchronizedLegDuration);
            bool returning = cycleTime >= synchronizedLegDuration;
            float elapsed = returning ? cycleTime - synchronizedLegDuration : cycleTime;
            Vector2 from = returning ? pointB.position : pointA.position;
            Vector2 to = returning ? pointA.position : pointB.position;
            Vector2 next = Vector2.MoveTowards(from, to, speed * elapsed);
            HorizontalVelocity = (next.x - rb.position.x) / Time.fixedDeltaTime;
            rb.MovePosition(next);
            return;
        }

        Vector2 newPosition = Vector2.MoveTowards(rb.position,target,speed * Time.fixedDeltaTime);
        rb.MovePosition(newPosition);

        if (Vector2.Distance(newPosition, target) < 0.05f)
        {
            if (target == (Vector2)pointB.position)
                target = pointA.position;
            else
                target = pointB.position;
        }
    }
}
