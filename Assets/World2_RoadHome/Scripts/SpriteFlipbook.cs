using UnityEngine;

public class SpriteFlipbook : MonoBehaviour
{
    public Sprite[] frames;
    public float fps = 6f;
    SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (frames.Length == 0) return;
        int i = (int)(Time.time * fps) % frames.Length;
        sr.sprite = frames[i];
    }
}