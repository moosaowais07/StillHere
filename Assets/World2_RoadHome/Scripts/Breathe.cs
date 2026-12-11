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
            Time.timeScale = 0f;
            return;
        }

        if (pauseScreens != null && pauseScreens.ScreenShowing)
        {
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
    }

    void OnDisable()
    {
        if (pauseScreens == null || !pauseScreens.ScreenShowing)
            Time.timeScale = 1f;
        if (normalFixedDelta > 0f)
            Time.fixedDeltaTime = normalFixedDelta;
    }
}
