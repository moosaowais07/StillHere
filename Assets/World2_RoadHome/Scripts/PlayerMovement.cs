using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 8f;
    public Transform groundCheck;
    public LayerMask groundsLayer;

    Rigidbody2D rb;
    Animator anim;
    Collider2D col;
    SpriteRenderer sr;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        col = GetComponent<Collider2D>();
    }

    void Update()
    {
        float move = 0f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) move = -1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) move = 1f;

        rb.linearVelocity = new Vector2(move * speed, rb.linearVelocity.y);

        Vector2 feet = new Vector2(col.bounds.center.x, col.bounds.min.y);
        bool isGrounded = false;
        Collider2D[] hits = Physics2D.OverlapCircleAll(feet, 0.15f, groundsLayer);
        foreach (Collider2D h in hits)
        {
            if (h.isTrigger) continue;
            if (h.transform == transform || h.transform.IsChildOf(transform)) continue;
            isGrounded = true;
            break;
        }

        if (isGrounded && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            AudioManager.Play("Jump");
        }

        if (move != 0f) sr.flipX = move < 0f;

        if (anim != null)
        {
            anim.SetFloat("Speed", Mathf.Abs(move));
            anim.SetBool("Grounded", isGrounded);
        }
    }
}