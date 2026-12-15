using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;






public class World3Screens : MonoBehaviour
{
    public static World3Screens Instance { get; private set; }

    [Header("Intro")]
    [SerializeField] private CanvasGroup introScreen;
    [SerializeField] private Transform titleCard;

    [Header("Not yet")]
    [SerializeField] private GameObject notYetScreen;
    [SerializeField] private float notYetTime = 2f;

    [Header("End")]
    [SerializeField] private CanvasGroup endScreen;
    [SerializeField] private float endFadeTime = 1.5f;
    [Tooltip("Scene to load after the end screen. Leave empty to stay on the end screen.")]
    [SerializeField] private string nextSceneName = "";
    [SerializeField] private float timeBeforeNextScene = 5f;
    [Tooltip("Music to fade to when the end screen shows. Leave empty to keep the world's music (World 3). Use EndMusic in World 4.")]
    [SerializeField] private AudioClip endMusic;
    [SerializeField][Range(0f, 1f)] private float endMusicVolume = 0.5f;

    private bool screenShowing;
    public bool ScreenShowing => screenShowing;

    void Awake()
    {
        Instance = this;
        if (notYetScreen != null)
            notYetScreen.SetActive(false);
        if (endScreen != null)
            endScreen.gameObject.SetActive(false);
    }

    IEnumerator Start()
    {
        if (introScreen == null)
            yield break;

        introScreen.gameObject.SetActive(true);
        introScreen.alpha = 1f;
        yield return Paused(PlayIntro());
    }

    
    IEnumerator PlayIntro()
    {
        const float holdTime = 3f;
        const float fadeTime = 1.5f;
        const float driftScale = 1.06f;

        Vector3 originalScale = titleCard != null ? titleCard.localScale : Vector3.one;
        for (float elapsed = 0f; elapsed < holdTime; elapsed += Time.unscaledDeltaTime)
        {
            if (titleCard != null)
                titleCard.localScale = originalScale * Mathf.Lerp(1f, driftScale, elapsed / holdTime);
            yield return null;
        }

        if (titleCard != null)
            titleCard.localScale = originalScale;

        for (float elapsed = 0f; elapsed < fadeTime; elapsed += Time.unscaledDeltaTime)
        {
            introScreen.alpha = 1f - elapsed / fadeTime;
            yield return null;
        }

        introScreen.gameObject.SetActive(false);
    }

    
    public void HazardHit()
    {
        if (screenShowing)
            return;

        if (notYetScreen == null)
        {
            SendBack();
            return;
        }

        StartCoroutine(Paused(ShowNotYet()));
    }

    IEnumerator ShowNotYet()
    {
        AudioManager.Play("Pause");
        notYetScreen.SetActive(true);
        yield return new WaitForSecondsRealtime(notYetTime);
        SendBack();
        notYetScreen.SetActive(false);
    }

    void SendBack()
    {
        if (MazeManager.Instance != null)
            MazeManager.Instance.SendBackToRoomStart(""); 
    }

    
    public void ShowEnd()
    {
        StopAllCoroutines(); 
        if (introScreen != null)
            introScreen.gameObject.SetActive(false);
        if (notYetScreen != null)
            notYetScreen.SetActive(false);

        screenShowing = true;
        Time.timeScale = 0f; 

        
        if (endMusic != null && AudioManager.Instance != null)
            AudioManager.Instance.PlayMusic(endMusic, endMusicVolume);

        if (endScreen != null)
            StartCoroutine(PlayEnd());
    }

    IEnumerator PlayEnd()
    {
        endScreen.gameObject.SetActive(true);
        endScreen.alpha = 0f;

        for (float elapsed = 0f; elapsed < endFadeTime; elapsed += Time.unscaledDeltaTime)
        {
            endScreen.alpha = elapsed / endFadeTime;
            yield return null;
        }
        endScreen.alpha = 1f;

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            yield return new WaitForSecondsRealtime(timeBeforeNextScene);
            Time.timeScale = 1f;
            SceneManager.LoadScene(nextSceneName);
        }
    }

    
    IEnumerator Paused(IEnumerator screen)
    {
        screenShowing = true;
        Time.timeScale = 0f;

        yield return screen;

        Time.timeScale = 1f;
        screenShowing = false;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
        Time.timeScale = 1f; 
    }
}