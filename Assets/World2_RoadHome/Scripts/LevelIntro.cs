using System.Collections;
using UnityEngine;

public class LevelIntro : MonoBehaviour
{
    public CanvasGroup introScreen;
    public GameObject titleCard;
    public PlayerMovement movement;
    public CarSpawner spawner;
    public PanicMeter panic;

    public CanvasGroup titleGroup;
    public float titleFadeIn = 1f;
    public float titleFadeOut = 0.6f;
    public float driftScale = 1.06f;

    public float holdTime = 3f;
    public float fadeTime = 1.5f;

    IEnumerator Start()
    {
        if (movement != null) movement.enabled = false;
        if (spawner != null) spawner.enabled = false;
        if (panic != null) panic.enabled = false;
        introScreen.alpha = 1f;

        Transform card = titleCard != null ? titleCard.transform : null;
        if (titleGroup != null) titleGroup.alpha = 0f;
        float h = 0f;
        while (h < holdTime)
        {
            h += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(h / holdTime);
            if (titleGroup != null)
            {
                float a = Mathf.Clamp01(h / titleFadeIn);
                float outA = Mathf.Clamp01((holdTime - h) / titleFadeOut);
                titleGroup.alpha = Mathf.Min(a, outA);
            }
            if (card != null) card.localScale = Vector3.one * Mathf.Lerp(1f, driftScale, p);
            yield return null;
        }
        if (card != null) card.localScale = Vector3.one;

        float t = 0f;
        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime;
            introScreen.alpha = 1f - Mathf.Clamp01(t / fadeTime);
            yield return null;
        }
        introScreen.alpha = 0f;

        if (movement != null) movement.enabled = true;
        if (spawner != null) spawner.enabled = true;
        if (panic != null) panic.enabled = true;
    }
}
