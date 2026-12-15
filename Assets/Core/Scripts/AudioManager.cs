using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;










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

    const int SfxChannels = 8;

    AudioSource activeMusic;
    float loopFadeInTimer;
    float activeMusicVolume;
    float activeMusicStart;
    Coroutine musicFade;

    AudioSource[] sfxPool;
    int nextSfx;

    readonly Dictionary<string, Sound> soundLookup = new Dictionary<string, Sound>();
    readonly Dictionary<string, AudioSource> loops = new Dictionary<string, AudioSource>();
    readonly Dictionary<string, float> loopVolumes = new Dictionary<string, float>();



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



    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            // Another AudioManager already came from an earlier scene and is kept alive.
            // Before this copy is removed, give the kept one any music or sounds
            // that only this scene's copy has (for example the End Credits music).
            Instance.TakeMissingSettingsFrom(this);
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);


        activeMusic = MakeSource(false);

        sfxPool = new AudioSource[SfxChannels];
        for (int i = 0; i < SfxChannels; i++) sfxPool[i] = MakeSource(false);

        if (sceneMusic == null) sceneMusic = new SceneMusic[0];
        if (sounds == null) sounds = new Sound[0];

        foreach (Sound s in sounds)
        {
            if (s != null && !string.IsNullOrEmpty(s.name))
                soundLookup[s.name] = s;
        }

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void TakeMissingSettingsFrom(AudioManager other)
    {
        var musicList = new List<SceneMusic>(sceneMusic ?? new SceneMusic[0]);
        if (other.sceneMusic != null)
        {
            foreach (SceneMusic m in other.sceneMusic)
            {
                if (m == null || string.IsNullOrEmpty(m.sceneName) || m.music == null) continue;

                int index = musicList.FindIndex(x => x != null && x.sceneName == m.sceneName);
                if (index < 0)
                {
                    musicList.Add(m);
                    Debug.Log($"AudioManager: added music for '{m.sceneName}' from that scene's AudioManager.");
                }
                else if (musicList[index].music == null)
                {
                    musicList[index] = m;
                }
            }
        }
        sceneMusic = musicList.ToArray();

        var soundList = new List<Sound>(sounds ?? new Sound[0]);
        if (other.sounds != null)
        {
            foreach (Sound s in other.sounds)
            {
                if (s == null || string.IsNullOrEmpty(s.name) || soundLookup.ContainsKey(s.name)) continue;
                soundList.Add(s);
                soundLookup[s.name] = s;
            }
        }
        sounds = soundList.ToArray();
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
        StopAllLoops();
        PlayMusicForScene(scene.name);
    }

    AudioSource MakeSource(bool loop)
    {
        AudioSource src = gameObject.AddComponent<AudioSource>();
        src.playOnAwake = false;
        src.loop = loop;
        src.spatialBlend = 0f;
        return src;
    }

    void Update()
    {
        if (musicFade == null && activeMusic != null && activeMusic.clip != null)
        {
            if (activeMusic.isPlaying)
            {

                float volume = MusicTarget();


                float remaining = activeMusic.clip.length - activeMusic.time;
                if (loopFadeOut > 0f && remaining < loopFadeOut)
                    volume *= Mathf.Clamp01(remaining / loopFadeOut);


                if (loopFadeInTimer > 0f)
                {
                    volume *= 1f - Mathf.Clamp01(loopFadeInTimer / loopFadeIn);
                    loopFadeInTimer -= Time.unscaledDeltaTime;
                }

                activeMusic.volume = volume;
            }
            else
            {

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
        PlayMusic(null, 0f);
    }

    public void PlayMusic(AudioClip clip, float volume = 0.6f, float startTime = 0f)
    {
        if (clip != null && activeMusic.clip == clip && activeMusic.isPlaying)
            return;

        if (musicFade != null) StopCoroutine(musicFade);
        musicFade = StartCoroutine(FadeMusic(clip, volume, startTime));
    }

    IEnumerator FadeMusic(AudioClip clip, float volume, float startTime)
    {


        AudioSource old = activeMusic;
        if (old != null)
        {
            if (old.isPlaying) StartCoroutine(FadeOutAndRemove(old));
            else Destroy(old);
        }


        activeMusic = MakeSource(false);
        activeMusicVolume = volume;
        activeMusicStart = startTime;
        loopFadeInTimer = 0f;

        if (clip == null)
        {
            musicFade = null;
            yield break;
        }

        activeMusic.clip = clip;
        activeMusic.volume = 0f;
        activeMusic.Play();
        activeMusic.time = SafeStart(clip, startTime);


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


    public void PlayLoop(string soundName)
    {
        if (loops.ContainsKey(soundName)) return;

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