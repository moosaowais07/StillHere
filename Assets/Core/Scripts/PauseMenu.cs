using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public sealed class PauseMenu : MonoBehaviour
{
    public static bool IsPaused { get; private set; }
    private static PauseMenu instance;
    private GameObject panel;
    private bool paused;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Install()
    {
        if (SceneManager.GetActiveScene().name == "MainMenu")
            return;
        if (FindFirstObjectByType<PauseMenu>() == null)
            new GameObject("Pause Menu").AddComponent<PauseMenu>();
    }

    private void Awake()
    {
        if (instance != null && instance != this) { Destroy(gameObject); return; }
        instance = this;
        DontDestroyOnLoad(gameObject);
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
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            SetPaused(!paused);
    }

    private void SetPaused(bool value)
    {
        paused = value;
        IsPaused = paused;
        panel.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f;
    }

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
        if (EventSystem.current != null)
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
    private static void ReturnToMenu() { Time.timeScale = 1f; SceneManager.LoadScene("MainMenu"); }
}
