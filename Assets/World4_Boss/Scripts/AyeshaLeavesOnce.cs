using System.Collections;
using UnityEngine;


public class AyeshaLeavesOnce : MonoBehaviour
{
    public AyeshaGuide ayesha;
    [Tooltip("Set this to the same number as the door room's First Glow Time.")]
    public float glowTime = 3f;
    public float fadeTime = 1.5f;

    IEnumerator Start()
    {
        if (ayesha == null) ayesha = FindFirstObjectByType<AyeshaGuide>();
        if (ayesha == null) yield break;

        yield return new WaitForSeconds(glowTime); 

        SpriteRenderer[] sprites = ayesha.GetComponentsInChildren<SpriteRenderer>();
        Color[] original = new Color[sprites.Length];
        for (int i = 0; i < sprites.Length; i++) original[i] = sprites[i].color;

        for (float t = 0f; t < fadeTime; t += Time.deltaTime)
        {
            for (int i = 0; i < sprites.Length; i++)
            {
                Color c = original[i];
                c.a = original[i].a * (1f - t / fadeTime);
                sprites[i].color = c;
            }
            yield return null;
        }

        ayesha.Disappear();
        for (int i = 0; i < sprites.Length; i++) sprites[i].color = original[i]; 
    }
}