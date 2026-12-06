using UnityEngine;

public class FrameTrap : MonoBehaviour
{
    public Sprite[] frames;           // all frames in order
    public int[] dangerFrames;        // frame numbers where it hurts
    public float fps = 10f;           // animation speed
    public float waitBetween = 1.5f;  // pause between attacks
    public float startDelay = 0f;     // offset so several traps form a wave
    public Collider2D hitBox;         // the trigger collider

    private SpriteRenderer sr;
    private float timer;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        timer = -startDelay;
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
        hitBox.enabled = System.Array.IndexOf(dangerFrames, frame) >= 0;
    }
}