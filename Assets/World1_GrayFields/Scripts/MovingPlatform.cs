
using UnityEngine;

[DefaultExecutionOrder(-10)]
public class MovingPlatform : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;

    [SerializeField, Min(0f)] private float synchronizedLegDuration;
    [SerializeField, Min(0f)] private float synchronizedStartDelay;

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
        {
            HorizontalVelocity = 0f;
            return;
        }

        Vector2 nextPosition;
        if (synchronizedLegDuration > 0f)
        {
            float cycleTime = Mathf.Repeat(Time.fixedTime - synchronizedStartDelay, 2f * synchronizedLegDuration);
            bool returning = cycleTime >= synchronizedLegDuration;
            float elapsed = returning ? cycleTime - synchronizedLegDuration : cycleTime;
            Vector2 from = returning ? pointB.position : pointA.position;
            Vector2 to = returning ? pointA.position : pointB.position;
            nextPosition = Vector2.MoveTowards(from, to, speed * elapsed);
        }
        else
        {
            nextPosition = Vector2.MoveTowards(rb.position, target, speed * Time.fixedDeltaTime);
            if (Vector2.Distance(nextPosition, target) < 0.05f)
                target = target == (Vector2)pointB.position ? pointA.position : pointB.position;
        }

        HorizontalVelocity = (nextPosition.x - rb.position.x) / Time.fixedDeltaTime;
        rb.MovePosition(nextPosition);
    }
}
