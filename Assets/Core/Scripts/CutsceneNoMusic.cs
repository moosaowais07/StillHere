using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Put this on any object in a cutscene scene to remove only the BACKGROUND MUSIC.
// - Fades out the AudioManager's music.
// - Fades out any music playing from Audio Sources in this scene
//   (anything that loops, or any clip longer than "Music Longer Than" seconds).
// Short sound effects in the cutscene keep playing.
// It writes what it silenced in the Console, so you can see where the music came from.
public class CutsceneNoMusic : MonoBehaviour
{
    [Tooltip("Audio Sources playing a clip longer than this (in seconds) are treated as music.")]
    public float musicLongerThan = 20f;

    [Tooltip("How long the music takes to fade out.")]
    public float fadeTime = 1.5f;

    IEnumerator Start()
    {
        // 1. Background music from the AudioManager.
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayMusic(null, 0f);

        // Wait a moment so the scene's own sounds have started.
        yield return null;
        yield return null;

        // 2. Music playing from Audio Sources in this scene.
        var music = new List<AudioSource>();
        foreach (AudioSource source in FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (source.gameObject.scene != gameObject.scene) continue;   // not part of this scene (e.g. the AudioManager)
            if (source.clip == null) continue;
            if (source.loop || source.clip.length > musicLongerThan)
            {
                music.Add(source);
                Debug.Log($"CutsceneNoMusic: fading out music '{source.clip.name}' on '{source.gameObject.name}'.", source);
            }
        }

        if (music.Count == 0)
        {
            Debug.Log("CutsceneNoMusic: no music Audio Sources found in this scene. " +
                      "If you still hear music, it may come from a Video Player or a Timeline audio track.");
            yield break;
        }

        // Fade them out, then stop them so they don't start again.
        var startVolumes = new List<float>();
        foreach (AudioSource source in music)
        {
            source.playOnAwake = false;
            startVolumes.Add(source.volume);
        }

        for (float t = 0f; t < fadeTime; t += Time.unscaledDeltaTime)
        {
            for (int i = 0; i < music.Count; i++)
                if (music[i] != null) music[i].volume = Mathf.Lerp(startVolumes[i], 0f, t / fadeTime);
            yield return null;
        }

        foreach (AudioSource source in music)
            if (source != null) source.Stop();
    }
}