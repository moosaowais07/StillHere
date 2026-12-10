using UnityEngine;

// Drives Saad's movement animations from his Rigidbody and plays punches on request.

//   Speed          (Float)  how fast he's moving left/right
//   VerticalSpeed  (Float)  going up (+) or falling (-)
//   IsGrounded     (Bool)   standing on something
[RequireComponent(typeof(Animator))]
public class SaadAnimator : MonoBehaviour
{
    static readonly int PunchState = Animator.StringToHash("Base Layer.Saad_Punch");

    [Tooltip("Leave empty to use the Rigidbody 2D on this object.")]
    public Rigidbody2D body;

    [Tooltip("Leave empty to use the Sprite Renderer on this object.")]
    public SpriteRenderer sprite;

    [Tooltip("Tick this if the drawing in your sprite sheet faces LEFT instead of right.")]
    public bool artFacesLeft = false;
    public bool DriveFromBody { get; set; } = true;

    Animator animator;
    Collider2D col;
    PlayerController grayFieldsMovement;

    void Awake()
    {
        animator = GetComponent<Animator>();
        if (body == null) body = GetComponent<Rigidbody2D>();
        if (sprite == null) sprite = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        grayFieldsMovement = GetComponent<PlayerController>();
    }

    public void PlayPunch()
    {
        const int baseLayer = 0;
        if (animator.HasState(baseLayer, PunchState))
            animator.Play(PunchState, baseLayer, 0f);
    }

    void Update()
    {
        if (!DriveFromBody || body == null) return;

#if UNITY_6000_0_OR_NEWER
        Vector2 v = body.linearVelocity;
#else
        Vector2 v = body.velocity;
#endif

        // A moving platform can carry Saad even when he is standing still.
        float horizontalSpeed = grayFieldsMovement != null && grayFieldsMovement.isActiveAndEnabled
            ? grayFieldsMovement.HorizontalMoveSpeed
            : v.x;
        SetMovement(horizontalSpeed, v.y, IsGrounded());
    }

    public void SetMovement(float horizontalSpeed, float verticalSpeed, bool grounded)
    {
        animator.SetFloat("Speed", Mathf.Abs(horizontalSpeed));
        animator.SetFloat("VerticalSpeed", verticalSpeed);
        animator.SetBool("IsGrounded", grounded);

        // Face the direction he's moving under his own control.
        if (sprite != null)
        {
            if (horizontalSpeed > 0.05f) sprite.flipX = artFacesLeft;
            else if (horizontalSpeed < -0.05f) sprite.flipX = !artFacesLeft;
        }
    }

    //tests if there is anything solid under feet
    bool IsGrounded()
    {
        if (col == null) return true;
        Bounds b = col.bounds;
        Vector2 feet = new Vector2(b.center.x, b.min.y - 0.05f);
        Vector2 size = new Vector2(b.size.x * 0.9f, 0.1f);
        foreach (Collider2D hit in Physics2D.OverlapBoxAll(feet, size, 0f))
        {
            if (hit != col && !hit.isTrigger) return true;
        }
        return false;
    }
}
