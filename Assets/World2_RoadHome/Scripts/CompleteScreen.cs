using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CompleteScreen : MonoBehaviour
{
    public CanvasGroup fadeScreen;     
    public string nextScene = "";      

    public float holdTime = 6f;         
    public bool allowSkip = true;       
    public float fadeTime = 1.5f;

    void OnEnable()
    {
        StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        float t = 0f;
        while (t < holdTime)
        {
            t += Time.unscaledDeltaTime;
            if (allowSkip && t > 1.5f && Keyboard.current != null
                && Keyboard.current.anyKey.wasPressedThisFrame)
                break;
            yield return null;
        }

        float f = 0f;
        while (f < fadeTime)
        {
            f += Time.unscaledDeltaTime;
            if (fadeScreen != null) fadeScreen.alpha = Mathf.Clamp01(f / fadeTime);
            yield return null;
        }

        PlayerHealth.hasCheckpoint = false;
        Time.timeScale = 1f;

        if (!string.IsNullOrEmpty(nextScene))
            SceneManager.LoadScene(nextScene);
        else
            Debug.Log("Next scene not set.");
    }
}