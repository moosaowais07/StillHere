using System.Collections;
using UnityEngine;

// Hangs on the ceiling, flashes a warning, then drops an arrow. Repeats forever.
// It only fires while Saad is in the same room, so you never hear it from other rooms.
public class ArrowShooter : MonoBehaviour
{
    public GameObject arrowPrefab;
    public Transform firePoint;
    public float interval = 2f;      // time between arrows
    public float startDelay = 0f;    // offset so shooters don't fire together
    public Sprite[] warningFrames;   // shooter frames to play before firing
    public float warningTime = 0.6f; // how long the warning lasts

    MazeRoom room;

    IEnumerator Start()
    {
        room = GetComponentInParent<MazeRoom>();
        if (room == null)
            Debug.LogWarning("ArrowShooter: put this shooter inside a room (a child of the Locked Room).", this);

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        Sprite idle = sr.sprite;

        while (true)
        {
            // Wait here until Saad is in this room.
            while (!SaadIsInMyRoom())
                yield return null;

            yield return new WaitForSeconds(startDelay);

            // Keep firing while he stays in the room.
            while (SaadIsInMyRoom())
            {
                if (warningFrames.Length > 0)
                {
                    float step = warningTime / warningFrames.Length;
                    foreach (Sprite frame in warningFrames)
                    {
                        sr.sprite = frame;
                        yield return new WaitForSeconds(step);
                    }
                }
                else
                {
                    yield return new WaitForSeconds(warningTime);
                }

                if (SaadIsInMyRoom()) // he might have left during the warning
                {
                    Instantiate(arrowPrefab, firePoint.position, Quaternion.identity, transform.parent);
                    AudioManager.Play("Arrow");
                }

                sr.sprite = idle;
                yield return new WaitForSeconds(interval);
            }
        }
    }

    bool SaadIsInMyRoom()
    {
        return room != null && MazeManager.Instance != null && MazeManager.Instance.CurrentRoom == room;
    }
}