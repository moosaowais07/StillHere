using UnityEngine;

// Plays looping background sounds (like rain or wind) for as long as this scene is open.
// Put it on any object in a world scene and type the sound names, e.g. "Rain".
// The names must match sounds in the AudioManager's Sounds list.
public class SceneAmbience : MonoBehaviour
{
    public string[] loopingSounds = { "Rain" };

    void Start()
    {
        foreach (string s in loopingSounds) AudioManager.Loop(s);
    }

    void OnDestroy()
    {
        foreach (string s in loopingSounds) AudioManager.StopLooping(s);
    }
}
