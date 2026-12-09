using UnityEngine;
using UnityEngine.InputSystem;

public class Breathe : MonoBehaviour
{
    public bool unlocked;            
    public static bool everUnlocked;
    public float slowScale = 0.5f;
    public float calmPerSecond = 0.25f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { everUnlocked = false; }

    PanicMeter panicMeter;
    float normalFixedDelta;

    void Start()
    {
        panicMeter = GetComponent<PanicMeter>();
        normalFixedDelta = Time.fixedDeltaTime;
        unlocked = everUnlocked;
    }

    void Update()
    {
        bool holding = unlocked && Keyboard.current.lKey.isPressed;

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
        Time.timeScale = 1f;
        Time.fixedDeltaTime = normalFixedDelta;
    }
}
