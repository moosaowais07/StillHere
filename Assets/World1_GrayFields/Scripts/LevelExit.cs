using System.Collections;
using UnityEngine;

public class LevelExit : MonoBehaviour
{
    public GameObject completeScreen;
    public CanvasGroup fadeScreen;
    public float fadeTime = 1.5f;

    bool done;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (done) return;
        if (!other.CompareTag("Player")) return;

        done = true;
        Rigidbody2D body = other.GetComponent<Rigidbody2D>();
        if (body != null)
        {
            body.linearVelocity = Vector2.zero;
            body.simulated = false;   // freeze the player in place
        }
        StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        float t = 0f;
        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime;
            if (fadeScreen != null) fadeScreen.alpha = Mathf.Clamp01(t / fadeTime);
            yield return null;
        }
        if (completeScreen != null) completeScreen.SetActive(true);
    }
}