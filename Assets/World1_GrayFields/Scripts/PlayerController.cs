using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 2f;
    public float attackRange = 1.5f;

    public float minimumMoveSpeed = 2f;
    public float minimumJumpForce = 1f;
    public float jumpHoldForce = 5f;
    public float maxJumpHoldTime = 0.3f;

    public float HorizontalMoveSpeed => isActiveAndEnabled ? moveInput * moveSpeed : 0f;

    private float jumpHoldTimer;
    private bool isJumping;
    private Rigidbody2D rb;
    private bool isGrounded;
    private MovingPlatform ridingPlatform;
    private float moveInput;
    private SaadAnimator saadAnimator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        saadAnimator = GetComponent<SaadAnimator>();
    }

    void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(
            HorizontalMoveSpeed + (ridingPlatform != null ? ridingPlatform.HorizontalVelocity : 0f),
            rb.linearVelocity.y
        );

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );

            isGrounded = false;
            ridingPlatform = null;
            isJumping = true;
            jumpHoldTimer = 0f;

            AudioManager.Play("Jump");
        }

        if (Input.GetKey(KeyCode.Space) && isJumping)
        {
            if (jumpHoldTimer < maxJumpHoldTime)
            {
                rb.linearVelocity += Vector2.up * jumpHoldForce * Time.deltaTime;
                jumpHoldTimer += Time.deltaTime;
            }
        }

        if (Input.GetKeyUp(KeyCode.Space))
        {
            isJumping = false;
        }

        if (Input.GetKeyDown(KeyCode.J) || Input.GetKeyDown(KeyCode.X))
        {
            Attack();
        }
    }

    void FixedUpdate()
    {
        if (ridingPlatform != null)
            rb.linearVelocityX = HorizontalMoveSpeed + ridingPlatform.HorizontalVelocity;
    }

    void OnDisable()
    {
        ridingPlatform = null;
        isGrounded = false;
        isJumping = false;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        OnCollisionStay2D(collision);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Ground"))
            return;

        isGrounded = true;
        if (!collision.gameObject.TryGetComponent(out MovingPlatform platform))
            return;

        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
            {
                ridingPlatform = platform;
                return;
            }
        }

        if (ridingPlatform == platform)
            ridingPlatform = null;
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (ridingPlatform != null && collision.gameObject == ridingPlatform.gameObject)
            ridingPlatform = null;

        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = false;
    }

    void Attack()
    {
        AudioManager.Play("Punch");

        if (saadAnimator != null) saadAnimator.PlayPunch();

        Collider2D[] enemies = Physics2D.OverlapCircleAll(
            transform.position, attackRange
        );

        foreach (Collider2D enemy in enemies)
        {
            if (enemy.TryGetComponent<IHittable>(out var target))
                target.Hit();

            FogEnemy fog = enemy.GetComponent<FogEnemy>();

            if (fog != null)
                fog.TakeDamage();
        }


        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            attackRange
        );

        foreach (Collider2D hit in hits)
        {
            RainBoss boss = hit.GetComponent<RainBoss>();

            if (boss != null)
            {
                boss.TakeDamage();
            }
        }

    }
}
