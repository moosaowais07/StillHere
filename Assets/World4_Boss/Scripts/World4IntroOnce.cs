using UnityEngine;

[DefaultExecutionOrder(-1000)]
public sealed class World4IntroOnce : MonoBehaviour
{
    [SerializeField] private World3Screens screens;
    private static bool hasShown;

    private void Awake()
    {
        if (hasShown)
            screens.enabled = false;
        else
            hasShown = true;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        hasShown = false;
    }
}
