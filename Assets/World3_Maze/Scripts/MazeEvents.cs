// World 3 custom Analytics events.
// Each class here must match an event with the SAME name and parameters
// in the Unity Dashboard (Analytics > Event Manager), or the event is rejected.
//
// (This file deliberately has no "using UnityEngine;", because UnityEngine also has a class
//  called Event and the two names would clash.)

// Saad walks into a room.
public class W3RoomEnteredEvent : Unity.Services.Analytics.Event
{
    public W3RoomEnteredEvent() : base("w3RoomEntered") { }

    public string RoomName { set { SetParameter("roomName", value); } }
    public bool IsLostRoom { set { SetParameter("isLostRoom", value); } }
    public string PreviousRoom { set { SetParameter("previousRoom", value); } }
    public float TimeInPreviousRoom { set { SetParameter("timeInPreviousRoom", value); } }
    public float TimeInWorld { set { SetParameter("timeInWorld", value); } }
}

// Saad goes through a wrong door.
public class W3WrongDoorEvent : Unity.Services.Analytics.Event
{
    public W3WrongDoorEvent() : base("w3WrongDoor") { }

    public string RoomName { set { SetParameter("roomName", value); } }
    public string LeadsToRoom { set { SetParameter("leadsToRoom", value); } }
}

// Saad touches a pit or spikes.
public class W3HazardHitEvent : Unity.Services.Analytics.Event
{
    public W3HazardHitEvent() : base("w3HazardHit") { }

    public string RoomName { set { SetParameter("roomName", value); } }
    public string HazardType { set { SetParameter("hazardType", value); } }
}

// A dark hand catches Ayesha.
public class W3AyeshaGrabbedEvent : Unity.Services.Analytics.Event
{
    public W3AyeshaGrabbedEvent() : base("w3AyeshaGrabbed") { }

    public string RoomName { set { SetParameter("roomName", value); } }
}

// Saad opens the Locked Door and finishes World 3.
public class W3WorldCompleteEvent : Unity.Services.Analytics.Event
{
    public W3WorldCompleteEvent() : base("w3WorldComplete") { }

    public float TotalTime { set { SetParameter("totalTime", value); } }
    public int WrongDoorCount { set { SetParameter("wrongDoorCount", value); } }
    public int HazardHitCount { set { SetParameter("hazardHitCount", value); } }
    public int RoomsVisited { set { SetParameter("roomsVisited", value); } }
}
