using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class MainMenuSceneBuilder
{
    private const string MainMenuPath = "Assets/Scenes/MainMenu.unity";
    private const string GameplayPath = "Assets/Scenes/Map.unity";
    private const string EnglishFontAssetPath =
        "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";
    private const string KhmerFontAssetPath =
        "Assets/Fonts/Khmer/NotoSansKhmer-Variable SDF.asset";
    private static readonly Color Bone = new Color32(0xF2, 0xED, 0xE4, 0xFF);
    private static readonly Color WarmStone = new Color32(0xD8, 0xC8, 0xB0, 0xFF);
    private static readonly Color Charcoal = new Color32(0x1B, 0x1C, 0x22, 0xE6);
    private static readonly Color MutedBorder = new Color32(0x5A, 0x5E, 0x6A, 0xFF);

    [MenuItem("Tools/Rolling Ball/Build Main Menu and Map")]
    public static void BuildMainMenuAndGameplayScene()
    {
        EnsureTmpEssentials();
        EnsureGameplayScene();
        Scene menuScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        ConfigureEnvironment();
        BuildMenuScene();
        EditorSceneManager.SaveScene(menuScene, MainMenuPath);
        ConfigureBuildSettings();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Rolling Ball MainMenu and Map scenes are ready. MainMenu is index 0 and Map is index 1.");
    }

    private static void EnsureTmpEssentials()
    {
        if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(EnglishFontAssetPath) == null)
        {
            TMP_PackageResourceImporter.ImportResources(true, false, false);
            AssetDatabase.Refresh();
        }
    }

    private static void EnsureGameplayScene()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(GameplayPath) == null)
        {
            throw new System.InvalidOperationException(
                "The existing Assets/Scenes/Map.unity gameplay scene could not be found.");
        }
    }

    private static void ConfigureEnvironment()
    {
        Material skybox = AssetDatabase.LoadAssetAtPath<Material>(
            "Assets/Element/Inferno_World_Free/Skyboxes/Skybox_1.mat");
        if (skybox != null)
        {
            RenderSettings.skybox = skybox;
        }
    }

    private static void BuildMenuScene()
    {
        TMP_FontAsset englishFont = FindEnglishFont();
        TMP_FontAsset khmerFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(KhmerFontAssetPath);
        if (englishFont == null)
        {
            Debug.LogWarning(
                "No TMP_FontAsset is imported for English. Import TMP Essential Resources and assign an " +
                "English font in MainMenuLocalization.");
        }
        if (khmerFont == null)
        {
            Debug.LogWarning(
                "No Khmer TMP_FontAsset is imported at " + KhmerFontAssetPath +
                ". Create or import one and assign it in MainMenuLocalization.");
        }

        GameObject cameraObject = new GameObject("Menu Background Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.Skybox;
        camera.fieldOfView = 60f;
        camera.farClipPlane = 1000f;
        camera.depth = -1f;
        cameraObject.transform.position = new Vector3(0f, 6f, -12f);
        cameraObject.transform.rotation = Quaternion.LookRotation(new Vector3(0f, 2f, 10f) -
            cameraObject.transform.position, Vector3.up);

        GameObject eventSystemObject = new GameObject("EventSystem");
        eventSystemObject.AddComponent<EventSystem>();
        eventSystemObject.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();

        GameObject canvasObject = new GameObject(
            "Main Menu Canvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 0;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        Transform canvasTransform = canvasObject.transform;
        GameObject fallbackObject = CreatePanel(
            "Fallback Background",
            canvasTransform,
            Vector2.zero,
            Vector2.one,
            Vector2.zero,
            Vector2.zero,
            new Color(0.035f, 0.04f, 0.055f, 0f));
        Image fallbackBackground = fallbackObject.GetComponent<Image>();
        fallbackBackground.raycastTarget = false;

        GameObject scrimObject = CreateRect("Matte Lava Vignette", canvasTransform,
            new Vector2(0f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
        MatteGradientScrim scrim = scrimObject.AddComponent<MatteGradientScrim>();
        scrim.raycastTarget = false;

        TMP_Text titleShadow = CreateText(
            "Title Underlay",
            canvasTransform,
            "Rolling Ball forever",
            84f,
            TextAlignmentOptions.Center,
            new Color(0.01f, 0.012f, 0.018f, 0.85f),
            englishFont,
            new Vector2(0.5f, 1f),
            new Vector2(0.5f, 1f),
            new Vector2(1180f, 190f),
            new Vector2(0f, -160f));
        titleShadow.GetComponent<RectTransform>().anchoredPosition += new Vector2(0f, -5f);

        CreateText(
            "Rolling Ball forever",
            canvasTransform,
            "Rolling Ball forever",
            84f,
            TextAlignmentOptions.Center,
            Bone,
            englishFont,
            new Vector2(0.5f, 1f),
            new Vector2(0.5f, 1f),
            new Vector2(1180f, 190f),
            new Vector2(0f, -160f),
            true);

        GameObject buttonsRoot = CreateRect(
            "Main Buttons",
            canvasTransform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(600f, 330f),
            new Vector2(0f, -260f));
        VerticalLayoutGroup buttonLayout = buttonsRoot.AddComponent<VerticalLayoutGroup>();
        buttonLayout.childAlignment = TextAnchor.MiddleCenter;
        buttonLayout.spacing = 14f;
        buttonLayout.childControlWidth = false;
        buttonLayout.childControlHeight = true;
        buttonLayout.childForceExpandWidth = false;
        buttonLayout.childForceExpandHeight = false;
        buttonLayout.padding = new RectOffset(0, 0, 2, 2);

        Button playButton = CreateMenuButton(
            "Play Button", "PLAY", buttonsRoot.transform, englishFont, 420f, 86f, 32f, true);
        Button settingsButton = CreateMenuButton(
            "Settings Button", "SETTINGS", buttonsRoot.transform, englishFont, 360f, 66f, 25f, false);
        Button quitButton = CreateMenuButton(
            "Quit Button", "QUIT", buttonsRoot.transform, englishFont, 360f, 66f, 25f, false);

        GameObject languageButtonObject = CreateMatteButton(
            "Language Toggle",
            canvasTransform,
            new Vector2(1f, 1f),
            new Vector2(1f, 1f),
            new Vector2(230f, 72f),
            new Vector2(-142f, -58f),
            Charcoal);
        Button languageButton = languageButtonObject.GetComponent<Button>();
        Outline languageOutline = languageButtonObject.AddComponent<Outline>();
        languageOutline.effectColor = new Color(0.76f, 0.60f, 0.39f, 1f);
        languageOutline.effectDistance = new Vector2(2f, 2f);
        TMP_Text languageLabel = CreateText(
            "Language Label",
            languageButtonObject.transform,
            "EN",
            24f,
            TextAlignmentOptions.Center,
            Bone,
            englishFont,
            Vector2.zero,
            Vector2.one,
            Vector2.zero,
            Vector2.zero);
        languageLabel.enableAutoSizing = true;
        languageLabel.fontSizeMin = 18f;
        languageLabel.fontSizeMax = 28f;

        CreateText(
            "Version",
            canvasTransform,
            "v0.1.0",
            20f,
            TextAlignmentOptions.BottomLeft,
            new Color(0.85f, 0.82f, 0.76f, 0.64f),
            englishFont,
            Vector2.zero,
            Vector2.zero,
            new Vector2(240f, 56f),
            new Vector2(46f, 30f));

        GameObject settingsModal = BuildSettingsModal(
            canvasTransform,
            englishFont,
            out Button settingsBackdropButton,
            out Button settingsCloseButton);
        GameObject transitionObject = CreateRect(
            "TransitionOverlay",
            canvasTransform,
            Vector2.zero,
            Vector2.one,
            Vector2.zero,
            Vector2.zero);
        Image transitionImage = transitionObject.AddComponent<Image>();
        transitionImage.color = new Color(0.015f, 0.016f, 0.022f, 1f);
        transitionImage.raycastTarget = true;
        CanvasGroup transitionGroup = transitionObject.AddComponent<CanvasGroup>();
        transitionGroup.alpha = 0f;
        transitionGroup.interactable = false;
        transitionGroup.blocksRaycasts = false;
        TMP_Text loadingLabel = CreateText(
            "Loading Label",
            transitionObject.transform,
            "LOADING...",
            24f,
            TextAlignmentOptions.Center,
            Bone,
            englishFont,
            new Vector2(0.5f, 0.2f),
            new Vector2(0.5f, 0.2f),
            new Vector2(480f, 64f),
            Vector2.zero);
        transitionObject.transform.SetAsLastSibling();

        MainMenuController controller = new GameObject("MainMenuController").AddComponent<MainMenuController>();
        MainMenuLocalization localization = controller.gameObject.AddComponent<MainMenuLocalization>();
        localization.Configure(
            englishFont,
            khmerFont,
            CreateLocalizedLabels(settingsModal, playButton, settingsButton, quitButton, loadingLabel),
            languageLabel,
            languageButtonObject.GetComponent<Image>(),
            languageOutline);
        controller.Configure(
            settingsModal,
            transitionGroup,
            loadingLabel,
            playButton,
            settingsButton,
            quitButton,
            languageButton,
            settingsBackdropButton,
            settingsCloseButton,
            localization);
        controller.gameObject.AddComponent<MainMenuBackground>().Configure(fallbackBackground);
    }

    private static GameObject BuildSettingsModal(
        Transform canvas,
        TMP_FontAsset font,
        out Button backdropButton,
        out Button closeButton)
    {
        GameObject modal = CreateRect(
            "SettingsModal",
            canvas,
            Vector2.zero,
            Vector2.one,
            Vector2.zero,
            Vector2.zero);

        GameObject backdrop = CreateMatteButton(
            "Settings Backdrop",
            modal.transform,
            Vector2.zero,
            Vector2.one,
            Vector2.zero,
            Vector2.zero,
            new Color(0.008f, 0.009f, 0.014f, 0.76f));
        backdropButton = backdrop.GetComponent<Button>();

        GameObject panel = CreatePanel(
            "Settings Panel",
            modal.transform,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(760f, 560f),
            Vector2.zero,
            new Color(0.085f, 0.092f, 0.11f, 0.98f));
        Image panelImage = panel.GetComponent<Image>();
        panelImage.raycastTarget = true;
        panel.AddComponent<Outline>().effectColor = MutedBorder;

        CreateText(
            "Settings Title",
            panel.transform,
            "SETTINGS",
            36f,
            TextAlignmentOptions.Center,
            Bone,
            font,
            new Vector2(0.5f, 1f),
            new Vector2(0.5f, 1f),
            new Vector2(520f, 76f),
            new Vector2(0f, -45f));

        Slider master = CreateSettingsRow(
            panel.transform, "Master Volume", 90f, "MASTER", font);
        Slider music = CreateSettingsRow(
            panel.transform, "Music Volume", 10f, "MUSIC", font);
        Slider sfx = CreateSettingsRow(
            panel.transform, "SFX Volume", -70f, "SFX", font);
        Toggle fullscreen = CreateFullscreenToggle(panel.transform, font);
        closeButton = CreateMenuButton(
            "Settings Close Button", "CLOSE", panel.transform, font, 200f, 60f, 23f, false);
        RectTransform closeRect = closeButton.GetComponent<RectTransform>();
        closeRect.anchorMin = new Vector2(0.5f, 0f);
        closeRect.anchorMax = new Vector2(0.5f, 0f);
        closeRect.anchoredPosition = new Vector2(0f, 42f);
        SettingsController settingsController = modal.AddComponent<SettingsController>();
        settingsController.Configure(
            master,
            music,
            sfx,
            fullscreen,
            null,
            new AudioSource[0],
            new AudioSource[0]);
        modal.SetActive(false);
        return modal;
    }

    private static Slider CreateSettingsRow(
        Transform parent,
        string objectName,
        float y,
        string label,
        TMP_FontAsset font)
    {
        GameObject row = CreateRect(
            objectName,
            parent,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(590f, 54f),
            new Vector2(0f, y));
        CreateText(
            objectName + " Label",
            row.transform,
            label,
            21f,
            TextAlignmentOptions.MidlineLeft,
            Bone,
            font,
            new Vector2(0f, 0f),
            new Vector2(0.38f, 1f),
            Vector2.zero,
            Vector2.zero);

        GameObject sliderObject = CreateRect(
            objectName + " Slider",
            row.transform,
            new Vector2(0.43f, 0.5f),
            new Vector2(1f, 0.5f),
            new Vector2(-10f, 30f),
            Vector2.zero);
        Slider slider = sliderObject.AddComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 1f;
        slider.direction = Slider.Direction.LeftToRight;

        GameObject background = CreatePanel(
            "Slider Track",
            sliderObject.transform,
            Vector2.zero,
            Vector2.one,
            Vector2.zero,
            Vector2.zero,
            new Color(0.055f, 0.06f, 0.072f, 1f));
        background.GetComponent<Image>().raycastTarget = false;
        RectTransform fillArea = CreateRect(
            "Fill Area",
            sliderObject.transform,
            new Vector2(0f, 0.25f),
            new Vector2(1f, 0.75f),
            new Vector2(-12f, 0f),
            new Vector2(-12f, 0f)).GetComponent<RectTransform>();
        GameObject fillObject = CreatePanel(
            "Fill",
            fillArea,
            Vector2.zero,
            new Vector2(1f, 1f),
            Vector2.zero,
            Vector2.zero,
            WarmStone);
        slider.fillRect = fillObject.GetComponent<RectTransform>();

        GameObject handleArea = CreateRect(
            "Handle Slide Area",
            sliderObject.transform,
            new Vector2(0f, 0f),
            new Vector2(1f, 1f),
            new Vector2(-22f, 0f),
            new Vector2(0f, 0f));
        GameObject handle = CreatePanel(
            "Handle",
            handleArea.transform,
            new Vector2(1f, 0.5f),
            new Vector2(1f, 0.5f),
            new Vector2(24f, 24f),
            Vector2.zero,
            Bone);
        slider.handleRect = handle.GetComponent<RectTransform>();
        slider.targetGraphic = handle.GetComponent<Image>();
        slider.navigation = new Navigation { mode = Navigation.Mode.Automatic };
        return slider;
    }

    private static Toggle CreateFullscreenToggle(Transform parent, TMP_FontAsset font)
    {
        GameObject root = CreateRect(
            "Fullscreen Toggle",
            parent,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(420f, 52f),
            new Vector2(0f, -145f));
        Image checkboxImage = root.AddComponent<Image>();
        checkboxImage.sprite = GetMatteSprite();
        checkboxImage.type = checkboxImage.sprite != null && checkboxImage.sprite.border.sqrMagnitude > 0f
            ? Image.Type.Sliced
            : Image.Type.Simple;
        checkboxImage.color = new Color(0.07f, 0.075f, 0.09f, 1f);
        Toggle toggle = root.AddComponent<Toggle>();
        toggle.targetGraphic = checkboxImage;

        GameObject mark = CreatePanel(
            "Checkmark",
            root.transform,
            new Vector2(0f, 0.5f),
            new Vector2(0f, 0.5f),
            new Vector2(18f, 18f),
            new Vector2(22f, 0f),
            WarmStone);
        toggle.graphic = mark.GetComponent<Image>();
        CreateText(
            "Fullscreen Label",
            root.transform,
            "FULLSCREEN",
            21f,
            TextAlignmentOptions.MidlineLeft,
            Bone,
            font,
            new Vector2(0f, 0f),
            new Vector2(1f, 1f),
            new Vector2(-60f, 0f),
            new Vector2(58f, 0f));
        return toggle;
    }

    private static List<MainMenuLocalizedLabel> CreateLocalizedLabels(
        GameObject settingsModal,
        Button play,
        Button settings,
        Button quit,
        TMP_Text loading)
    {
        List<MainMenuLocalizedLabel> labels = new List<MainMenuLocalizedLabel>
        {
            new MainMenuLocalizedLabel { text = play.GetComponentInChildren<TMP_Text>(), english = "PLAY", khmer = "ចាប់ផ្ដើម" },
            new MainMenuLocalizedLabel { text = settings.GetComponentInChildren<TMP_Text>(), english = "SETTINGS", khmer = "ការកំណត់" },
            new MainMenuLocalizedLabel { text = quit.GetComponentInChildren<TMP_Text>(), english = "QUIT", khmer = "ចាកចេញ" },
            new MainMenuLocalizedLabel { text = loading, english = "LOADING...", khmer = "កំពុងផ្ទុក..." }
        };

        TMP_Text[] modalTexts = settingsModal.GetComponentsInChildren<TMP_Text>(true);
        for (int i = 0; i < modalTexts.Length; i++)
        {
            TMP_Text text = modalTexts[i];
            switch (text.gameObject.name)
            {
                case "Settings Title":
                    labels.Add(new MainMenuLocalizedLabel { text = text, english = "SETTINGS", khmer = "ការកំណត់" });
                    break;
                case "Master Volume Label":
                    labels.Add(new MainMenuLocalizedLabel { text = text, english = "MASTER", khmer = "សំឡេងទាំងអស់" });
                    break;
                case "Music Volume Label":
                    labels.Add(new MainMenuLocalizedLabel { text = text, english = "MUSIC", khmer = "តន្ត្រី" });
                    break;
                case "SFX Volume Label":
                    labels.Add(new MainMenuLocalizedLabel { text = text, english = "SFX", khmer = "សំឡេងបែបផែន" });
                    break;
                case "Fullscreen Label":
                    labels.Add(new MainMenuLocalizedLabel { text = text, english = "FULLSCREEN", khmer = "ពេញអេក្រង់" });
                    break;
                case "Label":
                    labels.Add(new MainMenuLocalizedLabel { text = text, english = "CLOSE", khmer = "បិទ" });
                    break;
            }
        }

        return labels;
    }

    private static Button CreateMenuButton(
        string name,
        string label,
        Transform parent,
        TMP_FontAsset font,
        float width,
        float height,
        float fontSize,
        bool primary)
    {
        GameObject buttonObject = CreateMatteButton(
            name,
            parent,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(width, height),
            Vector2.zero,
            primary ? Charcoal : new Color(0.08f, 0.085f, 0.105f, 0.9f));
        LayoutElement layout = buttonObject.AddComponent<LayoutElement>();
        layout.preferredWidth = width;
        layout.preferredHeight = height;
        Outline outline = buttonObject.AddComponent<Outline>();
        outline.effectColor = primary ? WarmStone : MutedBorder;
        outline.effectDistance = new Vector2(1.5f, 1.5f);
        buttonObject.AddComponent<MatteButtonFeedback>();

        TMP_Text text = CreateText(
            "Label",
            buttonObject.transform,
            label,
            fontSize,
            TextAlignmentOptions.Center,
            Bone,
            font,
            Vector2.zero,
            Vector2.one,
            Vector2.zero,
            Vector2.zero);
        text.enableAutoSizing = true;
        text.fontSizeMin = primary ? 24f : 18f;
        text.fontSizeMax = fontSize;
        text.margin = new Vector4(20f, 6f, 20f, 6f);
        return buttonObject.GetComponent<Button>();
    }

    private static GameObject CreateMatteButton(
        string name,
        Transform parent,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 size,
        Vector2 position,
        Color color)
    {
        GameObject buttonObject = CreatePanel(
            name,
            parent,
            anchorMin,
            anchorMax,
            size,
            position,
            color);
        Image image = buttonObject.GetComponent<Image>();
        image.sprite = GetMatteSprite();
        image.type = image.sprite != null && image.sprite.border.sqrMagnitude > 0f
            ? Image.Type.Sliced
            : Image.Type.Simple;
        image.raycastTarget = true;

        Button button = buttonObject.AddComponent<Button>();
        button.targetGraphic = image;
        ColorBlock colors = button.colors;
        colors.normalColor = color;
        colors.highlightedColor = Color.Lerp(color, new Color(0.92f, 0.85f, 0.73f, color.a), 0.12f);
        colors.pressedColor = Color.Lerp(color, Color.black, 0.2f);
        colors.selectedColor = colors.highlightedColor;
        colors.disabledColor = new Color(color.r, color.g, color.b, color.a * 0.5f);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.1f;
        button.colors = colors;
        return buttonObject;
    }

    private static GameObject CreatePanel(
        string name,
        Transform parent,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 size,
        Vector2 position,
        Color color)
    {
        GameObject panel = CreateRect(name, parent, anchorMin, anchorMax, size, position);
        Image image = panel.AddComponent<Image>();
        image.color = color;
        return panel;
    }

    private static TMP_Text CreateText(
        string name,
        Transform parent,
        string value,
        float fontSize,
        TextAlignmentOptions alignment,
        Color color,
        TMP_FontAsset font,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 size,
        Vector2 position,
        bool title = false)
    {
        GameObject textObject = CreateRect(name, parent, anchorMin, anchorMax, size, position);
        TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
        text.text = value;
        text.fontSize = fontSize;
        text.fontStyle = title ? FontStyles.Bold : FontStyles.Bold;
        text.color = color;
        text.alignment = alignment;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.overflowMode = TextOverflowModes.Ellipsis;
        text.raycastTarget = false;
        if (font != null)
        {
            text.font = font;
        }

        if (title)
        {
            text.enableVertexGradient = true;
            text.colorGradient = new VertexGradient(
                new Color32(0xFA, 0xF7, 0xF0, 0xFF),
                new Color32(0xF4, 0xEF, 0xE6, 0xFF),
                new Color32(0xDC, 0xD2, 0xC2, 0xFF),
                new Color32(0xE9, 0xE1, 0xD5, 0xFF));
            textObject.AddComponent<Outline>().effectColor = new Color32(0x14, 0x14, 0x18, 0xFF);
            Shadow shadow = textObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0.01f, 0.012f, 0.018f, 0.8f);
            shadow.effectDistance = new Vector2(1f, -2f);
        }

        return text;
    }

    private static GameObject CreateRect(
        string name,
        Transform parent,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 size,
        Vector2 position)
    {
        GameObject gameObject = new GameObject(name, typeof(RectTransform));
        RectTransform rect = gameObject.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        rect.localScale = Vector3.one;
        return gameObject;
    }

    private static TMP_FontAsset FindEnglishFont()
    {
        TMP_FontAsset liberationSans = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(EnglishFontAssetPath);
        if (liberationSans != null)
        {
            return liberationSans;
        }

        string[] guids = AssetDatabase.FindAssets("t:TMP_FontAsset");
        if (guids.Length > 0)
        {
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                if (path.IndexOf("LiberationSans SDF", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
                }
            }

            return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(guids[0]));
        }

        string[] settingsGuids = AssetDatabase.FindAssets("t:TMP_Settings");
        if (settingsGuids.Length > 0)
        {
            TMP_Settings settings = AssetDatabase.LoadAssetAtPath<TMP_Settings>(
                AssetDatabase.GUIDToAssetPath(settingsGuids[0]));
            if (settings != null)
            {
                SerializedObject serializedSettings = new SerializedObject(settings);
                SerializedProperty defaultFont = serializedSettings.FindProperty("m_defaultFontAsset");
                if (defaultFont != null)
                {
                    return defaultFont.objectReferenceValue as TMP_FontAsset;
                }
            }
        }

        return null;
    }

    private static Sprite GetMatteSprite()
    {
        return AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
    }

    private static void ConfigureBuildSettings()
    {
        List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>
        {
            new EditorBuildSettingsScene(MainMenuPath, true),
            new EditorBuildSettingsScene(GameplayPath, true)
        };

        EditorBuildSettingsScene[] currentScenes = EditorBuildSettings.scenes;
        for (int i = 0; i < currentScenes.Length; i++)
        {
            string path = currentScenes[i].path;
            if (path != MainMenuPath && path != GameplayPath)
            {
                scenes.Add(currentScenes[i]);
            }
        }

        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
