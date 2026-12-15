using UnityEngine;

// Put this on any car or truck prefab, together with an AudioSource that has the car-passing clip.
// It starts the sound at the right moment, so the loudest part of the clip
// plays exactly when the vehicle drives past Saad.
// It works out the vehicle's speed from how it actually moves, so it works for every vehicle,
// whatever script moves it, in either direction, and even while the game is paused by a screen.
[RequireComponent(typeof(AudioSource))]
public class CarPassSound : MonoBehaviour
{
    [Tooltip("The second in the clip where the car is right next to you (the loudest part). 1.3 for the InspectorJ clip.")]
    public float passTime = 1.3f;

    [Range(0f, 1f)] public float volume = 0.8f;

    [Tooltip("If the vehicle is already this close to Saad when it appears, the sound starts straight away.")]
    public float alwaysPlayWithin = 2f;

    AudioSource source;
    Transform saad;
    Rigidbody2D saadBody;
    Vector3 lastPosition;
    bool hasLastPosition;
    bool started;
    float lastGap;
    bool hasLastGap;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f; // 2D: the timing does the work
    }

    // Cars and trucks come from an object pool, so the same truck is used again and again.
    // Start() only runs the first time, so everything is reset here instead,
    // every time the vehicle is taken out of the pool.
    void OnEnable()
    {
        started = false;
        hasLastPosition = false;
        hasLastGap = false;
        if (source != null) source.Stop();
        FindSaad();
    }

    void FindSaad()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            saad = player.transform;
            saadBody = player.GetComponent<Rigidbody2D>();
        }
    }

    void Update()
    {
        if (started || source == null || source.clip == null)
            return;

        if (saad == null)
        {
            FindSaad();
            if (saad == null) return;
        }

        // How fast the vehicle is really moving (measured, so any vehicle works).
        // Real time is used, so this still works if a screen has paused the game.
        float dt = Time.unscaledDeltaTime;
        if (!hasLastPosition || dt <= 0f)
        {
            lastPosition = transform.position;
            hasLastPosition = true;
            return;
        }
        float vehicleSpeedX = (transform.position.x - lastPosition.x) / dt;
        lastPosition = transform.position;

        float saadSpeedX = saadBody != null ? saadBody.linearVelocity.x : 0f;

        // Gap between them, and how fast that gap is closing (positive = getting closer).
        float gap = transform.position.x - saad.position.x;

        // Safety net: the vehicle has just gone past Saad and somehow never started its sound.
        // Play from the loudest point so it is never silent, and say why in the Console.
        if (hasLastGap && Mathf.Sign(gap) != Mathf.Sign(lastGap))
        {
            Debug.LogWarning($"CarPassSound: '{name}' passed '{saad.name}' before its sound started " +
                             $"(vehicle speed {vehicleSpeedX:0.0}, Saad speed {saadSpeedX:0.0}). Playing it now.", this);
            Play(passTime);
            return;
        }
        lastGap = gap;
        hasLastGap = true;
        float closingSpeed = -Mathf.Sign(gap) * (vehicleSpeedX - saadSpeedX);

        // Very close already (for example a truck that appears right next to Saad): play now.
        if (Mathf.Abs(gap) <= alwaysPlayWithin)
        {
            Play(Mathf.Clamp(passTime - Mathf.Abs(gap) / Mathf.Max(closingSpeed, 1f), 0f, passTime));
            return;
        }

        if (closingSpeed <= 0.1f)
            return; // not getting closer right now

        float timeToReachSaad = Mathf.Abs(gap) / closingSpeed;

        // Start the clip so its loudest moment lands when the vehicle reaches Saad.
        // If it's already close, skip into the clip by the right amount.
        if (timeToReachSaad <= passTime)
            Play(passTime - timeToReachSaad);
    }

    void Play(float skipInto)
    {
        source.time = Mathf.Clamp(skipInto, 0f, source.clip.length - 0.01f);
        source.volume = volume * GameSfxVolume();
        source.Play();
        started = true;
    }

    // Called just before the vehicle is removed (for example by the ending cutscene).
    // Moves the sound onto its own object so it keeps playing after the vehicle is gone.
    public void LeaveSoundBehind(float maxDistance)
    {
        if (source == null) source = GetComponent<AudioSource>();
        if (source == null || source.clip == null) return;
        if (saad == null) FindSaad();
        if (saad == null || Mathf.Abs(transform.position.x - saad.position.x) > maxDistance) return;
        if (started && !source.isPlaying) return; // its sound already finished

        float playFrom = source.isPlaying ? source.time : passTime;

        GameObject leftover = new GameObject(name + " Sound");
        AudioSource s = leftover.AddComponent<AudioSource>();
        s.clip = source.clip;
        s.outputAudioMixerGroup = source.outputAudioMixerGroup;
        s.spatialBlend = 0f;
        s.volume = volume * GameSfxVolume();
        s.time = Mathf.Clamp(playFrom, 0f, s.clip.length - 0.01f);
        s.Play();
        Destroy(leftover, s.clip.length - s.time + 0.1f);

        source.Stop();
        started = true;
    }

    // Follows the AudioManager's volume sliders if there is one.
    float GameSfxVolume()
    {
        if (AudioManager.Instance == null) return 1f;
        return AudioManager.Instance.sfxVolume * AudioManager.Instance.masterVolume;
    }
}