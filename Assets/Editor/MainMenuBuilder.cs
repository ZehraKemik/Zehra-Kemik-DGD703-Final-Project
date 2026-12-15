using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class MainMenuBuilder
{
    private static readonly Color32 Background = new Color32(47, 93, 80, 255);
    private static readonly Color32 Cream = new Color32(255, 244, 214, 255);
    private static readonly Color32 Sun = new Color32(246, 185, 59, 255);
    private static readonly Color32 DarkGreen = new Color32(47, 93, 80, 255);

    [MenuItem("Tools/Sprout/Build Main Menu")]
    public static void Build()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var cameraObject = new GameObject("MainCamera");
        cameraObject.tag = "MainCamera";
        var camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Background;

        var eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<EventSystem>();
        var inputModuleType = System.Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
        if (inputModuleType != null)
        {
            var module = eventSystem.AddComponent(inputModuleType);
            var assign = inputModuleType.GetMethod("AssignDefaultActions");
            if (assign != null)
            {
                assign.Invoke(module, null);
            }
        }
        else
        {
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        var canvasObject = new GameObject("Canvas", typeof(RectTransform));
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        canvasObject.AddComponent<GraphicRaycaster>();

        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

        var background = NewRect("BackgroundImage", canvasObject.transform);
        Stretch(background);
        var backgroundImage = background.gameObject.AddComponent<Image>();
        backgroundImage.color = Background;
        backgroundImage.raycastTarget = false;

        var title = NewRect("TitleText", canvasObject.transform);
        title.sizeDelta = new Vector2(1200, 240);
        title.anchoredPosition = new Vector2(0, 270);
        var titleText = title.gameObject.AddComponent<Text>();
        titleText.text = "SPROUT";
        titleText.font = font;
        titleText.fontSize = 170;
        titleText.fontStyle = FontStyle.Bold;
        titleText.alignment = TextAnchor.MiddleCenter;
        titleText.color = Cream;
        titleText.raycastTarget = false;
        title.gameObject.AddComponent<TitleBreathe>();

        var controllerObject = new GameObject("MainMenuController");
        var controller = controllerObject.AddComponent<MainMenuController>();

        var play = MakeButton(canvasObject.transform, "PlayButton", "Play", new Vector2(0, 40), sprite, font);
        var settings = MakeButton(canvasObject.transform, "SettingsButton", "Settings", new Vector2(0, -100), sprite, font);
        var quit = MakeButton(canvasObject.transform, "QuitButton", "Quit", new Vector2(0, -240), sprite, font);

        UnityEventTools.AddPersistentListener(play.onClick, controller.Play);
        UnityEventTools.AddPersistentListener(settings.onClick, controller.OpenSettings);
        UnityEventTools.AddPersistentListener(quit.onClick, controller.Quit);

        const string path = "Assets/Scenes/MainMenu.unity";
        EditorSceneManager.SaveScene(scene, path);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(path, true) };
        Debug.Log("MainMenu scene created at " + path);
    }

    private static RectTransform NewRect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static Button MakeButton(Transform parent, string name, string label, Vector2 position, Sprite sprite, Font font)
    {
        var rect = NewRect(name, parent);
        rect.sizeDelta = new Vector2(420, 110);
        rect.anchoredPosition = position;

        var image = rect.gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.type = Image.Type.Sliced;
        image.color = Sun;

        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        rect.gameObject.AddComponent<ButtonPunch>();

        var labelRect = NewRect(name.Replace("Button", "Label"), rect);
        Stretch(labelRect);
        var text = labelRect.gameObject.AddComponent<Text>();
        text.text = label;
        text.font = font;
        text.fontSize = 56;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = DarkGreen;
        text.raycastTarget = false;

        return button;
    }
}
