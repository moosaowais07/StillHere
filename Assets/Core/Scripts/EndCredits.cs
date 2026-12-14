using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// The end of the game: "The End" fades in and out, then the credits roll up the screen.
// A "Back to Main Menu" button is shown while the credits roll (Esc works too).
// Hold Space to make the credits roll faster.
// Put this on the Canvas in the EndCredits scene.
public class EndCredits : MonoBehaviour
{
    [Header("The End")]
    [Tooltip("The group holding the 'The End' text. Needs a Canvas Group.")]
    public CanvasGroup theEnd;
    public float fadeTime = 1.5f;
    public float holdTime = 3f;

    [Header("Rolling credits")]
    [Tooltip("The area the credits scroll through (usually stretched over the whole screen, with a Rect Mask 2D).")]
    public RectTransform creditsArea;
    [Tooltip("The text that scrolls up. Its anchor should be top-centre, with pivot Y = 1.")]
    public TMP_Text creditsText;
    [Tooltip("Drag RollingCredits.txt (or Credits.txt) here.")]
    public TextAsset creditsFile;
    [Tooltip("How fast the credits move up (canvas units per second).")]
    public float scrollSpeed = 70f;
    [Tooltip("How much faster they move while Space is held.")]
    public float fastForwardMultiplier = 4f;

    [Header("Back to menu")]
    public GameObject backButton;
    public string mainMenuScene = "MainMenu";

    bool leaving;

    void Start()
    {
        Time.timeScale = 1f; // the last world froze the game on its end screen

        if (creditsText != null && creditsFile != null)
            creditsText.text = creditsFile.text;

        if (creditsText != null)
            creditsText.gameObject.SetActive(false);
        if (backButton != null)
            backButton.SetActive(false);
        if (theEnd != null)
            theEnd.alpha = 0f;

        StartCoroutine(Run());
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            BackToMainMenu();
    }

    IEnumerator Run()
    {
        // 1. "The End"
        if (theEnd != null)
        {
            yield return Fade(theEnd, 0f, 1f);
            yield return new WaitForSecondsRealtime(holdTime);
            yield return Fade(theEnd, 1f, 0f);
        }

        // 2. Rolling credits
        if (backButton != null)
            backButton.SetActive(true);

        if (creditsText == null || creditsArea == null)
            yield break;

        creditsText.gameObject.SetActive(true);
        RectTransform text = creditsText.rectTransform;

        // Make the text box exactly as tall as all the credits.
        Canvas.ForceUpdateCanvases();
        float textHeight = creditsText.preferredHeight;
        text.sizeDelta = new Vector2(text.sizeDelta.x, textHeight);

        float areaHeight = creditsArea.rect.height;
        float y = -areaHeight;              // start just below the bottom of the screen
        float endY = textHeight;            // finish when the last line has gone off the top

        while (y < endY && !leaving)
        {
            float speed = scrollSpeed * (Input.GetKey(KeyCode.Space) ? fastForwardMultiplier : 1f);
            y += speed * Time.unscaledDeltaTime;
            text.anchoredPosition = new Vector2(text.anchoredPosition.x, y);
            yield return null;
        }

        // 3. The credits have finished: the Back button stays so the player can return.
    }

    IEnumerator Fade(CanvasGroup group, float from, float to)
    {
        for (float t = 0f; t < fadeTime; t += Time.unscaledDeltaTime)
        {
            group.alpha = Mathf.Lerp(from, to, t / fadeTime);
            yield return null;
        }
        group.alpha = to;
    }

    // Connect the Back to Main Menu button's On Click to this.
    public void BackToMainMenu()
    {
        if (leaving) return;
        leaving = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }
}