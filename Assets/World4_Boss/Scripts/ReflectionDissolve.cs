using System.Collections;
using UnityEngine;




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
        SetDissolve(0f); 
    }

    public void Play()
    {
        if (playing) return;
        playing = true;
        StartCoroutine(Dissolve());
    }

    IEnumerator Dissolve()
    {
        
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

    
    [ContextMenu("Test Dissolve")]
    void TestDissolve()
    {
        playing = false;
        sr.enabled = true;
        Play();
    }
}