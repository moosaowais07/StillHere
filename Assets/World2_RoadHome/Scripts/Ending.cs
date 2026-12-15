using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class Ending : MonoBehaviour
{
    public ParticleSystem rain;
    public CarSpawner carSpawner;
    public PanicMeter panicMeter;
    public Light2D globalLight;
    public TruckBoss truckBoss;
    public GameObject completeScreen;
    public CanvasGroup fadeScreen;
    public string nextScene = "";

    public float brightenTo = 1f;
    public float brightenTime = 4f;
    public bool requireBreathe = true;
    public float breatheSeconds = 5f;
    public float ponderTime = 3f;
    public float fadeTime = 2f;

    public CameraFollow cameraFollow;
    public Transform sceneFocus;
    public float panSmooth = 1.5f;
    public float zoomOutTo = 6.5f;

    [Tooltip("Cars and trucks this close to Saad still play their passing sound when the ending removes them.")]
    public float keepSoundWithin = 15f;

    bool done;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (done) return;
        if (other.GetComponent<PlayerMovement>() == null) return;

        done = true;
        StartCoroutine(EndSequence(other.gameObject));
    }

    IEnumerator EndSequence(GameObject player)
    {
        // Let nearby cars and the last truck finish their passing sound before they are removed.
        foreach (CarPassSound pass in FindObjectsByType<CarPassSound>(FindObjectsSortMode.None))
            pass.LeaveSoundBehind(keepSoundWithin);

        if (carSpawner != null)
        {
            carSpawner.levelOver = true;
            carSpawner.enabled = false;
        }
        if (truckBoss != null) truckBoss.Abort();

        foreach (CarEnemy car in FindObjectsByType<CarEnemy>(FindObjectsSortMode.None))
        {
            car.Despawn();
        }

        PlayerMovement move = player.GetComponent<PlayerMovement>();
        if (move != null) move.enabled = false;
        Rigidbody2D body = player.GetComponent<Rigidbody2D>();
        if (body != null) body.linearVelocity = new Vector2(0f, body.linearVelocity.y);
        Animator anim = player.GetComponent<Animator>();
        if (anim != null) anim.SetFloat("Speed", 0f);
        StartCoroutine(RevealScene());
        if (rain != null) rain.Stop();

        if (panicMeter != null)
        {
            panicMeter.risePerSecond = 0f;
            panicMeter.ResetPanic();
        }

        if (globalLight != null)
        {
            float start = globalLight.intensity;
            float t = 0f;
            while (t < brightenTime)
            {
                t += Time.deltaTime;
                globalLight.intensity = Mathf.Lerp(start, brightenTo, t / brightenTime);
                yield return null;
            }
        }

        if (requireBreathe)
        {
            float held = 0f;
            while (held < breatheSeconds)
            {
                if (Keyboard.current.lKey.isPressed)
                    held += Time.unscaledDeltaTime;
                else
                    held = Mathf.Max(0f, held - Time.unscaledDeltaTime);
                yield return null;
            }
        }

        yield return new WaitForSecondsRealtime(ponderTime);

        if (fadeScreen != null)
        {
            float f = 0f;
            while (f < fadeTime)
            {
                f += Time.unscaledDeltaTime;
                fadeScreen.alpha = Mathf.Clamp01(f / fadeTime);
                yield return null;
            }
        }

        if (!string.IsNullOrEmpty(nextScene))
            SceneManager.LoadScene(nextScene);
        else if (completeScreen != null)
            completeScreen.SetActive(true);
    }

    IEnumerator RevealScene()
    {
        Camera cam = Camera.main;
        float startSize = cam.orthographicSize;

        if (cameraFollow != null && sceneFocus != null)
        {
            cameraFollow.smoothSpeed = panSmooth;
            cameraFollow.target = sceneFocus;
        }

        float t = 0f;
        while (t < brightenTime)
        {
            t += Time.deltaTime;
            cam.orthographicSize = Mathf.Lerp(startSize, zoomOutTo, Mathf.SmoothStep(0f, 1f, t / brightenTime));
            yield return null;
        }
    }
}