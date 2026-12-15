using System.Collections;
using System.Collections.Generic;
using UnityEngine;







public class CutsceneNoMusic : MonoBehaviour
{
    [Tooltip("Audio Sources playing a clip longer than this (in seconds) are treated as music.")]
    public float musicLongerThan = 20f;

    [Tooltip("How long the music takes to fade out.")]
    public float fadeTime = 1.5f;

    IEnumerator Start()
    {
        
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayMusic(null, 0f);

        
        yield return null;
        yield return null;

        
        var music = new List<AudioSource>();
        foreach (AudioSource source in FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (source.gameObject.scene != gameObject.scene) continue;   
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