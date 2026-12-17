using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class SplashSettingsBuilder
{
    private static readonly Color32 Background = new Color32(47, 93, 80, 255);
    private static readonly Color32 Leaf = new Color32(168, 213, 162, 255);
    private static readonly Color32 Cream = new Color32(255, 244, 214, 255);
    private static readonly Color32 Sun = new Color32(246, 185, 59, 255);
    private static readonly Color32 Water = new Color32(74, 144, 184, 255);

    private const string SplashPath = "Assets/Scenes/Splash.unity";
    private const string MenuPath = "Assets/Scenes/MainMenu.unity";
    private const string GamePath = "Assets/Scenes/Game.unity";

    [MenuItem("Tools/Sprout/Build Splash, Settings and Game")]
    public static void BuildAll()
    {
        BuildGame();
        BuildSettingsInMainMenu();
        BuildSplash();

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(SplashPath, true),
            new EditorBuildSettingsScene(MenuPath, true),
            new EditorBuildSettingsScene(GamePath, true)
        };

        EditorSceneManager.OpenScene(SplashPath, OpenSceneMode.Single);
        Debug.Log("Splash, Settings and Game are ready. Build order: 0 Splash, 1 MainMenu, 2 Game.");
    }

    // ---------------------------------------------------------------- Splash

    private static void BuildSplash()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        CreateCamera(Color.black);

        var canvas = CreateCanvas();
        var screenGroup = canvas.gameObject.AddComponent<CanvasGroup>();
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var sprite = Extra("UI/Skin/UISprite.psd");
        var knob = Extra("UI/Skin/Knob.psd");

        var background = NewRect("BackgroundImage", canvas.transform);
        Stretch(background);
        var backgroundImage = background.gameObject.AddComponent<Image>();
        backgroundImage.color = Background;
        backgroundImage.raycastTarget = false;

        var logo = NewRect("LogoGroup", canvas.transform);
        logo.sizeDelta = new Vector2(800, 500);
        logo.anchoredPosition = new Vector2(0, 130);
        var logoGroup = logo.gameObject.AddComponent<CanvasGroup>();

        var logoImageRect = NewRect("LogoImage", logo);
        logoImageRect.sizeDelta = new Vector2(240, 240);
        logoImageRect.anchoredPosition = new Vector2(0, 110);
        var logoImage = logoImageRect.gameObject.AddComponent<Image>();
        logoImage.sprite = knob;
        logoImage.color = Leaf;
        logoImage.raycastTarget = false;

        var logoText = MakeText("LogoText", logo, "SPROUT", 150, font, Cream, FontStyle.Bold);
        logoText.rectTransform.sizeDelta = new Vector2(800, 200);
        logoText.rectTransform.anchoredPosition = new Vector2(0, -100);

        var bar = NewRect("LoadingBar", canvas.transform);
        bar.sizeDelta = new Vector2(800, 50);
        bar.anchoredPosition = new Vector2(0, -250);
        var barImage = bar.gameObject.AddComponent<Image>();
        barImage.sprite = sprite;
        barImage.type = Image.Type.Sliced;
        barImage.color = Cream;
        barImage.raycastTarget = false;

        var fillRect = NewRect("LoadingFill", bar);
        Stretch(fillRect);
        fillRect.offsetMin = new Vector2(6, 6);
        fillRect.offsetMax = new Vector2(-6, -6);
        var fill = fillRect.gameObject.AddComponent<Image>();
        fill.sprite = sprite;
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = (int)Image.OriginHorizontal.Left;
        fill.fillAmount = 0f;
        fill.color = Sun;
        fill.raycastTarget = false;

        var label = MakeText("LoadingText", canvas.transform, "Loading...", 40, font, Cream, FontStyle.Normal);
        label.rectTransform.sizeDelta = new Vector2(600, 70);
        label.rectTransform.anchoredPosition = new Vector2(0, -330);

        var controllerObject = new GameObject("SplashController");
        var controller = controllerObject.AddComponent<SplashController>();
        var so = new SerializedObject(controller);
        so.FindProperty("screenGroup").objectReferenceValue = screenGroup;
        so.FindProperty("logoGroup").objectReferenceValue = logoGroup;
        so.FindProperty("logo").objectReferenceValue = logo;
        so.FindProperty("loadingBar").objectReferenceValue = bar;
        so.FindProperty("loadingFill").objectReferenceValue = fill;
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.SaveScene(scene, SplashPath);
    }

    // ------------------------------------------------------------------ Game

    private static void BuildGame()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        CreateCamera(Background);
        CreateEventSystem();

        var canvas = CreateCanvas();
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var sprite = Extra("UI/Skin/UISprite.psd");

        var background = NewRect("BackgroundImage", canvas.transform);
        Stretch(background);
        var backgroundImage = background.gameObject.AddComponent<Image>();
        backgroundImage.color = Background;
        backgroundImage.raycastTarget = false;

        var label = MakeText("GameText", canvas.transform, "Game scene (coming soon)", 90, font, Cream, FontStyle.Bold);
        label.rectTransform.sizeDelta = new Vector2(1400, 200);
        label.rectTransform.anchoredPosition = new Vector2(0, 120);

        var loaderObject = new GameObject("SceneLoader");
        var loader = loaderObject.AddComponent<SceneLoader>();

        var back = MakeButton(canvas.transform, "BackButton", "Back", new Vector2(0, -120), sprite, font);
        UnityEventTools.AddStringPersistentListener(back.onClick, loader.LoadScene, "MainMenu");

        EditorSceneManager.SaveScene(scene, GamePath);
    }

    // -------------------------------------------------------------- Settings

    private static void BuildSettingsInMainMenu()
    {
        EditorSceneManager.OpenScene(MenuPath, OpenSceneMode.Single);

        var canvas = Object.FindFirstObjectByType<Canvas>();
        var controller = Object.FindFirstObjectByType<MainMenuController>();
        if (canvas == null || controller == null)
        {
            Debug.LogError("MainMenu scene is missing the Canvas or MainMenuController. Run Tools > Sprout > Build Main Menu first.");
            return;
        }

        var camera = Camera.main;
        if (camera != null && camera.GetComponent<AudioListener>() == null)
        {
            camera.gameObject.AddComponent<AudioListener>();
        }

        var old = canvas.transform.Find("SettingsPanel");
        if (old != null)
        {
            Object.DestroyImmediate(old.gameObject);
        }
        var oldMusic = GameObject.Find("MusicSource");
        if (oldMusic != null)
        {
            Object.DestroyImmediate(oldMusic);
        }

        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var sprite = Extra("UI/Skin/UISprite.psd");
        var resources = new DefaultControls.Resources
        {
            standard = sprite,
            background = Extra("UI/Skin/Background.psd"),
            inputField = Extra("UI/Skin/InputFieldBackground.psd"),
            knob = Extra("UI/Skin/Knob.psd"),
            checkmark = Extra("UI/Skin/Checkmark.psd"),
            dropdown = Extra("UI/Skin/DropdownArrow.psd"),
            mask = Extra("UI/Skin/UIMask.psd")
        };

        var musicObject = new GameObject("MusicSource");
        var musicSource = musicObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = true;

        var root = NewRect("SettingsPanel", canvas.transform);
        Stretch(root);
        var canvasGroup = root.gameObject.AddComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        var overlay = NewRect("SettingsOverlay", root);
        Stretch(overlay);
        var overlayImage = overlay.gameObject.AddComponent<Image>();
        overlayImage.color = new Color(0f, 0f, 0f, 0.55f);

        var window = NewRect("SettingsWindow", root);
        window.sizeDelta = new Vector2(1000, 760);
        var windowImage = window.gameObject.AddComponent<Image>();
        windowImage.sprite = sprite;
        windowImage.type = Image.Type.Sliced;
        windowImage.color = Cream;

        var title = MakeText("SettingsTitle", window, "Settings", 80, font, Background, FontStyle.Bold);
        title.rectTransform.sizeDelta = new Vector2(800, 120);
        title.rectTransform.anchoredPosition = new Vector2(0, 285);

        MakeRowLabel(window, "VolumeLabel", "Volume", 110, font);
        MakeRowLabel(window, "MusicLabel", "Music", -20, font);
        MakeRowLabel(window, "QualityLabel", "Quality", -150, font);

        var sliderObject = DefaultControls.CreateSlider(resources);
        sliderObject.name = "VolumeSlider";
        sliderObject.transform.SetParent(window, false);
        var sliderRect = (RectTransform)sliderObject.transform;
        sliderRect.sizeDelta = new Vector2(360, 20);
        sliderRect.localScale = new Vector3(1.5f, 1.5f, 1f);
        sliderRect.anchoredPosition = new Vector2(190, 110);
        var slider = sliderObject.GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 1f;

        var toggleObject = DefaultControls.CreateToggle(resources);
        toggleObject.name = "MusicToggle";
        toggleObject.transform.SetParent(window, false);
        var toggleRect = (RectTransform)toggleObject.transform;
        toggleRect.sizeDelta = new Vector2(60, 20);
        toggleRect.localScale = new Vector3(2f, 2f, 1f);
        toggleRect.anchoredPosition = new Vector2(-20, -20);
        var toggle = toggleObject.GetComponent<Toggle>();
        toggle.isOn = true;
        var toggleLabel = toggleObject.transform.Find("Label");
        if (toggleLabel != null)
        {
            Object.DestroyImmediate(toggleLabel.gameObject);
        }

        var dropdownObject = DefaultControls.CreateDropdown(resources);
        dropdownObject.name = "QualityDropdown";
        dropdownObject.transform.SetParent(window, false);
        var dropdownRect = (RectTransform)dropdownObject.transform;
        dropdownRect.sizeDelta = new Vector2(260, 30);
        dropdownRect.localScale = new Vector3(2f, 2f, 1f);
        dropdownRect.anchoredPosition = new Vector2(190, -150);
        var dropdown = dropdownObject.GetComponent<Dropdown>();

        foreach (var control in new[] { sliderObject, toggleObject, dropdownObject })
        {
            foreach (var t in control.GetComponentsInChildren<Transform>(true))
            {
                t.name = t.name.Replace(" ", "");
            }
        }

        var back = MakeButton(window, "BackButton", "Back", new Vector2(0, -285), sprite, font);
        ((RectTransform)back.transform).sizeDelta = new Vector2(320, 90);

        var panel = root.gameObject.AddComponent<SettingsPanel>();
        var panelSo = new SerializedObject(panel);
        panelSo.FindProperty("canvasGroup").objectReferenceValue = canvasGroup;
        panelSo.FindProperty("window").objectReferenceValue = window;
        panelSo.FindProperty("volumeSlider").objectReferenceValue = slider;
        panelSo.FindProperty("musicToggle").objectReferenceValue = toggle;
        panelSo.FindProperty("qualityDropdown").objectReferenceValue = dropdown;
        panelSo.FindProperty("musicSource").objectReferenceValue = musicSource;
        panelSo.ApplyModifiedPropertiesWithoutUndo();

        UnityEventTools.AddPersistentListener(back.onClick, panel.Close);

        var controllerSo = new SerializedObject(controller);
        controllerSo.FindProperty("settingsPanel").objectReferenceValue = panel;
        controllerSo.ApplyModifiedPropertiesWithoutUndo();

        // Keep the panel above the menu buttons.
        root.SetAsLastSibling();

        EditorSceneManager.MarkSceneDirty(controller.gameObject.scene);
        EditorSceneManager.SaveScene(controller.gameObject.scene);
    }

    // --------------------------------------------------------------- Helpers

    private static Sprite Extra(string path)
    {
        return AssetDatabase.GetBuiltinExtraResource<Sprite>(path);
    }

    private static void CreateCamera(Color background)
    {
        var cameraObject = new GameObject("MainCamera");
        cameraObject.tag = "MainCamera";
        var camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = background;
        cameraObject.AddComponent<AudioListener>();
    }

    private static void CreateEventSystem()
    {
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
    }

    private static Canvas CreateCanvas()
    {
        var canvasObject = new GameObject("Canvas", typeof(RectTransform));
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        canvasObject.AddComponent<GraphicRaycaster>();
        return canvas;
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

    private static Text MakeText(string name, Transform parent, string content, int size, Font font, Color color, FontStyle style)
    {
        var rect = NewRect(name, parent);
        var text = rect.gameObject.AddComponent<Text>();
        text.text = content;
        text.font = font;
        text.fontSize = size;
        text.fontStyle = style;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = color;
        text.raycastTarget = false;
        return text;
    }

    private static void MakeRowLabel(Transform parent, string name, string content, float y, Font font)
    {
        var text = MakeText(name, parent, content, 52, font, Background, FontStyle.Bold);
        text.alignment = TextAnchor.MiddleLeft;
        text.rectTransform.sizeDelta = new Vector2(320, 80);
        text.rectTransform.anchoredPosition = new Vector2(-330, y);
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

        var labelText = MakeText(name.Replace("Button", "Label"), rect, label, 56, font, Background, FontStyle.Bold);
        Stretch(labelText.rectTransform);
        return button;
    }
}
