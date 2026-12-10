using UnityEngine;

public sealed class SaadShadow : MonoBehaviour, IHittable
{
    private enum Phase { Approach, Windup, Punch, Recover }

    private const int MaxHealth = 8;
    private const float PunchReach = 1.45f;
    private static readonly Color ShadowColor = new Color32(87, 72, 136, 255);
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
        Vector2 offset = player.position - body.position;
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

        float speed = health <= MaxHealth / 2 ? 3.6f : 2.6f;
        float x = body.position.x + facing * speed * Time.fixedDeltaTime;
        x = Mathf.Clamp(x, arena.transform.position.x - 6f, arena.transform.position.x + 6f);
        animationDriver.SetMovement((x - body.position.x) / Time.fixedDeltaTime, 0f, true);
        body.MovePosition(new Vector2(x, spawn.y));
    }

    private void Strike(Vector2 offset)
    {
        SetPhase(Phase.Recover, 0.85f, RecoveryColor);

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
        arena.UpdateBossLabel(health, MaxHealth);
        if (health == 0)
        {
            gameObject.SetActive(false);
            arena.Win();
        }
    }
}
