using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class AutoCutscenePlayer : MonoBehaviour
{
    public enum CutsceneEpisode
    {
        Intro_WeddingAndLoss,
        PostWorld1_HighwayGlimpse,
        PostWorld2_CryingAlone,
        PostWorld3_AllAlone,
        PostWorld4_FullPictureAndHope
    }

    [Header("1. Select Which Cutscene This Scene Plays")]
    public CutsceneEpisode episode = CutsceneEpisode.Intro_WeddingAndLoss;

    [Header("2. Exact Name of the Next Scene to Load")]
    public string nextSceneName = "Level1";

    [Header("3. Game Pixel Font (Drag your TMP_FontAsset here)")]
    public TMP_FontAsset cutsceneFont;

    [Header("4. Character & Background Sprites (Drag from Assets/Core/Art)")]
    public Sprite saadSprite;
    public Sprite ayeshaSprite;
    public Sprite backdropSprite;

    [Header("5. Audio Clips (Drag from Assets/Core/Audio)")]
    public AudioClip backgroundMusic;
    public AudioClip rainSFX;
    public AudioClip carPassingSFX;
    public AudioClip breathingSFX;

    private struct SlideData
    {
        public string titleTag;
        public string subtitle;
        public Color bgColor;
        public Color saadTint;
        public Color ayeshaTint;
        public bool showSaad;
        public bool showAyesha;
        public Vector2 saadPos;
        public Vector2 ayeshaPos;
        public float duration;
        public float startZoom;
        public float endZoom;
        public Vector2 panDirection;
        public bool triggerCarSFX;
        public bool triggerRainSFX;
        public bool triggerBreathingSFX;
        public bool isCrashSlide;
        public bool isHopeSlide;
    }

    private CanvasGroup fadeGroup;
    private RectTransform artContainer;
    private Image bgImage;
    private Image saadImage;
    private Image ayeshaImage;
    private Image lightBeamImage;
    private Image flashOverlay;
    private TextMeshProUGUI subtitleText;
    private TextMeshProUGUI headerText;
    private AudioSource musicSource;
    private AudioSource sfxSource;

    private bool skipSlideRequested;
    private bool isTransitioningOut;
    private Coroutine mainRoutine;

    private const float MusicTargetVolume = 0.45f;
    private const float AudioFadeDuration = 0.85f;

    private void Start()
    {
        Time.timeScale = 1f;
        ResolveGameFont();
        SetupAudio();
        BuildCutsceneUI();
        List<SlideData> sequence = GetEpisodeSlides(episode);
        mainRoutine = StartCoroutine(RunCutscene(sequence));
    }

    private void ResolveGameFont()
    {
        if (cutsceneFont != null) return;

        TMP_FontAsset[] loadedFonts = Resources.FindObjectsOfTypeAll<TMP_FontAsset>();
        foreach (TMP_FontAsset f in loadedFonts)
        {
            if (f != null && !f.name.Contains("LiberationSans"))
            {
                cutsceneFont = f;
                return;
            }
        }
        if (loadedFonts.Length > 0) cutsceneFont = loadedFonts[0];
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0))
        {
            skipSlideRequested = true;
        }
    }

    private void SetupAudio()
    {
        // Smoothly fade down any leftover AudioSources from the previous scene instead of abrupt cuts
        foreach (AudioSource src in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
        {
            if (src != null && src.isPlaying && src.gameObject != gameObject)
            {
                StartCoroutine(FadeExternalAudioSource(src, 0f, 0.6f, stopWhenDone: true));
            }
        }

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.volume = 0f;
        if (backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.Play();
            StartCoroutine(FadeAudioSource(musicSource, MusicTargetVolume, AudioFadeDuration));
        }

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.volume = 0.75f;
    }

    private IEnumerator FadeAudioSource(AudioSource source, float targetVolume, float duration)
    {
        if (source == null) yield break;
        float startVolume = source.volume;
        float elapsed = 0f;
        while (elapsed < duration && source != null)
        {
            elapsed += Time.unscaledDeltaTime;
            source.volume = Mathf.Lerp(startVolume, targetVolume, elapsed / duration);
            yield return null;
        }
        if (source != null) source.volume = targetVolume;
    }

    private IEnumerator FadeExternalAudioSource(AudioSource source, float targetVolume, float duration, bool stopWhenDone)
    {
        yield return FadeAudioSource(source, targetVolume, duration);
        if (stopWhenDone && source != null)
        {
            source.Stop();
            source.volume = 1f; // Restore default volume so AudioManager works normally in the next level
        }
    }

    private Sprite CreateSoftGlowSprite(int size = 128)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
        float maxDist = size * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), center) / maxDist;
                float alpha = Mathf.Clamp01(1f - dist);
                alpha = alpha * alpha * (3f - 2f * alpha); // smooth radial falloff
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    private void BuildCutsceneUI()
    {
        GameObject canvasObj = new GameObject("CutsceneCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 200;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        // Solid Black Backdrop
        GameObject rootBg = CreateUIObject("BlackBackdrop", canvasObj.transform);
        StretchFull(rootBg.GetComponent<RectTransform>());
        rootBg.AddComponent<Image>().color = Color.black;

        // Animated Stage Container
        GameObject containerObj = CreateUIObject("AnimatedStage", canvasObj.transform);
        artContainer = containerObj.GetComponent<RectTransform>();
        StretchFull(artContainer);
        fadeGroup = containerObj.AddComponent<CanvasGroup>();
        fadeGroup.alpha = 1f;

        bgImage = containerObj.AddComponent<Image>();
        if (backdropSprite != null) bgImage.sprite = backdropSprite;

        // Soft Radial Light Glow (replaces the solid rectangle)
        GameObject beamObj = CreateUIObject("LightGlow", containerObj.transform);
        RectTransform beamRect = beamObj.GetComponent<RectTransform>();
        beamRect.sizeDelta = new Vector2(560f, 560f);
        lightBeamImage = beamObj.AddComponent<Image>();
        lightBeamImage.sprite = CreateSoftGlowSprite();
        lightBeamImage.color = new Color(1f, 0.9f, 0.6f, 0f);
        lightBeamImage.raycastTarget = false;

        // Saad Character Image
        GameObject saadObj = CreateUIObject("SaadSprite", containerObj.transform);
        RectTransform saadRect = saadObj.GetComponent<RectTransform>();
        saadRect.sizeDelta = new Vector2(260f, 340f);
        saadImage = saadObj.AddComponent<Image>();
        saadImage.preserveAspect = true;
        if (saadSprite != null) saadImage.sprite = saadSprite;

        // Ayesha Character Image
        GameObject ayeshaObj = CreateUIObject("AyeshaSprite", containerObj.transform);
        RectTransform ayeshaRect = ayeshaObj.GetComponent<RectTransform>();
        ayeshaRect.sizeDelta = new Vector2(250f, 330f);
        ayeshaImage = ayeshaObj.AddComponent<Image>();
        ayeshaImage.preserveAspect = true;
        if (ayeshaSprite != null) ayeshaImage.sprite = ayeshaSprite;

        // Flash Overlay (headlights/impact)
        GameObject flashObj = CreateUIObject("FlashOverlay", containerObj.transform);
        StretchFull(flashObj.GetComponent<RectTransform>());
        flashOverlay = flashObj.AddComponent<Image>();
        flashOverlay.color = new Color(1f, 1f, 1f, 0f);
        flashOverlay.raycastTarget = false;

        // Letterbox Bars
        CreateLetterboxBar(canvasObj.transform, true);
        CreateLetterboxBar(canvasObj.transform, false);

        // Header Text (TextMeshPro)
        GameObject headerObj = CreateUIObject("HeaderText", canvasObj.transform);
        RectTransform headerRect = headerObj.GetComponent<RectTransform>();
        headerRect.anchorMin = new Vector2(0.1f, 0.88f);
        headerRect.anchorMax = new Vector2(0.9f, 0.96f);
        headerRect.offsetMin = Vector2.zero;
        headerRect.offsetMax = Vector2.zero;

        headerText = headerObj.AddComponent<TextMeshProUGUI>();
        if (cutsceneFont != null) headerText.font = cutsceneFont;
        headerText.fontSize = 26f;
        headerText.alignment = TextAlignmentOptions.Center;
        headerText.color = new Color(0.82f, 0.78f, 0.96f, 0.95f);

        // Subtitle Text (TextMeshPro)
        GameObject subObj = CreateUIObject("SubtitleText", canvasObj.transform);
        RectTransform subRect = subObj.GetComponent<RectTransform>();
        subRect.anchorMin = new Vector2(0.10f, 0.03f);
        subRect.anchorMax = new Vector2(0.90f, 0.17f);
        subRect.offsetMin = Vector2.zero;
        subRect.offsetMax = Vector2.zero;

        subtitleText = subObj.AddComponent<TextMeshProUGUI>();
        if (cutsceneFont != null) subtitleText.font = cutsceneFont;
        subtitleText.fontSize = 30f;
        subtitleText.alignment = TextAlignmentOptions.Center;
        subtitleText.color = Color.white;

        // Skip Button (TextMeshPro)
        GameObject skipObj = CreateUIObject("SkipButton", canvasObj.transform);
        RectTransform skipRect = skipObj.GetComponent<RectTransform>();
        skipRect.anchorMin = new Vector2(0.86f, 0.89f);
        skipRect.anchorMax = new Vector2(0.97f, 0.96f);
        skipRect.offsetMin = Vector2.zero;
        skipRect.offsetMax = Vector2.zero;

        Image skipBg = skipObj.AddComponent<Image>();
        skipBg.color = new Color(1f, 1f, 1f, 0.2f);
        Button skipBtn = skipObj.AddComponent<Button>();
        skipBtn.onClick.AddListener(SkipEntireCutscene);

        GameObject skipLabelObj = CreateUIObject("SkipLabel", skipObj.transform);
        StretchFull(skipLabelObj.GetComponent<RectTransform>());
        TextMeshProUGUI skipLabel = skipLabelObj.AddComponent<TextMeshProUGUI>();
        if (cutsceneFont != null) skipLabel.font = cutsceneFont;
        skipLabel.text = "SKIP >>";
        skipLabel.fontSize = 20f;
        skipLabel.alignment = TextAlignmentOptions.Center;
        skipLabel.color = Color.white;
    }

    private void CreateLetterboxBar(Transform parent, bool top)
    {
        GameObject bar = CreateUIObject(top ? "TopBar" : "BottomBar", parent);
        RectTransform rect = bar.GetComponent<RectTransform>();
        rect.anchorMin = top ? new Vector2(0f, 0.86f) : new Vector2(0f, 0f);
        rect.anchorMax = top ? new Vector2(1f, 1f) : new Vector2(1f, 0.18f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        Image img = bar.AddComponent<Image>();
        img.color = Color.black;
        img.raycastTarget = false;
    }

    private void ApplySlideVisuals(SlideData slide)
    {
        bgImage.color = slide.bgColor;

        saadImage.gameObject.SetActive(slide.showSaad);
        saadImage.color = slide.saadTint;
        saadImage.rectTransform.anchoredPosition = slide.saadPos;

        ayeshaImage.gameObject.SetActive(slide.showAyesha);
        ayeshaImage.color = slide.ayeshaTint;
        ayeshaImage.rectTransform.anchoredPosition = slide.ayeshaPos;

        if (slide.isHopeSlide)
        {
            lightBeamImage.color = new Color(1f, 0.88f, 0.55f, 0.65f);
            lightBeamImage.rectTransform.anchoredPosition = new Vector2(120f, 10f);
        }
        else if (slide.isCrashSlide)
        {
            lightBeamImage.color = new Color(1f, 0.95f, 0.85f, 0.45f);
            lightBeamImage.rectTransform.anchoredPosition = Vector2.zero;
        }
        else
        {
            lightBeamImage.color = new Color(1f, 1f, 1f, 0f);
        }
    }

    private IEnumerator RunCutscene(List<SlideData> slides)
    {
        for (int i = 0; i < slides.Count; i++)
        {
            skipSlideRequested = false;
            SlideData slide = slides[i];

            headerText.text = slide.titleTag;
            subtitleText.text = "";
            ApplySlideVisuals(slide);

            artContainer.localScale = Vector3.one * slide.startZoom;
            artContainer.anchoredPosition = Vector2.zero;

            if (slide.triggerRainSFX && rainSFX != null) sfxSource.PlayOneShot(rainSFX);
            if (slide.triggerCarSFX && carPassingSFX != null) sfxSource.PlayOneShot(carPassingSFX);
            if (slide.triggerBreathingSFX && breathingSFX != null) sfxSource.PlayOneShot(breathingSFX);

            yield return StartCoroutine(FadeCanvas(0f, 1f, 0.65f));

            float elapsed = 0f;
            int totalChars = slide.subtitle.Length;

            while (elapsed < slide.duration && !skipSlideRequested)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / slide.duration);
                float smoothT = t * t * (3f - 2f * t);

                float currentZoom = Mathf.Lerp(slide.startZoom, slide.endZoom, smoothT);
                artContainer.localScale = Vector3.one * currentZoom;
                artContainer.anchoredPosition = Vector2.Lerp(Vector2.zero, slide.panDirection, smoothT);

                int visibleChars = Mathf.Clamp(Mathf.FloorToInt((elapsed / (slide.duration * 0.65f)) * totalChars), 0, totalChars);
                subtitleText.text = slide.subtitle.Substring(0, visibleChars);

                if (slide.isCrashSlide && t > 0.6f)
                {
                    float flashAlpha = Mathf.PingPong((t - 0.6f) * 6f, 0.8f);
                    flashOverlay.color = new Color(1f, 1f, 1f, flashAlpha);
                }
                else
                {
                    flashOverlay.color = new Color(1f, 1f, 1f, 0f);
                }

                yield return null;
            }

            subtitleText.text = slide.subtitle;
            if (skipSlideRequested)
            {
                skipSlideRequested = false;
                yield return new WaitForSecondsRealtime(0.3f);
            }

            // On the final slide, fade audio out together with the visual fade-out
            if (i == slides.Count - 1)
            {
                StartCoroutine(FadeAudioSource(musicSource, 0f, AudioFadeDuration));
                StartCoroutine(FadeAudioSource(sfxSource, 0f, AudioFadeDuration));
            }

            yield return StartCoroutine(FadeCanvas(1f, 0f, 0.75f));
            flashOverlay.color = new Color(1f, 1f, 1f, 0f);
        }

        LoadNextSceneImmediate();
    }

    private IEnumerator FadeCanvas(float from, float to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            fadeGroup.alpha = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }
        fadeGroup.alpha = to;
    }

    public void SkipEntireCutscene()
    {
        if (isTransitioningOut) return;
        isTransitioningOut = true;
        if (mainRoutine != null) StopCoroutine(mainRoutine);
        StartCoroutine(FadeOutAndLoad());
    }

    private IEnumerator FadeOutAndLoad()
    {
        StartCoroutine(FadeAudioSource(musicSource, 0f, 0.45f));
        StartCoroutine(FadeAudioSource(sfxSource, 0f, 0.45f));
        yield return StartCoroutine(FadeCanvas(fadeGroup.alpha, 0f, 0.45f));
        LoadNextSceneImmediate();
    }

    private void LoadNextSceneImmediate()
    {
        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }

    private List<SlideData> GetEpisodeSlides(CutsceneEpisode ep)
    {
        switch (ep)
        {
            case CutsceneEpisode.Intro_WeddingAndLoss:
                return new List<SlideData>
                {
                    new SlideData {
                        titleTag = "ACT I - BEFORE THE GRAY",
                        subtitle = "It started with a chance meeting... and a warmth Saad thought would never fade.",
                        bgColor = new Color(0.85f, 0.60f, 0.42f),
                        showSaad = true, saadTint = Color.white, saadPos = new Vector2(-130f, -10f),
                        showAyesha = true, ayeshaTint = Color.white, ayeshaPos = new Vector2(130f, -10f),
                        duration = 4.5f, startZoom = 1.0f, endZoom = 1.12f, panDirection = new Vector2(0f, 15f)
                    },
                    new SlideData {
                        titleTag = "ACT I - THE PROMISE",
                        subtitle = "Saad and Ayesha got married, promising to face every tomorrow side by side.",
                        bgColor = new Color(0.92f, 0.75f, 0.48f),
                        showSaad = true, saadTint = Color.white, saadPos = new Vector2(-85f, -10f),
                        showAyesha = true, ayeshaTint = Color.white, ayeshaPos = new Vector2(85f, -10f),
                        duration = 4.5f, startZoom = 1.12f, endZoom = 1.0f, panDirection = new Vector2(-12f, 0f)
                    },
                    new SlideData {
                        titleTag = "PRESENT - THE SILENCE",
                        subtitle = "Until the color drained from the world... leaving Saad alone with a grief too heavy to carry.",
                        bgColor = new Color(0.14f, 0.15f, 0.18f),
                        showSaad = true, saadTint = new Color(0.55f, 0.58f, 0.65f), saadPos = new Vector2(-180f, -25f),
                        showAyesha = true, ayeshaTint = new Color(0.4f, 0.45f, 0.55f, 0.22f), ayeshaPos = new Vector2(180f, -25f),
                        duration = 5.5f, startZoom = 1.0f, endZoom = 1.15f, panDirection = new Vector2(0f, -15f),
                        triggerBreathingSFX = true
                    }
                };

            case CutsceneEpisode.PostWorld1_HighwayGlimpse:
                return new List<SlideData>
                {
                    new SlideData {
                        titleTag = "ACT II - THE HIGHWAY",
                        subtitle = "A late night. Rain streaking across the windshield as Saad and Ayesha merged onto the highway...",
                        bgColor = new Color(0.10f, 0.14f, 0.22f),
                        showSaad = true, saadTint = new Color(0.75f, 0.82f, 0.95f), saadPos = new Vector2(-90f, -10f),
                        showAyesha = true, ayeshaTint = new Color(0.75f, 0.82f, 0.95f), ayeshaPos = new Vector2(90f, -10f),
                        duration = 5.0f, startZoom = 1.0f, endZoom = 1.22f, panDirection = new Vector2(0f, 10f),
                        triggerRainSFX = true, triggerCarSFX = true
                    }
                };

            case CutsceneEpisode.PostWorld2_CryingAlone:
                return new List<SlideData>
                {
                    new SlideData {
                        titleTag = "ACT II - THE QUIET HOUSE",
                        subtitle = "Every corner of the room still echoes with her voice. Saad breaks down, crying all alone.",
                        bgColor = new Color(0.11f, 0.13f, 0.18f),
                        showSaad = true, saadTint = new Color(0.50f, 0.56f, 0.68f), saadPos = new Vector2(0f, -30f),
                        showAyesha = false,
                        duration = 5.5f, startZoom = 1.05f, endZoom = 1.18f, panDirection = new Vector2(10f, -10f),
                        triggerRainSFX = true, triggerBreathingSFX = true
                    }
                };

            case CutsceneEpisode.PostWorld3_AllAlone:
                return new List<SlideData>
                {
                    new SlideData {
                        titleTag = "ACT III - ALL ALONE",
                        subtitle = "Days blur together. Surrounded by a world that kept moving, Saad stands completely alone.",
                        bgColor = new Color(0.16f, 0.16f, 0.19f),
                        showSaad = true, saadTint = new Color(0.60f, 0.60f, 0.65f), saadPos = new Vector2(-120f, -15f),
                        showAyesha = false,
                        duration = 5.5f, startZoom = 1.15f, endZoom = 1.0f, panDirection = new Vector2(0f, 15f),
                        triggerBreathingSFX = true
                    }
                };

            case CutsceneEpisode.PostWorld4_FullPictureAndHope:
            default:
                return new List<SlideData>
                {
                    new SlideData {
                        titleTag = "THE TRUTH - THE HIGHWAY",
                        subtitle = "They had taken the highway that night hoping for a quiet drive together.",
                        bgColor = new Color(0.12f, 0.16f, 0.24f),
                        showSaad = true, saadTint = Color.white, saadPos = new Vector2(-90f, -10f),
                        showAyesha = true, ayeshaTint = Color.white, ayeshaPos = new Vector2(90f, -10f),
                        duration = 4.5f, startZoom = 1.0f, endZoom = 1.15f, panDirection = new Vector2(0f, 0f),
                        triggerCarSFX = true
                    },
                    new SlideData {
                        titleTag = "THE TRUTH - THE ACCIDENT",
                        subtitle = "Blinding headlights. The screech of tires. In a split second, the crash took Ayesha away forever.",
                        bgColor = new Color(0.24f, 0.07f, 0.07f),
                        showSaad = true, saadTint = new Color(0.8f, 0.7f, 0.7f), saadPos = new Vector2(-110f, -15f),
                        showAyesha = true, ayeshaTint = new Color(1f, 1f, 1f, 0.35f), ayeshaPos = new Vector2(110f, -15f),
                        isCrashSlide = true,
                        duration = 5.0f, startZoom = 1.0f, endZoom = 1.28f, panDirection = new Vector2(0f, 0f),
                        triggerCarSFX = true
                    },
                    new SlideData {
                        titleTag = "AFTERMATH - DEVASTATION",
                        subtitle = "Saad survived, shattered by grief and devastation, feeling as though his own world had ended.",
                        bgColor = new Color(0.10f, 0.10f, 0.13f),
                        showSaad = true, saadTint = new Color(0.5f, 0.52f, 0.58f), saadPos = new Vector2(0f, -25f),
                        showAyesha = false,
                        duration = 5.0f, startZoom = 1.15f, endZoom = 1.0f, panDirection = new Vector2(0f, -10f),
                        triggerBreathingSFX = true
                    },
                    new SlideData {
                        titleTag = "STILL HERE - REACHING OUT",
                        subtitle = "Yet her memory deserves more than surrender. Saad steps toward the light - vowing to seek help, reach out, and never give up.",
                        bgColor = new Color(0.36f, 0.28f, 0.18f),
                        showSaad = true, saadTint = Color.white, saadPos = new Vector2(-60f, -10f),
                        showAyesha = false,
                        isHopeSlide = true,
                        duration = 6.5f, startZoom = 1.0f, endZoom = 1.16f, panDirection = new Vector2(0f, 15f)
                    }
                };
        }
    }

    private GameObject CreateUIObject(string name, Transform parent)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        obj.AddComponent<RectTransform>();
        return obj;
    }

    private void StretchFull(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}