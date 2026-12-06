using UnityEngine;
using TMPro;

[RequireComponent(typeof(CanvasGroup))]
public class ScreenEffect: MonoBehaviour
{
    public TMP_Text title;
    public float fadeInTime = 0.8f;
    public float pulseAmount = 0.04f;
    public float pulseSpeed = 2f;

    CanvasGroup group;
    Vector3 baseScale;
    float t;

    void Awake()
    {
        group = GetComponent<CanvasGroup>();
        if (title != null) baseScale = title.transform.localScale;
    }

    void OnEnable()
    {
        t = 0f;
        if (group != null) group.alpha = 0f;
    }

    void Update()
    {
        t += Time.unscaledDeltaTime;
        group.alpha = Mathf.Clamp01(t / fadeInTime);
        if (title != null)
            title.transform.localScale = baseScale * (1f + Mathf.Sin(t * pulseSpeed) * pulseAmount);
    }
}