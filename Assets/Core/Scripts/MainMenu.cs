using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public sealed class MainMenu : MonoBehaviour
{
    private void Start()
    {
        if (Camera.main == null)
        {
            var cameraObject = new GameObject("Main Menu Camera");
            var camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.02f, 0.02f, 0.06f, 1f);
            cameraObject.tag = "MainCamera";
        }

        if (EventSystem.current == null)
        {
            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }
        var canvasObject = new GameObject("Main Menu Canvas");
        var canvas = canvasObject.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<CanvasScaler>(); canvasObject.AddComponent<GraphicRaycaster>();
        var background = new GameObject("Background"); background.transform.SetParent(canvasObject.transform, false);
        var image = background.AddComponent<Image>(); image.color = new Color(0.02f, 0.02f, 0.06f, 1f);
        var bgRect = background.GetComponent<RectTransform>(); bgRect.anchorMin = Vector2.zero; bgRect.anchorMax = Vector2.one; bgRect.offsetMin = bgRect.offsetMax = Vector2.zero;
        AddText(canvasObject.transform, "STILL HERE", 64, new Vector2(0, 170));
        AddButton(canvasObject.transform, "Start Game", new Vector2(0, 20), () => SceneManager.LoadScene("Level1"));
        AddButton(canvasObject.transform, "Quit", new Vector2(0, -70), Application.Quit);
    }

    private static void AddText(Transform parent, string value, int size, Vector2 position)
    { var go = new GameObject(value); go.transform.SetParent(parent, false); var t = go.AddComponent<TextMeshProUGUI>(); t.text = value; t.fontSize = size; t.alignment = TextAlignmentOptions.Center; t.color = new Color(0.7f,0.68f,0.9f,1); var r=go.GetComponent<RectTransform>(); r.sizeDelta=new Vector2(700,90); r.anchoredPosition=position; }
    private static void AddButton(Transform parent, string label, Vector2 position, UnityEngine.Events.UnityAction action)
    { var go=new GameObject(label); go.transform.SetParent(parent,false); var image=go.AddComponent<Image>(); image.color=new Color(0.16f,0.14f,0.25f,1); var b=go.AddComponent<Button>(); b.onClick.AddListener(action); var r=go.GetComponent<RectTransform>(); r.sizeDelta=new Vector2(360,64); r.anchoredPosition=position; AddText(go.transform,label,28,Vector2.zero); }
}
