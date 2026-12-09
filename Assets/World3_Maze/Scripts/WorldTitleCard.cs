using System.Collections;
using UnityEngine;

// Shows the world title card when the scene starts, then fades it away.
// The game is paused while the card is on screen.
[RequireComponent(typeof(CanvasGroup))]
public class WorldTitleCard : MonoBehaviour
{
    public float fadeInTime = 1f;
    public float holdTime = 2.5f;
    public float fadeOutTime = 1f;
    public bool pauseGame = true;

    private CanvasGroup group;

    IEnumerator Start()
    {
        group = GetComponent<CanvasGroup>();
        group.alpha = 0f;
        if (pauseGame) Time.timeScale = 0f;

        yield return Fade(0f, 1f, fadeInTime);
        yield return new WaitForSecondsRealtime(holdTime);
        yield return Fade(1f, 0f, fadeOutTime);

        if (pauseGame) Time.timeScale = 1f;
        gameObject.SetActive(false);
    }

    IEnumerator Fade(float from, float to, float time)
    {
        float t = 0f;
        while (t < time)
        {
            t += Time.unscaledDeltaTime;
            group.alpha = Mathf.Lerp(from, to, t / time);
            yield return null;
        }
        group.alpha = to;
    }

    void OnDisable()
    {
        if (pauseGame) Time.timeScale = 1f; // never leave the game frozen
    }
}