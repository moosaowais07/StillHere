using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

// Pause menu for every world (press Esc). It creates itself after the first scene loads,
// so it doesn't need to be placed in any scene. It's a singleton and survives between scenes.
//
// If there is a prefab called "PauseScreen" inside a folder named "Resources",
// that prefab is used, so the pause screen can match the other screens (same font and colours).
// The prefab needs buttons named exactly "Resume", "Restart" and "MainMenu",
// and can have a child called "Pause Panel" (the part that is shown and hidden).
// If there is no prefab, a simple pause screen is built in code like before.
public sealed class PauseMenu : MonoBehaviour
{
    public static bool IsPaused { get; private set; }
    private const string MenuSceneName = "MainMenu";
    // Scenes where Esc should NOT open the pause menu.
    private static readonly string[] NoPauseScenes = { "MainMenu", "EndCredits" };
    private static PauseMenu instance;
    private GameObject panel;
    private bool paused;

    // Runs once when the game starts. If the game starts on the main menu, the pause menu
    // is created later, as soon as the first world loads.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Install()
    {
        SceneManager.sceneLoaded -= InstallWhenWorldLoads;
        SceneManager.sceneLoaded += InstallWhenWorldLoads;
        TryInstall(SceneManager.GetActiveScene());
    }

    private static void InstallWhenWorldLoads(Scene scene, LoadSceneMode mode)
    {
        TryInstall(scene);
    }

    private static bool IsNoPauseScene(string sceneName)
    {
        return System.Array.IndexOf(NoPauseScenes, sceneName) >= 0;
    }

    private static void TryInstall(Scene scene)
    {
        if (IsNoPauseScene(scene.name))
            return;
        if (instance == null && FindFirstObjectByType<PauseMenu>() == null)
            new GameObject("Pause Menu").AddComponent<PauseMenu>();
    }

    private void Awake()
    {
        if (instance != null && instance != this) { Destroy(gameObject); return; }
        instance = this;
        DontDestroyOnLoad(gameObject);

        if (!BuildFromPrefab())
            BuildUi();

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        paused = false;
        IsPaused = false;
        Time.timeScale = 1f;
        if (panel != null)
            panel.SetActive(false);

        EnsureEventSystem(); // a new world might not have one, and buttons need it
    }

    private void Update()
    {
        // No pausing on the main menu or the end credits.
        if (IsNoPauseScene(SceneManager.GetActiveScene().name))
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
            SetPaused(!paused);

        // Keep the game frozen while paused, even if another script tries to unfreeze it.
        if (paused)
            Time.timeScale = 0f;
    }

    private void SetPaused(bool value)
    {
        paused = value;
        IsPaused = paused;
        panel.SetActive(paused);

        if (paused)
        {
            EnsureEventSystem();
            Time.timeScale = 0f;
        }
        else
        {
            // If an intro, "Not yet" or end screen is still showing, stay frozen; otherwise carry on.
            bool screenShowing = World3Screens.Instance != null && World3Screens.Instance.ScreenShowing;
            Time.timeScale = screenShowing ? 0f : 1f;
        }
    }

    // ---------- Pause screen from the prefab (matches the other screens) ----------

    private bool BuildFromPrefab()
    {
        GameObject prefab = Resources.Load<GameObject>("PauseScreen");
        if (prefab == null)
            return false;

        EnsureEventSystem();
        GameObject ui = Instantiate(prefab, transform);
        ui.name = "PauseScreen";

        // Always draw (and take clicks) on top of every other screen.
        Canvas canvas = ui.GetComponentInChildren<Canvas>(true);
        if (canvas != null)
        {
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1000;
            if (canvas.GetComponent<GraphicRaycaster>() == null)
                canvas.gameObject.AddComponent<GraphicRaycaster>();
        }

        Transform panelTransform = FindChild(ui.transform, "Pause Panel");
        panel = panelTransform != null ? panelTransform.gameObject : ui;

        HookButton(ui.transform, "Resume", () => SetPaused(false));
        HookButton(ui.transform, "Restart", RestartLevel);
        HookButton(ui.transform, "MainMenu", ReturnToMenu);

        panel.SetActive(false);
        return true;
    }

    private static void HookButton(Transform root, string buttonName, UnityEngine.Events.UnityAction action)
    {
        Transform t = FindChild(root, buttonName);
        Button button = t != null ? t.GetComponent<Button>() : null;
        if (button == null)
        {
            Debug.LogWarning($"PauseMenu: the PauseScreen prefab has no button called '{buttonName}'.");
            return;
        }
        button.onClick.AddListener(action);
    }

    private static Transform FindChild(Transform parent, string childName)
    {
        foreach (Transform child in parent)
        {
            if (child.name == childName)
                return child;
            Transform found = FindChild(child, childName);
            if (found != null)
                return found;
        }
        return null;
    }

    // ---------- Simple pause screen built in code (used if there is no prefab) ----------

    private void BuildUi()
    {
        EnsureEventSystem();
        var canvasObject = new GameObject("Pause Canvas");
        canvasObject.transform.SetParent(transform, false);
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;
        canvasObject.AddComponent<CanvasScaler>();
        canvasObject.AddComponent<GraphicRaycaster>();

        panel = new GameObject("Pause Panel");
        panel.transform.SetParent(canvasObject.transform, false);
        var image = panel.AddComponent<Image>();
        image.color = new Color(0.02f, 0.02f, 0.06f, 0.94f);
        var rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        AddText(panel.transform, "PAUSED", 56, new Vector2(0, 180));
        AddButton(panel.transform, "Resume", new Vector2(0, 50), () => SetPaused(false));
        AddButton(panel.transform, "Restart Level", new Vector2(0, -40), RestartLevel);
        AddButton(panel.transform, "Main Menu", new Vector2(0, -130), ReturnToMenu);
        panel.SetActive(false);
    }

    private static void EnsureEventSystem()
    {
        if (EventSystem.current != null || FindFirstObjectByType<EventSystem>() != null)
            return;
        var go = new GameObject("EventSystem");
        go.AddComponent<EventSystem>();
        go.AddComponent<StandaloneInputModule>();
        DontDestroyOnLoad(go);
    }

    private static TMP_Text AddText(Transform parent, string value, int size, Vector2 position)
    {
        var go = new GameObject(value);
        go.transform.SetParent(parent, false);
        var text = go.AddComponent<TextMeshProUGUI>();
        text.text = value; text.fontSize = size; text.alignment = TextAlignmentOptions.Center;
        text.color = new Color(0.7f, 0.68f, 0.9f, 1f);
        var rect = go.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(700, 90); rect.anchoredPosition = position;
        return text;
    }

    private static void AddButton(Transform parent, string label, Vector2 position, UnityEngine.Events.UnityAction action)
    {
        var go = new GameObject(label); go.transform.SetParent(parent, false);
        var image = go.AddComponent<Image>(); image.color = new Color(0.16f, 0.14f, 0.25f, 1f);
        var button = go.AddComponent<Button>(); button.onClick.AddListener(action);
        var rect = go.GetComponent<RectTransform>(); rect.sizeDelta = new Vector2(360, 64); rect.anchoredPosition = position;
        AddText(go.transform, label, 28, Vector2.zero);
    }

    private static void RestartLevel() { Time.timeScale = 1f; SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }
    private static void ReturnToMenu() { Time.timeScale = 1f; SceneManager.LoadScene(MenuSceneName); }
}