using UnityEngine;
using UnityEngine.InputSystem;

public class Breathe : MonoBehaviour
{
    public bool unlocked;
    public static bool everUnlocked;
    public float slowScale = 0.5f;
    public float calmPerSecond = 0.25f;
    [SerializeField] private bool unlockedOnStart;
    [SerializeField] private World3Screens pauseScreens;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { everUnlocked = false; }

    PanicMeter panicMeter;
    float normalFixedDelta;
    bool wasHolding; // was L held last frame? Used to start and stop the breathing sound once

    void Start()
    {
        panicMeter = GetComponent<PanicMeter>();
        normalFixedDelta = Time.fixedDeltaTime;
        unlocked = unlockedOnStart || everUnlocked;
    }

    void Update()
    {
        if (PauseMenu.IsPaused)
        {
            StopBreathingSound();
            Time.timeScale = 0f;
            return;
        }

        if (pauseScreens != null && pauseScreens.ScreenShowing)
        {
            StopBreathingSound();
            Time.fixedDeltaTime = normalFixedDelta;
            return;
        }

        bool holding = unlocked && Keyboard.current != null && Keyboard.current.lKey.isPressed;

        if (holding)
        {
            Time.timeScale = slowScale;
            if (panicMeter != null) panicMeter.Calm(calmPerSecond * Time.unscaledDeltaTime);
        }
        else
        {
            Time.timeScale = 1f;
        }

        Time.fixedDeltaTime = normalFixedDelta * Time.timeScale;

        // Breathing sound: start when L is first held, stop when it's let go.
        if (holding && !wasHolding) AudioManager.Loop("Breathe");
        if (!holding && wasHolding) AudioManager.StopLooping("Breathe");
        wasHolding = holding;
    }

    void StopBreathingSound()
    {
        if (wasHolding)
        {
            AudioManager.StopLooping("Breathe");
            wasHolding = false;
        }
    }

    void OnDisable()
    {
        StopBreathingSound();

        if (pauseScreens == null || !pauseScreens.ScreenShowing)
            Time.timeScale = 1f;
        if (normalFixedDelta > 0f)
            Time.fixedDeltaTime = normalFixedDelta;
    }
}