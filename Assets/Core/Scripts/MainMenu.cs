using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// The main menu. Put this on the Canvas in the MainMenu scene and connect the buttons to
// Play, ShowHowToPlay, HideHowToPlay, ShowCredits, HideCredits and Quit (in each Button's On Click list).
public class MainMenu : MonoBehaviour
{
    [Tooltip("The exact name of the first scene (the intro cutscene). Leave empty to load the next scene in the build list.")]
    public string firstSceneName = "";

    [Header("How to Play")]
    [Tooltip("The panel that shows the controls.")]
    public GameObject howToPlayPanel;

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

        if (howToPlayPanel != null)
            howToPlayPanel.SetActive(false);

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
        // Esc closes the credits or the How to Play screen.
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            HideCredits();
            HideHowToPlay();
        }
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

        // No name typed: just load the scene that comes after the menu in the Build Profiles list.
        if (string.IsNullOrEmpty(firstSceneName))
        {
            int next = SceneManager.GetActiveScene().buildIndex + 1;
            if (next >= SceneManager.sceneCountInBuildSettings)
            {
                Debug.LogError("MainMenu: there is no scene after the menu in the Build Profiles scene list.");
                starting = false;
                yield break;
            }
            Debug.Log("MainMenu: loading scene number " + next + " from the build list.");
            SceneManager.LoadScene(next);
            yield break;
        }

        string sceneName = firstSceneName.Trim(); // removes stray spaces typed by accident
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError("MainMenu: can't find a scene called '" + sceneName +
                           "'. Check the spelling, and that it's added in File > Build Profiles.");
            starting = false;
            yield break;
        }

        Debug.Log("MainMenu: loading '" + sceneName + "'.");
        SceneManager.LoadScene(sceneName);
    }

    public void ShowHowToPlay()
    {
        HideCredits();
        if (howToPlayPanel != null) howToPlayPanel.SetActive(true);
    }

    public void HideHowToPlay()
    {
        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
    }

    public void ShowCredits()
    {
        HideHowToPlay();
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