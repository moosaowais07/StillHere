using System.Collections.Generic;
using UnityEngine;

// Saad stands in front of the door and presses W to go through.
// The "Press W to go through the door" text is drawn by MazeHud (same font as the other screens).
[RequireComponent(typeof(Collider2D))]
public class MazeDoor : MonoBehaviour
{
    public enum DoorType
    {
        Wrong,  // if Leads To is empty: sends Saad back to the start of the same room
        Right,  // if Leads To is empty: goes to the next room in the MazeManager list
        Exit    // the Locked Door at the end: finishes World 3
    }

    public DoorType doorType = DoorType.Wrong;

    [Tooltip("The room this door takes Saad to. If you fill this in, it is used instead of the Door Type.")]
    public MazeRoom leadsTo;

    // Every door in the scene, so MazeHud can tell if Saad is standing at any of them.
    static readonly List<MazeDoor> allDoors = new List<MazeDoor>();

    bool playerInside;

    public bool PlayerInside => playerInside;

    // True while Saad is standing at any door.
    public static bool PlayerAtAnyDoor
    {
        get
        {
            foreach (MazeDoor door in allDoors)
                if (door != null && door.playerInside) return true;
            return false;
        }
    }

    // Runs when you first add the script: ticks Is Trigger for you.
    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnEnable()
    {
        if (!allDoors.Contains(this)) allDoors.Add(this);
    }

    void OnDisable()
    {
        allDoors.Remove(this);
        playerInside = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (IsPlayer(other)) playerInside = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (IsPlayer(other)) playerInside = false;
    }

    void Update()
    {
        if (playerInside && MazeInput.UpPressed())
        {
            playerInside = false;
            if (MazeManager.Instance != null) MazeManager.Instance.UseDoor(this);
            else Debug.LogError("There is no MazeManager in the scene.");
        }
    }

    bool IsPlayer(Collider2D other)
    {
        if (other.CompareTag("Player")) return true;
        return other.attachedRigidbody != null && other.attachedRigidbody.CompareTag("Player");
    }

    // In the Scene view, draws a line from this door to the room it leads to.
    void OnDrawGizmos()
    {
        if (leadsTo == null) return;
        Gizmos.color = doorType == DoorType.Right ? Color.yellow : Color.red;
        Gizmos.DrawLine(transform.position, leadsTo.transform.position);
    }
}