using System.Collections.Generic;
using UnityEngine;



[RequireComponent(typeof(Collider2D))]
public class MazeDoor : MonoBehaviour
{
    public enum DoorType
    {
        Wrong,  
        Right,  
        Exit    
    }

    public DoorType doorType = DoorType.Wrong;

    [Tooltip("The room this door takes Saad to. If you fill this in, it is used instead of the Door Type.")]
    public MazeRoom leadsTo;

    
    static readonly List<MazeDoor> allDoors = new List<MazeDoor>();

    bool playerInside;

    public bool PlayerInside => playerInside;

    
    public static bool PlayerAtAnyDoor
    {
        get
        {
            foreach (MazeDoor door in allDoors)
                if (door != null && door.playerInside) return true;
            return false;
        }
    }

    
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

    
    void OnDrawGizmos()
    {
        if (leadsTo == null) return;
        Gizmos.color = doorType == DoorType.Right ? Color.yellow : Color.red;
        Gizmos.DrawLine(transform.position, leadsTo.transform.position);
    }
}