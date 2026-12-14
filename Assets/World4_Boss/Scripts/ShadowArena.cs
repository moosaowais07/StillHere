using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(MazeRoom))]
public sealed class ShadowArena : MonoBehaviour
{
    [SerializeField] private PlaceholderPlayer mazeMovement;
    [SerializeField] private PlayerController combatMovement;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private OrbitHealth orbitHealth;
    [SerializeField] private World4Lives lives;
    [SerializeField] private WeightSystem weight;
    [SerializeField] private Breathe breathe;
    [SerializeField] private GameObject weightMeter;
    [SerializeField] private TMP_Text bossLabel;
    [SerializeField] private RectTransform bossHealthFill;
    [SerializeField] private World3Screens screens;
    [SerializeField] private Sprite memorySprite;

    [Header("Saad's Shadow")]
    [Tooltip("The Saad's Shadow prefab. If empty, the shadow is built in code like before.")]
    [SerializeField] private GameObject shadowPrefab;
    [Tooltip("Where the shadow appears, relative to the arena.")]
    [SerializeField] private Vector2 shadowSpawnPosition = new Vector2(3.7f, -2.56f);

    [Header("Ending: the shadow dissolves into light (only used when there is no prefab)")]
    [Tooltip("ReflectionMat (the material made from the ReflectionDissolve shader graph).")]
    [SerializeField] private Material dissolveMaterial;
    [Tooltip("How long the shadow takes to dissolve before the end screen shows.")]
    [SerializeField] private float dissolveTime = 2.5f;

    private static readonly Vector2[] MemoryPositions =
    {
        new(-5.25f, -2.35f), new(5.25f, -2.35f), new(0f, -1.48f)
    };

    private MazeRoom room;
    private Rigidbody2D playerBody;
    private SaadShadow shadow;
    private Transform memories;
    private Sprite square;
    private bool started;
    private bool finished;
    private Vector2 arenaStartPosition;
    private Coroutine stunRoutine;

    private void Start()
    {
        room = GetComponent<MazeRoom>();
        playerBody = combatMovement.GetComponent<Rigidbody2D>();
        arenaStartPosition = playerBody.position;
        BuildArena();
    }

    private void LateUpdate()
    {
        if (!started && MazeManager.Instance != null && MazeManager.Instance.CurrentRoom == room)
            BeginFight();

        if (!started || finished || screens.ScreenShowing)
            return;

        if (playerBody.position.y < transform.position.y - 6f)
            Retry();
    }

    private void BeginFight()
    {
        started = true;
        mazeMovement.enabled = false;
        combatMovement.enabled = true;
        playerHealth.enabled = true;
        orbitHealth.enabled = true;
        lives.enabled = true;
        lives.Begin();
        weight.enabled = true;
        breathe.enabled = true;
        weightMeter.SetActive(true);
        bossLabel.gameObject.SetActive(true);
        Camera arenaCamera = MazeManager.Instance.cam;
        arenaCamera.orthographicSize = Mathf.Max(arenaCamera.orthographicSize, 8f / arenaCamera.aspect);

        if (shadowPrefab != null)
            SpawnShadowFromPrefab();
        else
            BuildShadowInCode();

        SpawnMemories();
    }

    // Creates the shadow from the prefab, which is set up in the editor
    // (sprite, dissolve material, collider, animator, smoke effect and so on).
    private void SpawnShadowFromPrefab()
    {
        GameObject enemy = Instantiate(shadowPrefab, transform);
        enemy.name = "Saad's Shadow";
        enemy.transform.localPosition = new Vector3(shadowSpawnPosition.x, shadowSpawnPosition.y, 0f);

        var body = enemy.GetComponent<Rigidbody2D>();
        var sprite = enemy.GetComponent<SpriteRenderer>();
        var animation = enemy.GetComponent<SaadAnimator>();
        shadow = enemy.GetComponent<SaadShadow>();

        if (body == null || sprite == null || animation == null || shadow == null)
        {
            Debug.LogError("ShadowArena: the Saad's Shadow prefab needs a Rigidbody2D, SpriteRenderer, " +
                           "SaadAnimator and SaadShadow on its main object.", enemy);
            return;
        }

        // Always draw just behind Saad, whatever sorting layer he uses.
        var playerSprite = combatMovement.GetComponent<SpriteRenderer>();
        sprite.sortingLayerID = playerSprite.sortingLayerID;
        sprite.sortingOrder = playerSprite.sortingOrder - 1;

        shadow.Initialize(this, playerBody, body, sprite, animation);
    }

    // The old way: builds the shadow piece by piece in code. Only used if no prefab is set.
    private void BuildShadowInCode()
    {
        var playerSprite = combatMovement.GetComponent<SpriteRenderer>();
        var playerAnimator = combatMovement.GetComponent<Animator>();
        var playerCollider = combatMovement.GetComponent<BoxCollider2D>();

        var enemy = new GameObject("Saad's Shadow");
        enemy.transform.SetParent(transform, false);
        enemy.transform.localPosition = new Vector3(3.7f, -2.56f, 0f);
        var sprite = enemy.AddComponent<SpriteRenderer>();
        sprite.sprite = playerSprite.sprite;
        // Use the dissolve material if one is set, so the shadow can break apart at the end.
        sprite.sharedMaterial = dissolveMaterial != null ? dissolveMaterial : playerSprite.sharedMaterial;
        sprite.sortingLayerID = playerSprite.sortingLayerID;
        sprite.sortingOrder = playerSprite.sortingOrder - 1;
        var body = enemy.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        var collider = enemy.AddComponent<BoxCollider2D>();
        collider.size = playerCollider.size;
        collider.offset = playerCollider.offset;
        collider.isTrigger = true;
        enemy.AddComponent<Animator>().runtimeAnimatorController = playerAnimator.runtimeAnimatorController;
        var animation = enemy.AddComponent<SaadAnimator>();
        if (dissolveMaterial != null)
            enemy.AddComponent<ReflectionDissolve>().duration = dissolveTime;
        shadow = enemy.AddComponent<SaadShadow>();
        shadow.Initialize(this, playerBody, body, sprite, animation);
    }

    internal bool IsPaused => finished || screens.ScreenShowing;

    internal void HitPlayer()
    {
        lives.TakeHit();

        if (weight.IsAtMaximumWeight)
        {
            Retry();
            return;
        }

        weight.AddHitWeight();
        if (!finished && !screens.ScreenShowing)
        {
            if (stunRoutine != null)
                StopCoroutine(stunRoutine);
            stunRoutine = StartCoroutine(StunPlayer());
        }
    }

    private IEnumerator StunPlayer()
    {
        combatMovement.enabled = false;
        playerBody.linearVelocity = Vector2.zero;
        yield return new WaitForSecondsRealtime(0.6f);
        if (!finished && !screens.ScreenShowing)
            combatMovement.enabled = true;
        stunRoutine = null;
    }

    internal void UpdateBossLabel(int health, int maxHealth)
    {
        bossLabel.SetText("Saad's Shadow  {0}/{1}\nJ / X  Punch when it's light or gold", health, maxHealth);
        bossHealthFill.localScale = new Vector3((float)health / maxHealth, 1f, 1f);
    }

    internal void Win()
    {
        finished = true;
        breathe.enabled = false;
        playerHealth.enabled = false;
        orbitHealth.enabled = false;
        lives.enabled = false;
        weight.enabled = false;
        combatMovement.enabled = false;
        playerBody.linearVelocity = Vector2.zero;
        weightMeter.SetActive(false);
        bossLabel.gameObject.SetActive(false);
        StartCoroutine(EndingSequence());
    }

    // The shadow dissolves into light, there is a short quiet pause, then the end screen.
    private IEnumerator EndingSequence()
    {
        ReflectionDissolve dissolve = shadow != null ? shadow.GetComponent<ReflectionDissolve>() : null;
        if (dissolve != null)
        {
            dissolve.Play();
            yield return new WaitForSecondsRealtime(dissolve.duration + 0.8f);
        }
        else if (shadow != null)
        {
            shadow.gameObject.SetActive(false); // no dissolve set up: just remove it like before
        }

        screens.ShowEnd();
    }

    private void Retry()
    {
        screens.HazardHit();
        weight.ResetWeight();
        shadow.ResetFight();
        memories.gameObject.SetActive(false);
        Destroy(memories.gameObject);
        SpawnMemories();
    }

    internal void RespawnAfterLifeLost()
    {
        playerBody.position = arenaStartPosition;
        playerBody.linearVelocity = Vector2.zero;
        weight.ResetWeight();
        shadow.ResetFight();
    }

    private void SpawnMemories()
    {
        memories = new GameObject("Teacup memories").transform;
        memories.SetParent(transform, false);
        foreach (Vector2 position in MemoryPositions)
        {
            var cup = new GameObject("Teacup memory");
            cup.transform.SetParent(memories, false);
            cup.transform.localPosition = position;
            cup.transform.localScale = new Vector3(3f, 3f, 1f);
            var sprite = cup.AddComponent<SpriteRenderer>();
            sprite.sprite = memorySprite;
            sprite.color = new Color(1f, 0.86f, 0.65f);
            sprite.sortingLayerName = "Decor";
            sprite.sortingOrder = 10;
            var collider = cup.AddComponent<CircleCollider2D>();
            collider.isTrigger = true;
            collider.radius = 0.18f;
            cup.AddComponent<MemoryPickup>();
        }
    }

    private void BuildArena()
    {
        var texture = Texture2D.whiteTexture;
        square = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
            new Vector2(0.5f, 0.5f), texture.width);

        var stone = new Color32(37, 33, 53, 255);
        var edge = new Color32(113, 97, 140, 255);
        var inset = new Color32(58, 49, 78, 255);
        Block("Arena floor", new Vector2(-0.15f, -3.76f), new Vector2(13.6f, 0.38f), stone, true);
        Block("Floor rim", new Vector2(-0.15f, -3.57f), new Vector2(13.6f, 0.08f), edge);
        Block("Back wall", new Vector2(-0.15f, -0.12f), new Vector2(13.6f, 6.82f),
            new Color32(23, 20, 36, 255), order: 0, layer: "Background");

        for (int side = -1; side <= 1; side += 2)
        {
            float x = side * 5.25f;
            Block("Side ledge", new Vector2(x, -2.62f), new Vector2(1.6f, 0.25f), stone, true);
            Block("Recessed pillar", new Vector2(side * 6.35f, -0.1f), new Vector2(0.5f, 6.7f),
                inset, order: 1, layer: "Background");
            Block("Pillar light", new Vector2(side * 6.35f, 1.12f), new Vector2(0.13f, 0.75f),
                new Color32(171, 128, 111, 255), order: 2, layer: "Background");
        }

        Block("Shadow alcove", new Vector2(0, -0.25f), new Vector2(3.5f, 5.4f),
            inset, order: 1, layer: "Background");
        Block("Alcove recess", new Vector2(0, -0.42f), new Vector2(3.28f, 5.05f),
            new Color32(16, 15, 27, 255), order: 2, layer: "Background");
    }

    private void Block(string objectName, Vector2 position, Vector2 size, Color color,
        bool solid = false, int order = 2, string layer = "Ground")
    {
        var block = new GameObject(objectName);
        block.transform.SetParent(transform, false);
        block.transform.localPosition = position;
        block.transform.localScale = new Vector3(size.x, size.y, 1f);
        var sprite = block.AddComponent<SpriteRenderer>();
        sprite.sprite = square;
        sprite.color = color;
        sprite.sortingLayerName = layer;
        sprite.sortingOrder = order;
        if (solid)
        {
            block.tag = "Ground";
            block.AddComponent<BoxCollider2D>().size = Vector2.one;
        }
    }

    private void OnDestroy()
    {
        if (square != null)
            Destroy(square);
    }
}