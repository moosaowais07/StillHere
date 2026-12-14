using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// One AudioManager for the whole game (singleton).
// Put the AudioManager prefab in EVERY world scene, so each world also works when you test it on its own.
// The first AudioManager survives between scenes; any extra copy deletes itself.
//
// Use it from any script with one line, for example:
//     AudioManager.Play("Jump");
//     AudioManager.Loop("Rain");
//     AudioManager.StopLooping("Rain");
// If there is no AudioManager in the scene, these lines simply do nothing (no errors).
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [System.Serializable]
    public class SceneMusic
    {
        [Tooltip("The scene's exact name, e.g. World3_Maze.")]
        public string sceneName;
        public AudioClip music;
        [Range(0f, 1f)] public float volume = 0.6f;
        [Tooltip("Second to start the track from (and to go back to when it ends). 161 = 2:41.")]
        public float startTime = 0f;
    }

    [System.Serializable]
    public class Sound
    {
        [Tooltip("The name you use in code, e.g. Jump. Must match exactly.")]
        public string name;
        [Tooltip("One or more clips. A random one plays each time, so repeated sounds don't feel robotic.")]
        public AudioClip[] clips;
        [Range(0f, 1f)] public float volume = 1f;
        [Tooltip("Small random pitch change each time it plays.")]
        [Range(0f, 0.3f)] public float pitchVariation = 0.05f;
    }

    [Header("Background music (one track per scene)")]
    public SceneMusic[] sceneMusic;
    [Tooltip("How long one track takes to fade into the next (and to fade out when a scene has no music).")]
    public float musicFadeTime = 2f;
    [Tooltip("When a track reaches its end, it fades out over this many seconds...")]
    public float loopFadeOut = 3f;
    [Tooltip("...and fades back in over this many seconds when it starts again.")]
    public float loopFadeIn = 2f;

    [Header("Sound effects")]
    public Sound[] sounds;

    [Header("Volume")]
    [Range(0f, 1f)] public float masterVolume = 1f;
    [Range(0f, 1f)] public float musicVolume = 1f;
    [Range(0f, 1f)] public float sfxVolume = 1f;

    const int SfxChannels = 8; // how many sound effects can play at the same time

    AudioSource activeMusic;         // the track playing now (old tracks fade out on their own player)
    float loopFadeInTimer;           // counts down while a looping track fades back in
    float activeMusicVolume;
    float activeMusicStart;   // where the current track starts and loops back to
    Coroutine musicFade;

    AudioSource[] sfxPool;
    int nextSfx;

    readonly Dictionary<string, Sound> soundLookup = new Dictionary<string, Sound>();
    readonly Dictionary<string, AudioSource> loops = new Dictionary<string, AudioSource>();
    readonly Dictionary<string, float> loopVolumes = new Dictionary<string, float>();

    // ---------- Easy calls for other scripts ----------

    public static void Play(string soundName, float volumeScale = 1f)
    {
        if (Instance != null) Instance.PlaySFX(soundName, volumeScale);
    }

    public static void Loop(string soundName)
    {
        if (Instance != null) Instance.PlayLoop(soundName);
    }

    public static void StopLooping(string soundName)
    {
        if (Instance != null) Instance.StopLoop(soundName);
    }

    // ---------- Setup ----------

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // a copy from another scene; keep the first one
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Music doesn't use Unity's own looping, so tracks can loop back to their start time.
        activeMusic = MakeSource(false);

        sfxPool = new AudioSource[SfxChannels];
        for (int i = 0; i < SfxChannels; i++) sfxPool[i] = MakeSource(false);

        foreach (Sound s in sounds)
        {
            if (s != null && !string.IsNullOrEmpty(s.name))
                soundLookup[s.name] = s;
        }

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {
        PlayMusicForScene(SceneManager.GetActiveScene().name);
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StopAllLoops(); // e.g. rain from the last world stops
        PlayMusicForScene(scene.name);
    }

    AudioSource MakeSource(bool loop)
    {
        AudioSource src = gameObject.AddComponent<AudioSource>();
        src.playOnAwake = false;
        src.loop = loop;
        src.spatialBlend = 0f; // 2D sound: same volume everywhere on screen
        return src;
    }

    void Update()
    {
        if (musicFade == null && activeMusic != null && activeMusic.clip != null)
        {
            if (activeMusic.isPlaying)
            {
                // Normal volume (this also follows the volume sliders)...
                float volume = MusicTarget();

                // ...fading out as the track reaches its end...
                float remaining = activeMusic.clip.length - activeMusic.time;
                if (loopFadeOut > 0f && remaining < loopFadeOut)
                    volume *= Mathf.Clamp01(remaining / loopFadeOut);

                // ...and fading back in after it starts again.
                if (loopFadeInTimer > 0f)
                {
                    volume *= 1f - Mathf.Clamp01(loopFadeInTimer / loopFadeIn);
                    loopFadeInTimer -= Time.unscaledDeltaTime;
                }

                activeMusic.volume = volume;
            }
            else
            {
                // The track finished: start it again from its start time, fading in.
                activeMusic.time = SafeStart(activeMusic.clip, activeMusicStart);
                activeMusic.volume = 0f;
                loopFadeInTimer = loopFadeIn;
                activeMusic.Play();
            }
        }

        foreach (var pair in loops)
        {
            if (pair.Value != null)
                pair.Value.volume = loopVolumes[pair.Key] * sfxVolume * masterVolume;
        }
    }

    // ---------- Music ----------

    public void PlayMusicForScene(string sceneName)
    {
        foreach (SceneMusic m in sceneMusic)
        {
            if (m != null && m.sceneName == sceneName)
            {
                PlayMusic(m.music, m.volume, m.startTime);
                return;
            }
        }
        Debug.Log($"AudioManager: no music set for scene '{sceneName}'. Check the Scene Name in Scene Music.");
        PlayMusic(null, 0f); // no music set for this scene, so fade out
    }

    public void PlayMusic(AudioClip clip, float volume = 0.6f, float startTime = 0f)
    {
        if (clip != null && activeMusic.clip == clip && activeMusic.isPlaying)
            return; // already playing this track

        if (musicFade != null) StopCoroutine(musicFade);
        musicFade = StartCoroutine(FadeMusic(clip, volume, startTime));
    }

    IEnumerator FadeMusic(AudioClip clip, float volume, float startTime)
    {
        // The old track fades out on its own, from wherever its volume is now,
        // so music is never cut off, even if tracks change quickly one after another.
        AudioSource old = activeMusic;
        if (old != null)
        {
            if (old.isPlaying) StartCoroutine(FadeOutAndRemove(old));
            else Destroy(old);
        }

        // The new track gets its own fresh player and fades in.
        activeMusic = MakeSource(false);
        activeMusicVolume = volume;
        activeMusicStart = startTime;
        loopFadeInTimer = 0f;

        if (clip == null)
        {
            musicFade = null; // no music in this scene: the old track just fades away
            yield break;
        }

        activeMusic.clip = clip;
        activeMusic.volume = 0f;
        activeMusic.Play();
        activeMusic.time = SafeStart(clip, startTime);

        // Unscaled time, so the fade still works while the game is paused by a screen.
        for (float t = 0f; t < musicFadeTime; t += Time.unscaledDeltaTime)
        {
            activeMusic.volume = Mathf.Lerp(0f, MusicTarget(), t / musicFadeTime);
            yield return null;
        }

        activeMusic.volume = MusicTarget();
        musicFade = null;
    }

    IEnumerator FadeOutAndRemove(AudioSource source)
    {
        float startVolume = source.volume;
        for (float t = 0f; t < musicFadeTime && source != null; t += Time.unscaledDeltaTime)
        {
            source.volume = Mathf.Lerp(startVolume, 0f, t / musicFadeTime);
            yield return null;
        }

        if (source != null)
        {
            source.Stop();
            Destroy(source);
        }
    }

    float SafeStart(AudioClip clip, float startTime)
    {
        return Mathf.Clamp(startTime, 0f, Mathf.Max(0f, clip.length - 0.5f));
    }

    float MusicTarget()
    {
        return activeMusicVolume * musicVolume * masterVolume;
    }

    // ---------- Sound effects ----------

    public void PlaySFX(string soundName, float volumeScale = 1f)
    {
        Sound s = Find(soundName);
        if (s == null) return;

        AudioClip clip = s.clips[Random.Range(0, s.clips.Length)];
        if (clip == null) return;

        AudioSource src = sfxPool[nextSfx];
        nextSfx = (nextSfx + 1) % sfxPool.Length;

        src.pitch = 1f + Random.Range(-s.pitchVariation, s.pitchVariation);
        src.PlayOneShot(clip, s.volume * volumeScale * sfxVolume * masterVolume);
    }

    // For sounds that keep going, like rain or breathing.
    public void PlayLoop(string soundName)
    {
        if (loops.ContainsKey(soundName)) return; // already looping

        Sound s = Find(soundName);
        if (s == null || s.clips[0] == null) return;

        AudioSource src = MakeSource(true);
        src.clip = s.clips[0];
        src.volume = s.volume * sfxVolume * masterVolume;
        src.Play();

        loops[soundName] = src;
        loopVolumes[soundName] = s.volume;
    }

    public void StopLoop(string soundName)
    {
        if (loops.TryGetValue(soundName, out AudioSource src))
        {
            if (src != null) Destroy(src);
            loops.Remove(soundName);
            loopVolumes.Remove(soundName);
        }
    }

    void StopAllLoops()
    {
        foreach (AudioSource src in loops.Values)
        {
            if (src != null) Destroy(src);
        }
        loops.Clear();
        loopVolumes.Clear();
    }

    Sound Find(string soundName)
    {
        if (soundLookup.TryGetValue(soundName, out Sound s) && s.clips != null && s.clips.Length > 0)
            return s;

        Debug.LogWarning($"AudioManager: no sound called '{soundName}'. Add it to the Sounds list.");
        return null;
    }
}