using UnityEngine;

// Plays footstep sounds while Saad walks on the ground.
// Put it on Saad. Set Sound Name to "Footstep" (inside the house) or "FootstepGrass" (outside).
// The name must match a sound in the AudioManager's Sounds list.
[RequireComponent(typeof(Rigidbody2D))]
public class Footsteps : MonoBehaviour
{
    public string soundName = "Footstep";

    [Tooltip("Seconds between steps while walking.")]
    public float stepInterval = 0.35f;

    [Tooltip("Below this speed Saad counts as standing still.")]
    public float minSpeed = 0.5f;

    Rigidbody2D body;
    float timer;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Vector2 v = body.linearVelocity;

        // Walking = moving sideways and not jumping or falling.
        bool walking = Mathf.Abs(v.x) > minSpeed && Mathf.Abs(v.y) < 0.1f;
        if (!walking)
        {
            timer = 0f; // the first step plays straight away when he starts walking again
            return;
        }

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            AudioManager.Play(soundName);
            timer = stepInterval;
        }
    }
}
