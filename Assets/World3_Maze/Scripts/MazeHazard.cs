using UnityEngine;

// Put this on pits and spikes (a BoxCollider2D with "Is Trigger" ticked).
// If Saad touches it, the "Not yet" screen shows and he's sent back to the start of the room.
[RequireComponent(typeof(Collider2D))]
public class MazeHazard : MonoBehaviour
{
    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        bool isPlayer = other.CompareTag("Player") ||
                        (other.attachedRigidbody != null && other.attachedRigidbody.CompareTag("Player"));
        if (!isPlayer || MazeManager.Instance == null)
            return;

        // Ignore hits while a screen is already showing, so one hit isn't counted twice.
        if (World3Screens.Instance != null && World3Screens.Instance.ScreenShowing)
            return;

        MazeManager.Instance.ReportHazardHit(gameObject.name); // for Analytics, e.g. "Pit" or "Spikes"
        AudioManager.Play("Hurt");

        if (World3Screens.Instance != null)
            World3Screens.Instance.HazardHit();
        else
            MazeManager.Instance.SendBackToRoomStart("Not yet.");
    }
}