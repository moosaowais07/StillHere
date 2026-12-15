using UnityEngine;


[RequireComponent(typeof(MazeRoom))]
public class LightsOnInRoom : MonoBehaviour
{
    MazeRoom room;
    DarknessOverlay darkness;

    void Start()
    {
        room = GetComponent<MazeRoom>();
        darkness = FindFirstObjectByType<DarknessOverlay>();
    }

    void Update()
    {
        if (MazeManager.Instance == null || darkness == null) return;
        darkness.SetDark(MazeManager.Instance.CurrentRoom != room);
    }
}