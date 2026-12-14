using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// The main menu. Put this on the Canvas in the MainMenu scene and connect the buttons to
// Play, ShowCredits, HideCredits and Quit (in each Button's On Click list).
public class MainMenu : MonoBehaviour
{
    [Tooltip("The exact name of World 1's scene.")]
    public string firstSceneName = "";

    [Header("Credits")]
    public GameObject creditsPanel;
    [Tooltip("The text inside the credits scroll area.")]
    public TMP_Text creditsText;
    [Tooltip("Drag Credits.txt here. It must be somewhere inside the Assets folder.")]
    public TextAsset creditsFile;
    [Tooltip("The Scroll View, so the credits always open at the top.")]
    public ScrollRect creditsScroll;

    [Header("Fade to black when Play is pressed (optional)")]
    public CanvasGroup fadeToBlack;
    public float fadeTime = 1f;

    bool starting;

    void Start()
    {
        Time.timeScale = 1f; // in case we came back from a paused game

        if (creditsPanel != null)
            creditsPanel.SetActive(false);

        if (creditsText != null && creditsFile != null)
            creditsText.text = creditsFile.text;

        if (fadeToBlack != null)
        {
            fadeToBlack.alpha = 0f;
            fadeToBlack.blocksRaycasts = false;
        }
    }

    void Update()
    {
        // Esc closes the credits.
        if (creditsPanel != null && creditsPanel.activeSelf && Input.GetKeyDown(KeyCode.Escape))
            HideCredits();
    }

    public void Play()
    {
        if (starting) return;
        starting = true;
        StartCoroutine(StartGame());
    }

    IEnumerator StartGame()
    {
        if (fadeToBlack != null)
        {
            fadeToBlack.blocksRaycasts = true;
            for (float t = 0f; t < fadeTime; t += Time.unscaledDeltaTime)
            {
                fadeToBlack.alpha = t / fadeTime;
                yield return null;
            }
            fadeToBlack.alpha = 1f;
        }

        if (string.IsNullOrEmpty(firstSceneName))
        {
            Debug.LogError("MainMenu: type World 1's scene name into First Scene Name.");
            starting = false;
            yield break;
        }

        SceneManager.LoadScene("IntroCutscene");
    }

    public void ShowCredits()
    {
        if (creditsPanel != null) creditsPanel.SetActive(true);

        // Jump back to the top of the credits.
        if (creditsScroll != null)
        {
            Canvas.ForceUpdateCanvases();
            creditsScroll.verticalNormalizedPosition = 1f;
        }
    }

    public void HideCredits()
    {
        if (creditsPanel != null) creditsPanel.SetActive(false);
    }

    public void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // so Quit also works when testing in Unity
#endif
    }
}
