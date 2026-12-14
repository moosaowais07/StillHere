using System.Collections;
using UnityEngine;

// Makes Saad's reflection dissolve into light, using the ReflectionDissolve shader graph.
// Put this on the reflection (the object with the SpriteRenderer that uses the dissolve material).
// Call Play() when Saad accepts his reflection at the end of the boss fight.
[RequireComponent(typeof(SpriteRenderer))]
public class ReflectionDissolve : MonoBehaviour
{
    [Tooltip("How long the reflection takes to fully dissolve.")]
    public float duration = 2.5f;

    [Tooltip("Hide the object completely once it has dissolved.")]
    public bool hideWhenDone = true;

    static readonly int DissolveId = Shader.PropertyToID("_Dissolve");

    SpriteRenderer sr;
    MaterialPropertyBlock block;
    bool playing;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        block = new MaterialPropertyBlock();
        SetDissolve(0f); // start fully visible
    }

    public void Play()
    {
        if (playing) return;
        playing = true;
        StartCoroutine(Dissolve());
    }

    IEnumerator Dissolve()
    {
        // Real time, so it still plays if the game is frozen on an end screen.
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            SetDissolve(t / duration);
            yield return null;
        }
        SetDissolve(1f);

        if (hideWhenDone)
            sr.enabled = false;
    }

    void SetDissolve(float amount)
    {
        sr.GetPropertyBlock(block);
        block.SetFloat(DissolveId, amount);
        sr.SetPropertyBlock(block);
    }

    // Right-click the component in the Inspector during Play to test it.
    [ContextMenu("Test Dissolve")]
    void TestDissolve()
    {
        playing = false;
        sr.enabled = true;
        Play();
    }
}