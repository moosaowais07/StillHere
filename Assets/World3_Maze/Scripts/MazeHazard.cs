using UnityEngine;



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

        
        if (World3Screens.Instance != null && World3Screens.Instance.ScreenShowing)
            return;

        MazeManager.Instance.ReportHazardHit(gameObject.name); 
        AudioManager.Play("Hurt");

        if (World3Screens.Instance != null)
            World3Screens.Instance.HazardHit();
        else
            MazeManager.Instance.SendBackToRoomStart("Not yet.");
    }
}