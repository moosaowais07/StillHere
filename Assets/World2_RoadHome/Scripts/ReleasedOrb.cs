using UnityEngine;

public class ReleasedOrb : MonoBehaviour
{
    public float riseSpeed = 1.5f;
    public float lifeTime = 2.5f;
    public float wobbleAmount = 0.6f;
    public float wobbleSpeed = 4f;
    public float pulseAmount = 0.15f;
    public float pulseSpeed = 8f;

    SpriteRenderer sr;
    UnityEngine.Rendering.Universal.Light2D glow;
    Vector3 startPos;
    Vector3 baseScale;
    float timer;
    float seed;
    float startIntensity;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        glow = GetComponent<UnityEngine.Rendering.Universal.Light2D>();
        startPos = transform.position;
        baseScale = transform.localScale;
        seed = Random.Range(0f, 10f);
        if (glow != null) startIntensity = glow.intensity;
    }

    void Update()
    {
        timer += Time.unscaledDeltaTime;
        float t = timer / lifeTime;

        float x = Mathf.Sin(timer * wobbleSpeed + seed) * wobbleAmount * (1f + t);
        float y = timer * riseSpeed;
        transform.position = startPos + new Vector3(x, y, 0f);

        float pulse = 1f + Mathf.Sin(timer * pulseSpeed + seed) * pulseAmount;
        transform.localScale = baseScale * pulse;

        float alpha = 1f - Mathf.Clamp01(t);
        if (sr != null)
        {
            Color c = sr.color;
            c.a = alpha;
            sr.color = c;
        }
        if (glow != null) glow.intensity = startIntensity * alpha;

        if (timer >= lifeTime) Destroy(gameObject);
    }
}