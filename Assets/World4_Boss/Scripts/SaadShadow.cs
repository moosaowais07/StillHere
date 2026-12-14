using UnityEngine;

public sealed class SaadShadow : MonoBehaviour, IHittable
{
    private enum Phase { Approach, Windup, Punch, Recover }

    private const int MaxHealth = 8;
    private const float PunchReach = 1.45f;
    private static readonly Color ShadowColor = new Color32(150, 125, 220, 255);
    private static readonly Color WindupColor = new Color32(235, 151, 100, 255);
    private static readonly Color RecoveryColor = new Color32(163, 139, 217, 255);

    private ShadowArena arena;
    private Rigidbody2D player;
    private Rigidbody2D body;
    private SpriteRenderer sprite;
    private SaadAnimator animationDriver;
    private Vector2 spawn;
    private Phase phase;
    private int health;
    private int facing;
    private float timeRemaining;
    private float hitCooldown;
    private float jumpCooldown;
    private float jumpTime;
    private float jumpDuration;
    private float jumpStartY;
    private float jumpHeight;

    public void Initialize(ShadowArena encounter, Rigidbody2D target, Rigidbody2D shadowBody,
        SpriteRenderer shadowSprite, SaadAnimator shadowAnimation)
    {
        arena = encounter;
        player = target;
        body = shadowBody;
        sprite = shadowSprite;
        animationDriver = shadowAnimation;
        animationDriver.DriveFromBody = false;
        spawn = transform.position;
        ResetFight();
    }

    public void ResetFight()
    {
        health = MaxHealth;
        hitCooldown = 0f;
        facing = -1;
        body.linearVelocity = Vector2.zero;
        body.position = spawn;
        jumpCooldown = 1.2f;
        jumpTime = 0f;
        sprite.flipX = true;
        SetPhase(Phase.Recover, 0.8f, RecoveryColor);
        arena.UpdateBossLabel(health, MaxHealth);
    }

    private void FixedUpdate()
    {
        if (arena.IsPaused || health == 0)
            return;

        timeRemaining -= Time.fixedDeltaTime;
        hitCooldown -= Time.fixedDeltaTime;
        jumpCooldown -= Time.fixedDeltaTime;
        Vector2 offset = player.position - body.position;
        UpdateJump();
        switch (phase)
        {
            case Phase.Approach:
                Approach(offset);
                break;
            case Phase.Windup when timeRemaining <= 0f:
                animationDriver.PlayPunch();
                SetPhase(Phase.Punch, 0.2f, WindupColor);
                break;
            case Phase.Punch when timeRemaining <= 0f:
                Strike(offset);
                break;
            case Phase.Recover when timeRemaining <= 0f:
                SetPhase(Phase.Approach, 0f, ShadowColor);
                break;
        }
    }

    private void Approach(Vector2 offset)
    {
        if (Mathf.Abs(offset.x) > 0.05f)
            facing = offset.x < 0f ? -1 : 1;
        sprite.flipX = facing < 0;

        if (Mathf.Abs(offset.x) <= 1.1f)
        {
            SetPhase(Phase.Windup, health <= MaxHealth / 2 ? 0.42f : 0.65f, WindupColor);
            return;
        }

        float speed = health <= MaxHealth / 2 ? 4.1f : 2.9f;
        float x = body.position.x + facing * speed * Time.fixedDeltaTime;
        x = Mathf.Clamp(x, arena.transform.position.x - 6f, arena.transform.position.x + 6f);
        animationDriver.SetMovement((x - body.position.x) / Time.fixedDeltaTime, 0f, true);
        if (jumpTime <= 0f && jumpCooldown <= 0f &&
            (Mathf.Abs(offset.y) > 0.55f || Random.value < 0.018f))
            StartJump();

        body.MovePosition(new Vector2(x, body.position.y));
    }

    private void StartJump()
    {
        jumpTime = 0.0001f;
        jumpDuration = 0.7f;
        jumpStartY = body.position.y;
        jumpHeight = 1.15f;
        jumpCooldown = Random.Range(1.4f, 2.5f);
    }

    private void UpdateJump()
    {
        if (jumpTime <= 0f)
            return;

        jumpTime += Time.fixedDeltaTime;
        float progress = Mathf.Clamp01(jumpTime / jumpDuration);
        float y = jumpStartY + Mathf.Sin(progress * Mathf.PI) * jumpHeight;
        body.MovePosition(new Vector2(body.position.x, y));
        if (progress >= 1f)
        {
            jumpTime = 0f;
            body.MovePosition(new Vector2(body.position.x, spawn.y));
        }
    }

    private void Strike(Vector2 offset)
    {
        SetPhase(Phase.Recover, 0.85f, RecoveryColor);

        float retreat = Random.Range(0.65f, 1.25f);
        float retreatX = Mathf.Clamp(body.position.x - facing * retreat,
            arena.transform.position.x - 6f, arena.transform.position.x + 6f);
        body.position = new Vector2(retreatX, body.position.y);

        float distanceAhead = offset.x * facing;
        if (distanceAhead >= -0.15f && distanceAhead <= PunchReach && Mathf.Abs(offset.y) < 0.95f)
            arena.HitPlayer();
    }

    private void SetPhase(Phase next, float duration, Color color)
    {
        phase = next;
        timeRemaining = duration;
        sprite.color = color;
        animationDriver.SetMovement(0f, 0f, true);
    }

    public void Hit()
    {
        if (arena.IsPaused || phase != Phase.Recover || hitCooldown > 0f || health == 0)
            return;

        health--;
        hitCooldown = 0.35f;
        float retreatX = Mathf.Clamp(body.position.x - facing * 0.75f,
            arena.transform.position.x - 6f, arena.transform.position.x + 6f);
        body.position = new Vector2(retreatX, body.position.y);
        arena.UpdateBossLabel(health, MaxHealth);
        if (health == 0)
        {
            // Stay visible: ShadowArena makes the shadow dissolve into light, then shows the end screen.
            sprite.color = Color.white;
            animationDriver.SetMovement(0f, 0f, true);
            arena.Win();
        }
    }
}