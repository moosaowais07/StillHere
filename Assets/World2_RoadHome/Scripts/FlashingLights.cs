using UnityEngine;
using UnityEngine.Rendering.Universal;

public class FlashingLight : MonoBehaviour
{
    public Light2D lightA;
    public Light2D lightB;
    public SpriteRenderer barA;
    public SpriteRenderer barB;
    public float interval = 0.4f;

    float timer;
    bool aOn = true;

    void Start()
    {
        Apply();
    }

    void Update()
    {
        timer += Time.unscaledDeltaTime;
        if (timer >= interval)
        {
            timer = 0f;
            aOn = !aOn;
            Apply();
        }
    }

    void Apply()
    {
        if (lightA != null) lightA.enabled = aOn;
        if (lightB != null) lightB.enabled = !aOn;
        if (barA != null) barA.enabled = aOn;
        if (barB != null) barB.enabled = !aOn;
    }
}