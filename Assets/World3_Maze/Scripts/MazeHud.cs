using TMPro;
using UnityEngine;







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