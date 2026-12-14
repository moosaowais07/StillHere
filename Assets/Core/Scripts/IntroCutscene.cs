using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class IntroCutscene : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "Level1";
    [SerializeField] private Sprite saadSprite;
    [SerializeField] private Sprite ayeshaSprite;
    [SerializeField] private Sprite backgroundSprite;
    [SerializeField] private TMP_FontAsset introFont;
    private TextMeshProUGUI caption;
    private RectTransform saad;
    private RectTransform ayesha;
    private TextMeshProUGUI symbol;
    private CanvasGroup cutsceneGroup;

    private void Start()
    {
        Time.timeScale = 1f;
        if (Camera.main == null)
        {
            var cameraObject = new GameObject("Intro Camera");
            var camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.015f, 0.02f, 0.06f, 1f);
            cameraObject.tag = "MainCamera";
        }
        BuildCanvas();
        StartCoroutine(Play());
    }

    private void BuildCanvas()
    {
        var canvasObject = new GameObject("Intro Cutscene Canvas");
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 2000;
        cutsceneGroup = canvasObject.AddComponent<CanvasGroup>();
        canvasObject.AddComponent<CanvasScaler>();

        var background = new GameObject("Background");
        background.transform.SetParent(canvasObject.transform, false);
        var image = background.AddComponent<Image>();
        image.sprite = backgroundSprite;
        image.color = backgroundSprite != null ? Color.white : new Color(0.015f, 0.02f, 0.06f, 1f);
        image.preserveAspect = false;
        var backgroundRect = background.GetComponent<RectTransform>();
        backgroundRect.anchorMin = Vector2.zero;
        backgroundRect.anchorMax = Vector2.one;
        backgroundRect.offsetMin = backgroundRect.offsetMax = Vector2.zero;
        if (backgroundSprite == null)
        {
            CreateBackdropRect(canvasObject.transform, "Simple Ground",
                new Color(0.035f, 0.04f, 0.07f, 1f), new Vector2(0f, -250f), new Vector2(1800f, 300f));
            CreateBackdropRect(canvasObject.transform, "Simple Horizon",
                new Color(0.1f, 0.12f, 0.2f, 1f), new Vector2(0f, -40f), new Vector2(1800f, 90f));
        }

        var textObject = new GameObject("Caption");
        textObject.transform.SetParent(canvasObject.transform, false);
        caption = textObject.AddComponent<TextMeshProUGUI>();
        caption.font = introFont;
        caption.alignment = TextAlignmentOptions.Center;
        caption.fontSize = 30f;
        caption.enableAutoSizing = true;
        caption.fontSizeMin = 18f;
        caption.fontSizeMax = 34f;
        caption.enableWordWrapping = true;
        caption.color = new Color(1f, 0.88f, 0.63f, 1f);
        var textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.1f, 0.78f);
        textRect.anchorMax = new Vector2(0.9f, 0.94f);
        textRect.offsetMin = textRect.offsetMax = Vector2.zero;

        saad = CreateSprite(canvasObject.transform, saadSprite, new Vector2(-180f, -60f));
        ayesha = CreateSprite(canvasObject.transform, ayeshaSprite, new Vector2(180f, -60f));
    }

    private IEnumerator Play()
    {
        yield return Show("Saad and Ayesha met", 1.8f);
        yield return Show("They fell in love", 1.8f);
        yield return MoveTogether(2.2f);
        symbol = CreateSymbol("♥", new Color(1f, 0.35f, 0.48f, 1f), new Vector2(0f, 70f));
        yield return Show("Together", 2.2f);
        symbol.text = "♥";
        symbol.color = new Color(1f, 0.82f, 0.38f, 1f);
        yield return Show("They got married", 2.4f);
        symbol.text = "";
        yield return Show("For a while, everything was fine", 2.2f);
        yield return PlayCrisis();
        SceneManager.LoadScene(nextSceneName);
    }

    private IEnumerator PlayCrisis()
    {
        if (symbol != null) symbol.text = "";
        if (ayesha != null)
        {
            for (float t = 0f; t < 0.8f; t += Time.unscaledDeltaTime)
            {
                ayesha.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f - t / 0.8f);
                yield return null;
            }
            ayesha.gameObject.SetActive(false);
        }

        if (caption != null)
        {
            caption.text = "But then Saad reached a\nbreaking point";
            caption.alpha = 1f;
        }
        if (saad != null)
        {
            for (float t = 0f; t < 1.4f; t += Time.unscaledDeltaTime)
            {
                float p = t / 1.4f;
                saad.anchoredPosition = Vector2.Lerp(saad.anchoredPosition, new Vector2(0f, -135f), p);
                saad.localScale = Vector3.Lerp(Vector3.one, new Vector3(0.82f, 0.82f, 1f), p);
                yield return null;
            }
        }

        yield return new WaitForSecondsRealtime(1.4f);
        if (caption != null)
            caption.text = "The moment fades...";
        for (float t = 0f; t < 1.2f; t += Time.unscaledDeltaTime)
        {
            if (cutsceneGroup != null)
                cutsceneGroup.alpha = 1f - t / 1.2f;
            yield return null;
        }
    }

    private IEnumerator MoveTogether(float duration)
    {
        float startSaad = saad != null ? saad.anchoredPosition.x : -180f;
        float startAyesha = ayesha != null ? ayesha.anchoredPosition.x : 180f;
        for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
        {
            float p = elapsed / duration;
            if (saad != null) saad.anchoredPosition = new Vector2(Mathf.Lerp(startSaad, -95f, p), -60f);
            if (ayesha != null) ayesha.anchoredPosition = new Vector2(Mathf.Lerp(startAyesha, 95f, p), -60f);
            yield return null;
        }
    }

    private static RectTransform CreateSprite(Transform parent, Sprite sprite, Vector2 position)
    {
        if (sprite == null)
            return null;
        var go = new GameObject(sprite.name);
        go.transform.SetParent(parent, false);
        var image = go.AddComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = true;
        var rect = go.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(260f, 360f);
        rect.anchoredPosition = position;
        return rect;
    }

    private static RectTransform CreateBackdropRect(Transform parent, string name, Color color,
        Vector2 position, Vector2 size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var image = go.AddComponent<Image>();
        image.color = color;
        var rect = go.GetComponent<RectTransform>();
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        return rect;
    }

    private static TextMeshProUGUI CreateSymbol(string value, Color color, Vector2 position)
    {
        var go = new GameObject("Visual Symbol");
        go.transform.SetParent(GameObject.Find("Intro Cutscene Canvas").transform, false);
        var text = go.AddComponent<TextMeshProUGUI>();
        text.font = FindFirstObjectByType<IntroCutscene>()?.introFont;
        text.text = value;
        text.fontSize = 72f;
        text.alignment = TextAlignmentOptions.Center;
        text.color = color;
        var rect = go.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(500f, 100f);
        rect.anchoredPosition = position;
        return text;
    }

    private IEnumerator Show(string text, float duration)
    {
        caption.text = text;
        caption.alpha = 0f;
        for (float t = 0f; t < 0.65f; t += Time.unscaledDeltaTime)
        {
            caption.alpha = t / 0.65f;
            yield return null;
        }
        caption.alpha = 1f;
        yield return new WaitForSecondsRealtime(duration);
        for (float t = 0f; t < 0.65f; t += Time.unscaledDeltaTime)
        {
            caption.alpha = 1f - t / 0.65f;
            yield return null;
        }
    }
}
