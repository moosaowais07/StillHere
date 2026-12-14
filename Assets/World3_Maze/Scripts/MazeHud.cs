using TMPro;
using UnityEngine;

// Shows World 3's on-screen texts in the same font as the other screens:
//   - "Follow Ayesha." in the top corner
//   - "Press W to go through the door" while Saad stands at a door
//   - short messages like "...this isn't the way."
// They are hidden while the intro, "Not yet" or end screen is showing, and while the game is paused.
// Put this on the Canvas and drag the three texts in.
public class MazeHud : MonoBehaviour
{
    public TMP_Text hintText;
    public TMP_Text doorPromptText;
    public TMP_Text messageText;

    void Start()
    {
        if (hintText != null) hintText.text = "Follow Ayesha.";
        if (doorPromptText != null) doorPromptText.text = "Press W to go through the door";
        Refresh();
    }

    void Update()
    {
        Refresh();
    }

    void Refresh()
    {
        MazeManager maze = MazeManager.Instance;

        bool screenShowing = World3Screens.Instance != null && World3Screens.Instance.ScreenShowing;
        bool canShow = maze != null && !maze.WorldComplete && !screenShowing && !PauseMenu.IsPaused;

        SetVisible(hintText, canShow && maze.showHint);
        SetVisible(doorPromptText, canShow && MazeDoor.PlayerAtAnyDoor);

        string message = maze != null ? maze.CurrentMessage : "";
        if (messageText != null && canShow && message.Length > 0)
            messageText.text = message;
        SetVisible(messageText, canShow && message.Length > 0);
    }

    static void SetVisible(TMP_Text text, bool visible)
    {
        if (text != null && text.gameObject.activeSelf != visible)
            text.gameObject.SetActive(visible);
    }
}