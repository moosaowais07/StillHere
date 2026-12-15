using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;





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
        Time.timeScale = 1f; 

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
        
        if (theEnd != null)
        {
            yield return Fade(theEnd, 0f, 1f);
            yield return new WaitForSecondsRealtime(holdTime);
            yield return Fade(theEnd, 1f, 0f);
        }

        
        if (backButton != null)
            backButton.SetActive(true);

        if (creditsText == null || creditsArea == null)
            yield break;

        creditsText.gameObject.SetActive(true);
        RectTransform text = creditsText.rectTransform;

        
        Canvas.ForceUpdateCanvases();
        float textHeight = creditsText.preferredHeight;
        text.sizeDelta = new Vector2(text.sizeDelta.x, textHeight);

        float areaHeight = creditsArea.rect.height;
        float y = -areaHeight;              
        float endY = textHeight;            

        while (y < endY && !leaving)
        {
            float speed = scrollSpeed * (Input.GetKey(KeyCode.Space) ? fastForwardMultiplier : 1f);
            y += speed * Time.unscaledDeltaTime;
            text.anchoredPosition = new Vector2(text.anchoredPosition.x, y);
            yield return null;
        }

        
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

    
    public void BackToMainMenu()
    {
        if (leaving) return;
        leaving = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }
}