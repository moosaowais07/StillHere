using UnityEngine;

// Only lets this AudioSource be heard while Saad is in the same room.
// Put it next to an AudioSource on an object inside a room, like the fire in the Stairwell.
[RequireComponent(typeof(AudioSource))]
public class RoomOnlySound : MonoBehaviour
{
    [Tooltip("How quickly the sound fades in and out when Saad enters or leaves the room.")]
    public float fadeSpeed = 2f;

    AudioSource source;
    MazeRoom room;
    float fullVolume;

    void Start()
    {
        source = GetComponent<AudioSource>();
        room = GetComponentInParent<MazeRoom>();
        if (room == null)
            Debug.LogWarning("RoomOnlySound: put this object inside a room (e.g. a child of the Stairwell).", this);

        fullVolume = source.volume;
        source.loop = true;
        source.volume = 0f;
        if (!source.isPlaying) source.Play();
    }

    void Update()
    {
        bool inRoom = room != null && MazeManager.Instance != null && MazeManager.Instance.CurrentRoom == room;
        float target = inRoom ? fullVolume : 0f;
        source.volume = Mathf.MoveTowards(source.volume, target, fadeSpeed * fullVolume * Time.unscaledDeltaTime);
    }
}