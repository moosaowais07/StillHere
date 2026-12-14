using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace GrayFields
{
    [RequireComponent(typeof(WeightSystem))]
    public class World1PlayerState : MonoBehaviour
    {
        [SerializeField] private CanvasGroup introScreen;
        [SerializeField] private Transform titleCard;
        [SerializeField] private GameObject notYetScreen;

        [Header("End screen")]
        [SerializeField] private CanvasGroup endScreen;
        [SerializeField] private float endFadeTime = 1.5f;
        [SerializeField] private Sprite ayeshaSprite;

        private WeightSystem weight;
        private PlayerController movement;
        private Rigidbody2D body;
        private bool screenShowing;
        private bool worldCompleted;

        public bool IsPlaying => !worldCompleted && !screenShowing;

        private void Awake()
        {
            weight = GetComponent<WeightSystem>();
            movement = GetComponent<PlayerController>();
            body = GetComponent<Rigidbody2D>();

            if (endScreen != null)
                endScreen.gameObject.SetActive(false); // hidden until the world is complete
        }

        private IEnumerator Start()
        {
            if (introScreen == null)
                yield break;

            yield return ShowDuringGameplayPause(PlayIntro());
        }

        private IEnumerator PlayIntro()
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

        public void TakeHit()
        {
            if (IsPlaying)
            {
                weight.AddHitWeight();
                AudioManager.Play("Hurt");
            }
        }

        public void RespawnAfterFall()
        {
            if (worldCompleted || screenShowing)
                return;

            CheckpointManager manager = FindFirstObjectByType<CheckpointManager>();
            if (manager == null)
            {
                Debug.LogWarning("CheckpointManager not found!");
                return;
            }

            bool resetWeight = weight.IsAtMaximumWeight;
            if (notYetScreen == null)
            {
                RespawnAtCheckpoint(manager, resetWeight);
                return;
            }

            StartCoroutine(ShowDuringGameplayPause(ShowNotYet(manager, resetWeight)));
        }

        private IEnumerator ShowNotYet(CheckpointManager manager, bool resetWeight)
        {
            AudioManager.Play("Pause");
            notYetScreen.SetActive(true);
            yield return new WaitForSecondsRealtime(2f);
            if (manager != null)
                RespawnAtCheckpoint(manager, resetWeight);
            notYetScreen.SetActive(false);
        }

        private void RespawnAtCheckpoint(CheckpointManager manager, bool resetWeight)
        {
            manager.RespawnPlayer(gameObject);
            if (resetWeight)
                weight.ResetWeight();
        }

        private IEnumerator ShowDuringGameplayPause(IEnumerator screen)
        {
            screenShowing = true;
            bool movementEnabled = movement != null && movement.enabled;
            bool weightEnabled = weight.enabled;
            bool bodySimulated = body != null && body.simulated;

            if (movement != null)
                movement.enabled = false;
            weight.enabled = false;
            if (body != null)
                body.simulated = false;

            yield return screen;

            weight.enabled = weightEnabled;
            if (!worldCompleted)
            {
                if (movement != null)
                    movement.enabled = movementEnabled;
                if (body != null)
                    body.simulated = bodySimulated;
            }
            screenShowing = false;
        }

        public void CompleteWorld()
        {
            if (worldCompleted)
                return;

            worldCompleted = true;
            if (movement != null)
                movement.enabled = false;
            if (body != null)
            {
                body.linearVelocity = Vector2.zero;
                body.simulated = false;
            }

            StartCoroutine(ShowEndThenLoad());
        }

        // World 1 Complete screen first, then the highway cutscene, then World 2.
        private IEnumerator ShowEndThenLoad()
        {
            yield return new WaitForSecondsRealtime(1f);

            // 1. Fade in the "World 1 Complete" screen and let the player read it.
            if (endScreen != null)
            {
                endScreen.gameObject.SetActive(true);
                endScreen.alpha = 0f;
                for (float elapsed = 0f; elapsed < endFadeTime; elapsed += Time.unscaledDeltaTime)
                {
                    endScreen.alpha = elapsed / endFadeTime;
                    yield return null;
                }
                endScreen.alpha = 1f;

                yield return new WaitForSecondsRealtime(3f);
            }

            // 2. Play the highway cutscene on top of it.
            yield return PlayHighwayCutscene();

            // 3. Hide the end screen so it doesn't flash back when the cutscene closes, then load World 2.
            if (endScreen != null)
                endScreen.gameObject.SetActive(false);

            yield return LoadRoadHome(0f);
        }

        private IEnumerator PlayHighwayCutscene()
        {
            var canvasObject = new GameObject("World 1 Highway Cutscene");
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 2000;
            canvasObject.AddComponent<CanvasScaler>();
            var background = new GameObject("Highway Night");
            background.transform.SetParent(canvasObject.transform, false);
            var backgroundImage = background.AddComponent<Image>();
            backgroundImage.color = new Color(0.035f, 0.07f, 0.16f, 1f);
            var backgroundRect = background.GetComponent<RectTransform>();
            backgroundRect.anchorMin = Vector2.zero;
            backgroundRect.anchorMax = Vector2.one;
            backgroundRect.offsetMin = backgroundRect.offsetMax = Vector2.zero;

            CreateCutsceneRect(canvasObject.transform, "Road", new Color(0.11f, 0.115f, 0.14f, 1f),
                new Vector2(0f, -170f), new Vector2(1800f, 420f));
            CreateCutsceneRect(canvasObject.transform, "LeftShoulder", new Color(0.85f, 0.68f, 0.32f, 1f),
                new Vector2(-430f, -170f), new Vector2(10f, 420f));
            CreateCutsceneRect(canvasObject.transform, "RightShoulder", new Color(0.85f, 0.68f, 0.32f, 1f),
                new Vector2(430f, -170f), new Vector2(10f, 420f));
            for (int i = 0; i < 4; i++)
            {
                float y = -90f - i * 78f;
                float width = 55f + i * 24f;
                CreateCutsceneRect(canvasObject.transform, "LaneMarking", new Color(0.95f, 0.84f, 0.5f, 1f),
                    new Vector2(0f, y), new Vector2(width, 10f));
            }
            var caption = CreateCutsceneText(canvasObject.transform, "The highway ahead", new Vector2(0f, 140f));

            var saad = CreateCutsceneSprite(canvasObject.transform, movement.GetComponent<SpriteRenderer>().sprite,
                new Vector2(-170f, -100f));
            var ayesha = CreateCutsceneSprite(canvasObject.transform, ayeshaSprite, new Vector2(170f, -100f));
            if (ayesha == null)
                Debug.LogWarning("World 1 highway cutscene could not find the Ayesha sprite.", this);

            yield return new WaitForSecondsRealtime(1.5f);
            caption.text = "Saad and Ayesha leave together";
            for (float elapsed = 0f; elapsed < 3f; elapsed += Time.unscaledDeltaTime)
            {
                float progress = elapsed / 3f;
                if (saad != null) saad.anchoredPosition = new Vector2(Mathf.Lerp(-170f, 70f, progress), -100f);
                if (ayesha != null) ayesha.anchoredPosition = new Vector2(Mathf.Lerp(170f, 410f, progress), -100f);
                yield return null;
            }
            caption.text = "Somewhere beyond the lights";
            yield return new WaitForSecondsRealtime(1f);
            Destroy(canvasObject);
        }

        private static RectTransform CreateCutsceneSprite(Transform parent, Sprite sprite, Vector2 position)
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

        private static TextMeshProUGUI CreateCutsceneText(Transform parent, string value, Vector2 position)
        {
            var go = new GameObject("Cutscene Caption");
            go.transform.SetParent(parent, false);
            var text = go.AddComponent<TextMeshProUGUI>();
            text.text = value;
            text.fontSize = 34f;
            text.alignment = TextAlignmentOptions.Center;
            text.color = new Color(0.82f, 0.78f, 0.96f, 1f);
            var rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(1000f, 80f);
            rect.anchoredPosition = position;
            return text;
        }

        private static RectTransform CreateCutsceneRect(Transform parent, string name, Color color,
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

        private IEnumerator LoadRoadHome(float delay)
        {
            if (delay > 0f)
                yield return new WaitForSecondsRealtime(delay);

            const string roadHomePath = "Assets/World2_RoadHome/Scenes/SampleScene.unity";
            int buildIndex = SceneUtility.GetBuildIndexByScenePath(roadHomePath);
            if (buildIndex < 0)
            {
                Debug.LogError($"World 1 could not start Road Home. The running scene list does not include '{roadHomePath}'.", this);
                yield break;
            }

            PlayerHealth.ResetCheckpoint();
            SceneManager.LoadScene(buildIndex);
        }
    }
}