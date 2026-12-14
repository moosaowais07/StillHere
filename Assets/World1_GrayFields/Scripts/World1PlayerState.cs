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

        // World 1 Complete screen first, then load the Post-World 1 cutscene scene.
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
                endScreen.gameObject.SetActive(false);
            }

            // 2. Load Cutscene_PostWorld1 directly (old inline highway cutscene removed).
            yield return LoadRoadHome(0f);
        }

        private IEnumerator LoadRoadHome(float delay)
        {
            if (delay > 0f)
                yield return new WaitForSecondsRealtime(delay);

            PlayerHealth.ResetCheckpoint();
            SceneManager.LoadScene("Cutscene_PostWorld1");
        }
    }
}