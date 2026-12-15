using UnityEngine;




public class FrameTrap : MonoBehaviour
{
    public Sprite[] frames;           
    public int[] dangerFrames;        
    public float fps = 10f;           
    public float waitBetween = 1.5f;  
    public float startDelay = 0f;     
    public Collider2D hitBox;         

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

        
        if (dangerous && !wasDangerous && !string.IsNullOrEmpty(fireSound) && SaadIsInMyRoom())
            AudioManager.Play(fireSound);

        wasDangerous = dangerous;
    }

    bool SaadIsInMyRoom()
    {
        
        if (room == null || MazeManager.Instance == null) return true;
        return MazeManager.Instance.CurrentRoom == room;
    }
}