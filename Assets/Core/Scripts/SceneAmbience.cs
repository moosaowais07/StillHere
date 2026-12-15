using UnityEngine;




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
