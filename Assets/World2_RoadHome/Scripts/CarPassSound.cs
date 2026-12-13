using UnityEngine;

// Put this on the car prefab (next to CarEnemy), together with an AudioSource that has the car clip.
// It starts the car sound at the right moment, so the loudest part of the clip
// plays exactly when the car drives past Saad.
[RequireComponent(typeof(AudioSource))]
public class CarPassSound : MonoBehaviour
{
    [Tooltip("The second in the clip where the car is right next to you (the loudest part). 1.3 for the InspectorJ clip.")]
    public float passTime = 1.3f;

    [Range(0f, 1f)] public float volume = 0.8f;

    AudioSource source;
    CarEnemy car;
    Transform saad;
    Rigidbody2D saadBody;
    bool started;

    void Start()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f; // 2D: the timing does the work

        car = GetComponent<CarEnemy>();

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            saad = player.transform;
            saadBody = player.GetComponent<Rigidbody2D>();
        }
    }

    void Update()
    {
        if (started || saad == null || car == null || source.clip == null)
            return;

        // How far ahead of Saad the car is. Cars drive left, towards him.
        float distance = transform.position.x - saad.position.x;
        if (distance <= 0f)
            return; // already past him

        // How fast the gap is closing: the car's speed plus Saad running towards it.
        float saadSpeed = saadBody != null ? saadBody.linearVelocity.x : 0f;
        float closingSpeed = car.speed + saadSpeed;
        if (closingSpeed <= 0.1f)
            return; // not getting closer right now

        float timeToReachSaad = distance / closingSpeed;

        // Start the clip so its loudest moment lands when the car reaches Saad.
        // If the car is already close, skip into the clip by the right amount.
        if (timeToReachSaad <= passTime)
        {
            source.time = Mathf.Clamp(passTime - timeToReachSaad, 0f, source.clip.length - 0.01f);
            source.volume = volume * GameSfxVolume();
            source.Play();
            started = true;
        }
    }

    // Follows the AudioManager's volume sliders if there is one.
    float GameSfxVolume()
    {
        if (AudioManager.Instance == null) return 1f;
        return AudioManager.Instance.sfxVolume * AudioManager.Instance.masterVolume;
    }
}
