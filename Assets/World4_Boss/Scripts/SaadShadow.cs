using System.Collections.Generic;
using UnityEngine;

// Saad's Shadow: the World 4 boss. A state machine with these states:
//   Approach   - walks towards Saad, copies his jumps, and picks an attack
//   Windup     - orange: about to punch (when close)
//   Punch      - the punch itself
//   DashWindup - red: about to charge across the arena (from further away)
//   Dash       - charges in a straight line. Jump over it or stand on a ledge.
//                If it crashes into the arena wall it is dazed (gold) for a long time.
//   SlamWindup - blue: about to leap and slam the floor (only at half health or below)
//   Slam       - in the air; on landing it sends shockwaves along the floor.
//                Jump over them or stand on a side ledge.
//   Recover    - light purple (or gold when dazed): the ONLY time Saad can hurt it
// Below half health it moves faster, attacks more often, has shorter recovery
// windows, and sometimes fakes a punch.
public sealed class SaadShadow : MonoBehaviour, IHittable
{
    private enum Phase { Approach, Windup, Punch, Recover, DashWindup, Dash, SlamWindup, Slam }

    private const int MaxHealth = 10;
    private const float PunchReach = 1.45f;
    private const float ArenaHalfWidth = 6f;

    // Dash
    private const float DashSpeed = 11f;
    private const float DashMaxDistance = 8f;
    private const float DashMinRange = 2.5f;      // only dashes when Saad is at least this far away

    // Shockwaves
    private const float WaveSpeed = 6.5f;
    private const float WaveYOffset = -0.75f;     // how far below the shadow's centre the floor is
    private const float FloorTolerance = 0.45f;   // Saad is safe if he is this much higher than the floor level

    private static readonly Color ShadowColor = new Color32(150, 125, 220, 255);
    private static readonly Color WindupColor = new Color32(235, 151, 100, 255);
    private static readonly Color RecoveryColor = new Color32(190, 165, 255, 255);
    private static readonly Color DashColor = new Color32(230, 70, 95, 255);
    private static readonly Color SlamColor = new Color32(110, 200, 255, 255);
    private static readonly Color DazedColor = new Color32(215, 180, 110, 255);
    private static readonly Color WaveColor = new Color32(200, 170, 255, 220);

    [Header("Effects (optional - plain shapes are used if these are empty)")]
    [Tooltip("An animated shockwave. It is moved along the floor and flipped for the left-hand wave.")]
    [SerializeField] private GameObject wavePrefab;
    [Tooltip("A dust or impact effect played where the shadow lands after a slam.")]
    [SerializeField] private GameObject slamDustPrefab;
    [Tooltip("How long the landing dust stays before it is removed.")]
    [SerializeField] private float slamDustLifetime = 1f;

    [Header("Sounds (names from the AudioManager's Sounds list; leave empty for none)")]
    [SerializeField] private string punchSound = "Punch";
    [SerializeField] private string jumpSound = "Jump";
    [SerializeField] private string footstepSound = "Footstep";
    [SerializeField] private string dashSound = "ShadowDash";
    [SerializeField] private string slamSound = "ShadowSlam";
    [Tooltip("Played when the dash crashes into the arena wall.")]
    [SerializeField] private string wallCrashSound = "ShadowSlam";
    [Tooltip("How loud the shadow's sounds are compared to Saad's (so you can tell them apart).")]
    [Range(0f, 1f)][SerializeField] private float shadowVolume = 0.7f;
    [SerializeField] private float stepInterval = 0.32f;

    private static Sprite square;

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
    private float attackCooldown;     // time until it can dash or slam again
    private float mirrorJumpDelay = -1f;
    private float dashTravelled;
    private bool dashHitPlayer;
    private float baseAlpha = 1f;
    private float stepTimer;     // the see-through amount set on the prefab's Sprite Renderer

    private readonly List<Transform> waves = new List<Transform>();
    private readonly List<int> waveDirections = new List<int>();

    private bool Enraged => health <= MaxHealth / 2;
    private float MinX => arena.transform.position.x - ArenaHalfWidth;
    private float MaxX => arena.transform.position.x + ArenaHalfWidth;

    public void Initialize(ShadowArena encounter, Rigidbody2D target, Rigidbody2D shadowBody,
        SpriteRenderer shadowSprite, SaadAnimator shadowAnimation)
    {
        arena = encounter;
        player = target;
        body = shadowBody;
        sprite = shadowSprite;
        animationDriver = shadowAnimation;
        animationDriver.DriveFromBody = false;
        baseAlpha = sprite.color.a;   // keep the prefab's transparency in every phase
        spawn = transform.position;
        ResetFight();
    }

    public void ResetFight()
    {
        ClearWaves();
        health = MaxHealth;
        hitCooldown = 0f;
        facing = -1;
        body.linearVelocity = Vector2.zero;
        body.position = spawn;
        jumpCooldown = 1.2f;
        jumpTime = 0f;
        attackCooldown = 2f;
        mirrorJumpDelay = -1f;
        sprite.flipX = true;
        SetPhase(Phase.Recover, 0.8f, RecoveryColor);
        arena.UpdateBossLabel(health, MaxHealth);
    }

    private void FixedUpdate()
    {
        if (arena == null || arena.IsPaused || health == 0)
            return;

        float dt = Time.fixedDeltaTime;
        timeRemaining -= dt;
        hitCooldown -= dt;
        jumpCooldown -= dt;
        attackCooldown -= dt;

        Vector2 offset = player.position - body.position;
        UpdateJump();
        if (UpdateWaves(dt))
            return; // Saad was hit by a shockwave; the arena may have reset the fight

        switch (phase)
        {
            case Phase.Approach:
                Approach(offset, dt);
                break;

            case Phase.Windup when timeRemaining <= 0f:
                if (Enraged && Random.value < 0.25f)
                {
                    Feint();
                    break;
                }
                animationDriver.PlayPunch();
                PlaySound(punchSound);
                SetPhase(Phase.Punch, 0.2f, WindupColor);
                break;

            case Phase.Punch when timeRemaining <= 0f:
                Strike(offset);
                break;

            case Phase.Recover when timeRemaining <= 0f:
                SetPhase(Phase.Approach, 0f, ShadowColor);
                break;

            case Phase.DashWindup when timeRemaining <= 0f:
                StartDash();
                break;

            case Phase.Dash:
                UpdateDash(dt);
                break;

            case Phase.SlamWindup when timeRemaining <= 0f:
                StartJump(1.8f, 0.6f);
                phase = Phase.Slam;
                break;

            case Phase.Slam when jumpTime <= 0f:
                LandSlam();
                break;
        }
    }

    // ---------- Approach: chase, copy jumps, choose an attack ----------

    private void Approach(Vector2 offset, float dt)
    {
        if (Mathf.Abs(offset.x) > 0.05f)
            facing = offset.x < 0f ? -1 : 1;
        sprite.flipX = facing < 0;

        float distance = Mathf.Abs(offset.x);

        // Slam: only when badly hurt (half health or less), at any distance.
        float slamChance = 0.6f;
        if (Enraged && attackCooldown <= 0f && jumpTime <= 0f && Random.value < slamChance)
        {
            SetPhase(Phase.SlamWindup, 0.55f, SlamColor);
            attackCooldown = Enraged ? Random.Range(1.6f, 2.4f) : Random.Range(2.2f, 3.2f);
            return;
        }

        // Close: punch.
        if (distance <= 1.1f)
        {
            SetPhase(Phase.Windup, Enraged ? 0.42f : 0.65f, WindupColor);
            return;
        }

        // Further away: dash.
        if (attackCooldown <= 0f && jumpTime <= 0f && distance >= DashMinRange)
        {
            SetPhase(Phase.DashWindup, Enraged ? 0.45f : 0.6f, DashColor);
            attackCooldown = Enraged ? Random.Range(1.6f, 2.4f) : Random.Range(2.2f, 3.2f);
            return;
        }

        // It's a reflection: when Saad jumps, it jumps a moment later.
        if (mirrorJumpDelay < 0f && jumpTime <= 0f && player.linearVelocity.y > 3f)
            mirrorJumpDelay = 0.25f;
        if (mirrorJumpDelay >= 0f)
        {
            mirrorJumpDelay -= dt;
            if (mirrorJumpDelay < 0f)
            {
                mirrorJumpDelay = -1f;
                if (jumpTime <= 0f)
                    StartJump(1.15f, 0.7f);
            }
        }

        // Also jumps to reach Saad on a ledge, and now and then at random.
        if (jumpTime <= 0f && jumpCooldown <= 0f &&
            (Mathf.Abs(offset.y) > 0.55f || Random.value < 0.018f))
            StartJump(1.15f, 0.7f);

        float speed = Enraged ? 4.1f : 2.9f;
        float x = Mathf.Clamp(body.position.x + facing * speed * dt, MinX, MaxX);
        animationDriver.SetMovement((x - body.position.x) / dt, 0f, true);
        body.MovePosition(new Vector2(x, body.position.y));

        // Footsteps while walking on the floor (faster steps when it moves faster).
        bool walking = Mathf.Abs(x - body.position.x) > 0.0001f && jumpTime <= 0f;
        if (walking)
        {
            stepTimer -= dt;
            if (stepTimer <= 0f)
            {
                PlaySound(footstepSound);
                stepTimer = stepInterval * (2.9f / speed);
            }
        }
        else
        {
            stepTimer = 0f;
        }
    }

    private void StartJump(float height, float duration)
    {
        jumpTime = 0.0001f;
        jumpDuration = duration;
        jumpStartY = body.position.y;
        jumpHeight = height;
        jumpCooldown = Random.Range(1.4f, 2.5f);
        PlaySound(jumpSound);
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

    // ---------- Punch ----------

    private void Feint()
    {
        // Fakes the punch and hops back instead, so players can't just mash punch.
        float retreatX = Mathf.Clamp(body.position.x - facing * 1.2f, MinX, MaxX);
        body.position = new Vector2(retreatX, body.position.y);
        SetPhase(Phase.Approach, 0f, ShadowColor);
    }

    private void Strike(Vector2 offset)
    {
        SetPhase(Phase.Recover, Enraged ? 0.65f : 0.85f, RecoveryColor);

        float retreat = Random.Range(0.65f, 1.25f);
        float retreatX = Mathf.Clamp(body.position.x - facing * retreat, MinX, MaxX);
        body.position = new Vector2(retreatX, body.position.y);

        float distanceAhead = offset.x * facing;
        if (distanceAhead >= -0.15f && distanceAhead <= PunchReach && Mathf.Abs(offset.y) < 0.95f)
            arena.HitPlayer();
    }

    // ---------- Dash ----------

    private void StartDash()
    {
        facing = player.position.x < body.position.x ? -1 : 1;
        sprite.flipX = facing < 0;
        dashTravelled = 0f;
        dashHitPlayer = false;
        phase = Phase.Dash;
        sprite.color = Tint(DashColor);
        PlaySound(dashSound);
    }

    private void UpdateDash(float dt)
    {
        float step = DashSpeed * dt;
        float targetX = body.position.x + facing * step;
        bool hitWall = targetX <= MinX || targetX >= MaxX;
        targetX = Mathf.Clamp(targetX, MinX, MaxX);

        body.MovePosition(new Vector2(targetX, body.position.y));
        dashTravelled += step;
        animationDriver.SetMovement(facing * DashSpeed, 0f, true);

        // Hits Saad only if he's on the floor near it. Jumping over it or standing on a ledge is safe.
        Vector2 toPlayer = player.position - new Vector2(targetX, body.position.y);
        if (!dashHitPlayer && Mathf.Abs(toPlayer.x) < 0.7f && Mathf.Abs(toPlayer.y) < FloorTolerance + 0.15f)
        {
            dashHitPlayer = true;
            arena.HitPlayer();
            return; // the arena may have reset the fight
        }

        if (hitWall)
        {
            // Crashed into the arena wall: dazed for a long time. Luring it into a wall is the best way to beat it.
            PlaySound(wallCrashSound);
            SetPhase(Phase.Recover, Enraged ? 1.4f : 1.8f, DazedColor);
            return;
        }

        if (dashTravelled >= DashMaxDistance)
            SetPhase(Phase.Recover, Enraged ? 0.55f : 0.7f, RecoveryColor);
    }

    // ---------- Slam and shockwaves ----------

    private void LandSlam()
    {
        PlaySound(slamSound);
        if (slamDustPrefab != null)
        {
            GameObject dust = Instantiate(slamDustPrefab,
                new Vector3(body.position.x, spawn.y + WaveYOffset, 0f), Quaternion.identity);
            SetEffectSorting(dust);
            Destroy(dust, slamDustLifetime);
        }

        SpawnWave(-1);
        SpawnWave(1);
        SetPhase(Phase.Recover, Enraged ? 0.75f : 0.9f, RecoveryColor);
    }

    private void SpawnWave(int direction)
    {
        Vector3 start = new Vector3(body.position.x, spawn.y + WaveYOffset, 0f);

        if (wavePrefab != null)
        {
            GameObject effect = Instantiate(wavePrefab, start, Quaternion.identity);
            effect.name = "Shockwave";
            if (direction < 0)
            {
                // Face the left-hand wave the other way.
                Vector3 scale = effect.transform.localScale;
                scale.x = -Mathf.Abs(scale.x);
                effect.transform.localScale = scale;
            }
            SetEffectSorting(effect);
            waves.Add(effect.transform);
            waveDirections.Add(direction);
            return;
        }

        if (square == null)
        {
            Texture2D texture = Texture2D.whiteTexture;
            square = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.5f, 0.5f), texture.width);
        }

        var wave = new GameObject("Shockwave");
        wave.transform.position = new Vector3(body.position.x, spawn.y + WaveYOffset, 0f);
        wave.transform.localScale = new Vector3(0.35f, 0.5f, 1f);
        var renderer = wave.AddComponent<SpriteRenderer>();
        renderer.sprite = square;
        renderer.color = WaveColor;
        renderer.sortingLayerID = sprite.sortingLayerID;
        renderer.sortingOrder = sprite.sortingOrder + 1;

        waves.Add(wave.transform);
        waveDirections.Add(direction);
    }

    // Moves the shockwaves. Returns true if one hit Saad.
    private bool UpdateWaves(float dt)
    {
        bool hitPlayer = false;
        bool playerOnFloor = player.position.y < spawn.y + FloorTolerance;

        for (int i = waves.Count - 1; i >= 0; i--)
        {
            Transform wave = waves[i];
            if (wave == null)
            {
                waves.RemoveAt(i);
                waveDirections.RemoveAt(i);
                continue;
            }

            wave.position += new Vector3(waveDirections[i] * WaveSpeed * dt, 0f, 0f);

            bool outOfArena = wave.position.x < MinX - 0.5f || wave.position.x > MaxX + 0.5f;
            bool touchesPlayer = playerOnFloor && Mathf.Abs(player.position.x - wave.position.x) < 0.45f;

            if (outOfArena || touchesPlayer)
            {
                if (touchesPlayer)
                    hitPlayer = true;
                Destroy(wave.gameObject);
                waves.RemoveAt(i);
                waveDirections.RemoveAt(i);
            }
        }

        if (hitPlayer)
        {
            arena.HitPlayer();
            return true;
        }
        return false;
    }

    // Draws an effect just in front of the shadow.
    private void SetEffectSorting(GameObject effect)
    {
        foreach (var r in effect.GetComponentsInChildren<Renderer>(true))
        {
            r.sortingLayerID = sprite.sortingLayerID;
            r.sortingOrder = sprite.sortingOrder + 1;
        }
    }

    private void ClearWaves()
    {
        foreach (Transform wave in waves)
            if (wave != null)
                Destroy(wave.gameObject);
        waves.Clear();
        waveDirections.Clear();
    }

    private void OnDisable()
    {
        ClearWaves();
    }

    // ---------- Shared ----------

    private void SetPhase(Phase next, float duration, Color color)
    {
        phase = next;
        timeRemaining = duration;
        sprite.color = Tint(color);
        animationDriver.SetMovement(0f, 0f, true);
    }

    private void PlaySound(string soundName)
    {
        if (!string.IsNullOrEmpty(soundName))
            AudioManager.Play(soundName, shadowVolume);
    }

    // A phase colour with the shadow's own transparency.
    private Color Tint(Color color)
    {
        color.a = baseAlpha;
        return color;
    }

    public void Hit()
    {
        if (arena.IsPaused || phase != Phase.Recover || hitCooldown > 0f || health == 0)
            return;

        health--;
        hitCooldown = 0.35f;
        float retreatX = Mathf.Clamp(body.position.x - facing * 0.75f, MinX, MaxX);
        body.position = new Vector2(retreatX, body.position.y);
        arena.UpdateBossLabel(health, MaxHealth);
        if (health == 0)
        {
            // Stay visible: ShadowArena makes the shadow dissolve into light, then shows the end screen.
            ClearWaves();
            sprite.color = Color.white;
            animationDriver.SetMovement(0f, 0f, true);
            arena.Win();
        }
    }
}