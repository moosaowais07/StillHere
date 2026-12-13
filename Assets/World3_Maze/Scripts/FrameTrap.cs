using UnityEngine;

// Plays a trap's frames on a loop and only hurts Saad on the "danger" frames.
// Can also play a sound when the trap fires (e.g. the spear shooting up),
// but only while Saad is in the same room.
public class FrameTrap : MonoBehaviour
{
    public Sprite[] frames;           // all frames in order
    public int[] dangerFrames;        // frame numbers where it hurts
    public float fps = 10f;           // animation speed
    public float waitBetween = 1.5f;  // pause between attacks
    public float startDelay = 0f;     // offset so several traps form a wave
    public Collider2D hitBox;         // the trigger collider

    [Tooltip("Sound to play when the trap fires, e.g. Arrow. Leave empty for no sound.")]
    public string fireSound = "";

    private SpriteRenderer sr;
    private float timer;
    private bool wasDangerous;
    private MazeRoom room;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        timer = -startDelay;
        room = GetComponentInParent<MazeRoom>();
    }

    void Update()
    {
        timer += Time.deltaTime;
        float cycle = waitBetween + frames.Length / fps;
        int frame = 0;

        if (timer >= 0f)
        {
            float t = timer % cycle;
            if (t >= waitBetween)
                frame = Mathf.Min((int)((t - waitBetween) * fps), frames.Length - 1);
        }

        sr.sprite = frames[frame];

        bool dangerous = System.Array.IndexOf(dangerFrames, frame) >= 0;
        hitBox.enabled = dangerous;

        // The moment the trap fires (safe -> dangerous), play its sound.
        if (dangerous && !wasDangerous && !string.IsNullOrEmpty(fireSound) && SaadIsInMyRoom())
            AudioManager.Play(fireSound);

        wasDangerous = dangerous;
    }

    bool SaadIsInMyRoom()
    {
        // If the trap isn't inside a room, just play the sound.
        if (room == null || MazeManager.Instance == null) return true;
        return MazeManager.Instance.CurrentRoom == room;
    }
}