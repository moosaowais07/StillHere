using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CutsceneRouter : MonoBehaviour
{
    private static CutsceneRouter instance;
    private string previousScene = "";
    private Coroutine world4Watcher;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void AutoCreate()
    {
        if (instance == null)
        {
            GameObject routerObj = new GameObject("CutsceneRouter");
            routerObj.AddComponent<CutsceneRouter>();
        }
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (world4Watcher != null)
        {
            StopCoroutine(world4Watcher);
            world4Watcher = null;
        }

        if (previousScene == "Level1" && scene.name == "SampleScene")
        {
            previousScene = "Cutscene_PostWorld1";
            SceneManager.LoadScene("Cutscene_PostWorld1");
            return;
        }
        if (previousScene == "SampleScene" && scene.name == "World3_Maze")
        {
            previousScene = "Cutscene_PostWorld2";
            SceneManager.LoadScene("Cutscene_PostWorld2");
            return;
        }
        if (previousScene == "World3_Maze" && scene.name == "World4_Boss")
        {
            previousScene = "Cutscene_PostWorld3";
            SceneManager.LoadScene("Cutscene_PostWorld3");
            return;
        }
        if (previousScene == "World4_Boss" && scene.name == "EndCredits")
        {
            previousScene = "Cutscene_Ending";
            SceneManager.LoadScene("Cutscene_Ending");
            return;
        }

        previousScene = scene.name;

        if (scene.name == "World4_Boss")
        {
            world4Watcher = StartCoroutine(ManageWorld4Lifecycle());
        }
    }

    private IEnumerator ManageWorld4Lifecycle()
    {
        // 1. Wait 4.5 seconds for World 4's intro title card to finish naturally
        yield return new WaitForSecondsRealtime(4.5f);

        // 2. If IntroScreen is still stuck covering the screen, force-hide it and unfreeze scripts
        foreach (GameObject go in Resources.FindObjectsOfTypeAll<GameObject>())
        {
            if (go.scene.name == "World4_Boss" && go.name == "IntroScreen" && go.activeInHierarchy)
            {
                go.SetActive(false);
            }
        }
        Time.timeScale = 1f;

        // 3. Watch for World 4's CompleteScreen to activate at the end of the fight
        GameObject completeScreen = null;
        while (completeScreen == null)
        {
            foreach (GameObject go in Resources.FindObjectsOfTypeAll<GameObject>())
            {
                if (go.name == "CompleteScreen" && go.scene.name == "World4_Boss")
                {
                    completeScreen = go;
                    break;
                }
            }
            yield return null;
        }

        while (completeScreen != null && !completeScreen.activeInHierarchy)
        {
            yield return null;
        }

        // 4. Let CompleteScreen display for 2.5s, then jump to Cutscene_Ending
        yield return new WaitForSecondsRealtime(2.5f);
        previousScene = "Cutscene_Ending";
        SceneManager.LoadScene("Cutscene_Ending");
    }
}