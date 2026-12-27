using System;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class GameUiOverlay : MonoBehaviour
{
    private const float KhmerHudLabelSpriteScale = 0.8f;
    private const float GameplayPanelContentWidth = 472f;

    private sealed class DetailLine
    {
        public TMP_Text Text;
        public GameObject KhmerSegments;
        public Image PrefixImage;
        public TMP_Text KhmerValue;
        public Image SuffixImage;
    }

    private static readonly Color PanelColor = new Color32(0x1B, 0x1C, 0x22, 0xF2);
    private static readonly Color ButtonColor = new Color32(0x2A, 0x2C, 0x34, 0xFF);
    private static readonly Color BorderColor = new Color32(0x5A, 0x5E, 0x6A, 0xFF);
    private readonly Dictionary<TMP_Text, MainMenuFontRole> localizedTexts =
        new Dictionary<TMP_Text, MainMenuFontRole>();
    private readonly Dictionary<TMP_Text, GameUiText> localizedTextKeys =
        new Dictionary<TMP_Text, GameUiText>();
    private GameManager gameManager;
    private MainMenuLanguage currentLanguage;
    private GameObject hudRoot;
    private GameObject pauseButtonObject;
    private GameObject pausePanel;
    private GameObject resultPanel;
    private TMP_Text livesLabel;
    private TMP_Text livesValue;
    private TMP_Text elapsedLabel;
    private TMP_Text elapsedValue;
    private DetailLine pauseDetail;
    private TMP_Text resultHeading;
    private DetailLine resultDetail;
    private int lastDisplayedSecond = -1;
    private int lastDisplayedLives = -1;
    private GameState lastDisplayedState = (GameState)(-1);

    private void OnEnable()
    {
        MainMenuLocalization.LanguageChanged += OnLanguageChanged;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        MainMenuLocalization.LanguageChanged -= OnLanguageChanged;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void Initialize(GameManager manager)
    {
        gameManager = manager;
        currentLanguage = MainMenuLocalization.ActiveLanguage;
        BuildUi();
        Canvas.ForceUpdateCanvases();
        EnsureEventSystem();
        OnLanguageChanged(currentLanguage);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        EnsureEventSystem();
    }

    private void EnsureEventSystem()
    {
        if (EventSystem.current != null)
        {
            return;
        }

        GameObject eventSystemObject = new GameObject("Gameplay EventSystem");
        eventSystemObject.AddComponent<EventSystem>();
        eventSystemObject.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
    }

    private void BuildUi()
    {
        GameObject canvasObject = new GameObject(
            "Gameplay UI Canvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform, false);
        Canvas uiCanvas = canvasObject.GetComponent<Canvas>();
        uiCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        uiCanvas.sortingOrder = 10;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        BuildHud(canvasObject.transform);
        BuildPauseButton(canvasObject.transform);
        pausePanel = BuildPanel(canvasObject.transform, "Pause Panel", 520f, 420f);
        BuildPausePanelContents(pausePanel.transform);
        resultPanel = BuildPanel(canvasObject.transform, "Result Panel", 520f, 420f);
        BuildResultPanelContents(resultPanel.transform);

        hudRoot.SetActive(false);
        pauseButtonObject.SetActive(false);
        pausePanel.SetActive(false);
        resultPanel.SetActive(false);
    }

    private void BuildHud(Transform parent)
    {
        hudRoot = CreateRect("Gameplay HUD", parent);
        RectTransform rect = hudRoot.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = ScaleUi(new Vector2(24f, -24f));
        rect.sizeDelta = ScaleUi(new Vector2(500f, 114f));

        VerticalLayoutGroup layout = hudRoot.AddComponent<VerticalLayoutGroup>();
        layout.childAlignment = TextAnchor.UpperLeft;
        layout.spacing = ScaleUi(6f);
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        livesLabel = CreateHudRow(hudRoot.transform, GameUiText.Lives, out livesValue);
        elapsedLabel = CreateHudRow(hudRoot.transform, GameUiText.Timer, out elapsedValue);
    }

    private TMP_Text CreateHudRow(Transform parent, GameUiText labelKey, out TMP_Text valueText)
    {
        GameObject row = CreateRect(labelKey + " HUD Row", parent);
        LayoutElement rowLayout = row.AddComponent<LayoutElement>();
        rowLayout.preferredWidth = ScaleUi(500f);
        rowLayout.preferredHeight = ScaleUi(54f);

        HorizontalLayoutGroup layout = row.AddComponent<HorizontalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleLeft;
        layout.spacing = ScaleUi(12f);
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        TMP_Text label = CreateText(
            "Label",
            row.transform,
            MainMenuLocalization.GetGameUiText(labelKey, currentLanguage),
            MainMenuFontRole.HudStat,
            TextAlignmentOptions.MidlineLeft);
        LayoutElement labelLayout = label.gameObject.AddComponent<LayoutElement>();
        labelLayout.preferredWidth = ScaleUi(240f);
        labelLayout.preferredHeight = ScaleUi(51f);
        RegisterLocalizedText(label, labelKey);

        valueText = CreateText(
            "Value",
            row.transform,
            string.Empty,
            MainMenuFontRole.HudStat,
            TextAlignmentOptions.MidlineLeft);
        LayoutElement valueLayout = valueText.gameObject.AddComponent<LayoutElement>();
        valueLayout.preferredWidth = ScaleUi(200f);
        valueLayout.preferredHeight = ScaleUi(51f);
        return label;
    }

    private void BuildPauseButton(Transform parent)
    {
        Button button = CreateButton(
            "Pause Button",
            parent,
            "||",
            MainMenuFontRole.Button,
            PauseGame);
        pauseButtonObject = button.gameObject;
        RectTransform rect = pauseButtonObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(1f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(1f, 1f);
        rect.anchoredPosition = ScaleUi(new Vector2(-24f, -24f));
        rect.sizeDelta = ScaleUi(new Vector2(56f, 56f));
    }

    private GameObject BuildPanel(Transform parent, string name, float width, float height)
    {
        GameObject panel = CreateRect(name, parent);
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(ScaleUi(width), ScaleUi(height));

        Image image = panel.AddComponent<Image>();
        image.color = PanelColor;
        Outline outline = panel.AddComponent<Outline>();
        outline.effectColor = BorderColor;
        outline.effectDistance = ScaleUi(new Vector2(2f, 2f));

        VerticalLayoutGroup layout = panel.AddComponent<VerticalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.spacing = ScaleUi(12f);
        int panelPadding = Mathf.RoundToInt(ScaleUi(24f));
        layout.padding = new RectOffset(panelPadding, panelPadding, panelPadding, panelPadding);
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        return panel;
    }

    private void BuildPausePanelContents(Transform parent)
    {
        CreatePanelText(
            parent,
            "Pause Heading",
            GameUiText.Paused,
            MainMenuFontRole.Title,
            58f);

        pauseDetail = CreateDetailLine(
            parent,
            "Pause Detail",
            GameUiText.SurvivedForSeconds,
            MainMenuFontRole.SubtitleStat);

        Transform buttons = CreateButtonColumn(parent, "Pause Actions", 126f);
        CreateButton("Resume Button", buttons, GameUiText.Resume, ResumeGame);
        CreateButton("Main Menu Button", buttons, GameUiText.MainMenu, ReturnToMainMenu);
    }

    private void BuildResultPanelContents(Transform parent)
    {
        resultHeading = CreatePanelText(
            parent,
            "Result Heading",
            GameUiText.GameWin,
            MainMenuFontRole.Title,
            58f);

        resultDetail = CreateDetailLine(
            parent,
            "Result Detail",
            GameUiText.WonInSeconds,
            MainMenuFontRole.SubtitleStat);

        Transform buttons = CreateButtonColumn(parent, "Result Actions", 126f);
        CreateButton("Replay Button", buttons, GameUiText.Replay, ReplayGame);
        CreateButton("Main Menu Button", buttons, GameUiText.MainMenu, ReturnToMainMenu);
    }

    private TMP_Text CreatePanelText(
        Transform parent,
        string objectName,
        GameUiText textKey,
        MainMenuFontRole role,
        float height)
    {
        TMP_Text text = CreateText(
            objectName,
            parent,
            MainMenuLocalization.GetGameUiText(textKey, currentLanguage),
            role,
            TextAlignmentOptions.Center);
        LayoutElement layout = text.gameObject.AddComponent<LayoutElement>();
        layout.preferredWidth = ScaleUi(GameplayPanelContentWidth);
        layout.preferredHeight = ScaleUi(height);
        layout.flexibleWidth = 1f;
        layout.flexibleHeight = 0f;
        RegisterLocalizedText(text, textKey);
        return text;
    }

    private DetailLine CreateDetailLine(
        Transform parent,
        string objectName,
        GameUiText textKey,
        MainMenuFontRole role)
    {
        GameObject line = CreateRect(objectName, parent);
        LayoutElement lineLayout = line.AddComponent<LayoutElement>();
        lineLayout.preferredHeight = ScaleUi(56f);
        lineLayout.flexibleHeight = 0f;

        TMP_Text text = CreateText(
            "Text",
            line.transform,
            MainMenuLocalization.GetGameUiText(textKey, currentLanguage),
            role,
            TextAlignmentOptions.Center);
        RegisterLocalizedText(text, textKey);
        RectTransform textRect = text.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        GameObject khmerSegments = CreateRect("Khmer Text", line.transform);
        RectTransform segmentsRect = khmerSegments.GetComponent<RectTransform>();
        segmentsRect.anchorMin = Vector2.zero;
        segmentsRect.anchorMax = Vector2.one;
        segmentsRect.offsetMin = Vector2.zero;
        segmentsRect.offsetMax = Vector2.zero;

        HorizontalLayoutGroup segmentsLayout = khmerSegments.AddComponent<HorizontalLayoutGroup>();
        segmentsLayout.childAlignment = TextAnchor.MiddleCenter;
        segmentsLayout.spacing = ScaleUi(8f);
        segmentsLayout.childControlWidth = false;
        segmentsLayout.childControlHeight = false;
        segmentsLayout.childForceExpandWidth = false;
        segmentsLayout.childForceExpandHeight = false;

        if (!MainMenuLocalization.TryGetKhmerTemplateSpriteNames(
                textKey,
                out string prefixSpriteName,
                out string suffixSpriteName))
        {
            throw new ArgumentOutOfRangeException(nameof(textKey), textKey, "No Khmer sprite template is configured.");
        }

        Image prefixImage = CreateKhmerSpritePart(
            khmerSegments.transform,
            "Prefix",
            prefixSpriteName);
        TMP_Text khmerValue = CreateText(
            "Value",
            khmerSegments.transform,
            string.Empty,
            role,
            TextAlignmentOptions.Center);
        RectTransform valueRect = khmerValue.rectTransform;
        valueRect.sizeDelta = ScaleUi(new Vector2(100f, 42f));
        LayoutElement valueLayout = khmerValue.gameObject.AddComponent<LayoutElement>();
        valueLayout.preferredWidth = ScaleUi(100f);
        valueLayout.preferredHeight = ScaleUi(42f);
        valueLayout.flexibleWidth = 0f;
        valueLayout.flexibleHeight = 0f;
        Image suffixImage = CreateKhmerSpritePart(
            khmerSegments.transform,
            "Suffix",
            suffixSpriteName);
        khmerSegments.SetActive(false);

        return new DetailLine
        {
            Text = text,
            KhmerSegments = khmerSegments,
            PrefixImage = prefixImage,
            KhmerValue = khmerValue,
            SuffixImage = suffixImage
        };
    }

    private static Image CreateKhmerSpritePart(Transform parent, string name, string spriteName)
    {
        GameObject imageObject = CreateRect(name, parent);
        Image image = imageObject.AddComponent<Image>();
        Sprite sprite = MainMenuLocalization.LoadKhmerSprite(spriteName);
        if (sprite != null)
        {
            image.sprite = sprite;
            image.color = Color.white;
            image.preserveAspect = true;
            image.raycastTarget = false;
        }

        float height = ScaleUi(30f);
        float aspect = sprite != null && sprite.rect.height > 0f
            ? sprite.rect.width / sprite.rect.height
            : 1f;
        Vector2 size = new Vector2(height * aspect, height);
        image.rectTransform.sizeDelta = size;
        LayoutElement layout = imageObject.AddComponent<LayoutElement>();
        layout.preferredWidth = size.x;
        layout.preferredHeight = size.y;
        layout.flexibleWidth = 0f;
        layout.flexibleHeight = 0f;
        return image;
    }

    private Transform CreateButtonColumn(Transform parent, string name, float height)
    {
        GameObject column = CreateRect(name, parent);
        LayoutElement columnLayout = column.AddComponent<LayoutElement>();
        columnLayout.preferredWidth = ScaleUi(GameplayPanelContentWidth);
        columnLayout.preferredHeight = ScaleUi(height);
        columnLayout.flexibleWidth = 1f;
        columnLayout.flexibleHeight = 0f;

        VerticalLayoutGroup layout = column.AddComponent<VerticalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.spacing = ScaleUi(10f);
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        return column.transform;
    }

    private Button CreateButton(
        string name,
        Transform parent,
        GameUiText textKey,
        UnityEngine.Events.UnityAction action)
    {
        Button button = CreateButton(
            name,
            parent,
            MainMenuLocalization.GetGameUiText(textKey, currentLanguage),
            MainMenuFontRole.Button,
            action);
        TMP_Text buttonText = button.GetComponentInChildren<TMP_Text>(true);
        RegisterLocalizedText(buttonText, textKey);
        return button;
    }

    private Button CreateButton(
        string name,
        Transform parent,
        string label,
        MainMenuFontRole role,
        UnityEngine.Events.UnityAction action)
    {
        GameObject buttonObject = CreateRect(name, parent);
        Image image = buttonObject.AddComponent<Image>();
        image.color = ButtonColor;
        Button button = buttonObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);

        ColorBlock colors = button.colors;
        colors.normalColor = ButtonColor;
        colors.highlightedColor = new Color32(0x3A, 0x3D, 0x47, 0xFF);
        colors.pressedColor = new Color32(0x20, 0x22, 0x28, 0xFF);
        colors.selectedColor = colors.highlightedColor;
        button.colors = colors;

        LayoutElement layout = buttonObject.AddComponent<LayoutElement>();
        layout.preferredWidth = ScaleUi(GameplayPanelContentWidth);
        layout.preferredHeight = ScaleUi(56f);
        layout.flexibleWidth = 1f;
        layout.flexibleHeight = 0f;

        TMP_Text text = CreateText(
            "Label",
            buttonObject.transform,
            label,
            role,
            TextAlignmentOptions.Center);
        RectTransform textRect = text.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = ScaleUi(new Vector2(16f, 4f));
        textRect.offsetMax = ScaleUi(new Vector2(-16f, -4f));
        return button;
    }

    private TMP_Text CreateText(
        string name,
        Transform parent,
        string value,
        MainMenuFontRole role,
        TextAlignmentOptions alignment)
    {
        GameObject textObject = new GameObject(
            name,
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);

        TMP_Text text = textObject.GetComponent<TextMeshProUGUI>();
        text.text = value;
        text.color = Color.white;
        text.alignment = alignment;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.overflowMode = TextOverflowModes.Overflow;
        text.characterSpacing = 0f;
        text.lineSpacing = 0f;
        text.richText = false;
        text.raycastTarget = false;
        ApplyFontRole(text, role, currentLanguage);
        localizedTexts.Add(text, role);
        return text;
    }

    private void ApplyFontRole(TMP_Text text, MainMenuFontRole role, MainMenuLanguage language)
    {
        MainMenuLocalization.ApplyGameFontRole(text, language, role);
    }

    private static float ScaleUi(float value)
    {
        return MainMenuLocalization.ScaleUi(value);
    }

    private static Vector2 ScaleUi(Vector2 value)
    {
        return value * MainMenuLocalization.UiScaleFactor;
    }

    private static GameObject CreateRect(string name, Transform parent)
    {
        GameObject gameObject = new GameObject(name, typeof(RectTransform));
        gameObject.transform.SetParent(parent, false);
        return gameObject;
    }

    private void OnLanguageChanged(MainMenuLanguage language)
    {
        currentLanguage = language;
        foreach (KeyValuePair<TMP_Text, MainMenuFontRole> entry in localizedTexts)
        {
            if (localizedTextKeys.TryGetValue(entry.Key, out GameUiText textKey))
            {
                entry.Key.text = MainMenuLocalization.GetGameUiText(textKey, language);
            }

            ApplyFontRole(entry.Key, entry.Value, language);
            if (localizedTextKeys.TryGetValue(entry.Key, out textKey) &&
                MainMenuLocalization.TryGetKhmerSpriteName(textKey, out string spriteName))
            {
                MainMenuLocalization.ApplyLocalizedVisual(
                    entry.Key,
                    language,
                    spriteName,
                    GetKhmerSpriteScale(textKey, entry.Value, language));
            }
            else
            {
                MainMenuLocalization.ApplyLocalizedVisual(entry.Key, language, null);
            }
        }

        if (language == MainMenuLanguage.Khmer)
        {
            ValidateTemplates();
        }
        lastDisplayedState = (GameState)(-1);
        lastDisplayedSecond = -1;
        lastDisplayedLives = -1;
        RefreshState();
    }

    private void Update()
    {
        RefreshState();
    }

    private void RefreshState()
    {
        if (gameManager == null)
        {
            return;
        }

        GameState state = gameManager.State;
        bool isResult = state == GameState.Won || state == GameState.Lost;
        int elapsedSecond = Mathf.FloorToInt(gameManager.ElapsedTime);
        if (state != lastDisplayedState || elapsedSecond != lastDisplayedSecond ||
            gameManager.LivesRemaining != lastDisplayedLives)
        {
            UpdateLocalizedContent();
            lastDisplayedState = state;
            lastDisplayedSecond = elapsedSecond;
            lastDisplayedLives = gameManager.LivesRemaining;
        }

        bool showHud = gameManager.TimerStarted || isResult;
        bool showPausePanel = state == GameState.Paused;
        bool hudActivated = showHud && !hudRoot.activeSelf;
        bool pausePanelActivated = showPausePanel && !pausePanel.activeSelf;
        bool resultPanelActivated = isResult && !resultPanel.activeSelf;

        hudRoot.SetActive(showHud);
        pauseButtonObject.SetActive(gameManager.TimerStarted && state == GameState.Running);
        pausePanel.SetActive(showPausePanel);
        resultPanel.SetActive(isResult);

        if (hudActivated || pausePanelActivated || resultPanelActivated)
        {
            Canvas.ForceUpdateCanvases();
            if (hudActivated)
            {
                RebuildLayoutTree(hudRoot);
                RefreshLocalizedVisualsUnder(hudRoot.transform);
            }

            if (pausePanelActivated)
            {
                RebuildLayoutTree(pausePanel);
                RefreshLocalizedVisualsUnder(pausePanel.transform);
            }

            if (resultPanelActivated)
            {
                RebuildLayoutTree(resultPanel);
                RefreshLocalizedVisualsUnder(resultPanel.transform);
            }
        }
    }

    private static void RebuildLayoutTree(GameObject rootObject)
    {
        RectTransform rootRect = rootObject.GetComponent<RectTransform>();
        LayoutGroup[] layoutGroups = rootObject.GetComponentsInChildren<LayoutGroup>(true);
        for (int i = layoutGroups.Length - 1; i >= 0; i--)
        {
            RectTransform groupRect = layoutGroups[i].transform as RectTransform;
            if (groupRect != null)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(groupRect);
            }
        }

        if (rootRect != null)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(rootRect);
        }

        Canvas.ForceUpdateCanvases();
    }

    private void RefreshLocalizedVisualsUnder(Transform root)
    {
        foreach (KeyValuePair<TMP_Text, MainMenuFontRole> entry in localizedTexts)
        {
            TMP_Text text = entry.Key;
            if (text == null || !text.gameObject.activeInHierarchy ||
                !text.transform.IsChildOf(root) ||
                !localizedTextKeys.TryGetValue(text, out GameUiText textKey) ||
                !MainMenuLocalization.TryGetKhmerSpriteName(textKey, out string spriteName))
            {
                continue;
            }

            MainMenuLocalization.ApplyLocalizedVisual(
                text,
                currentLanguage,
                spriteName,
                GetKhmerSpriteScale(textKey, entry.Value, currentLanguage));
        }
    }

    private void UpdateLocalizedContent()
    {
        if (gameManager == null || livesLabel == null)
        {
            return;
        }

        livesLabel.text = MainMenuLocalization.GetGameUiText(GameUiText.Lives, currentLanguage);
        livesValue.text = gameManager.LivesRemaining.ToString(CultureInfo.InvariantCulture);
        bool lost = gameManager.State == GameState.Lost;
        elapsedLabel.text = MainMenuLocalization.GetGameUiText(
            lost ? GameUiText.TimeSurvived : GameUiText.Timer,
            currentLanguage);
        RegisterLocalizedText(
            elapsedLabel,
            lost ? GameUiText.TimeSurvived : GameUiText.Timer);
        elapsedValue.text = FormatElapsedTime(gameManager.ElapsedTime);

        if (pauseDetail != null)
        {
            RefreshDetailLine(
                pauseDetail,
                GameUiText.SurvivedForSeconds,
                FormatElapsedSeconds(gameManager.ElapsedTime));
        }

        if (resultHeading != null && resultDetail != null)
        {
            bool won = gameManager.State == GameState.Won;
            GameUiText headingKey = won ? GameUiText.GameWin : GameUiText.GameLose;
            GameUiText detailKey = won ? GameUiText.WonInSeconds : GameUiText.LostInSeconds;
            resultHeading.text = MainMenuLocalization.GetGameUiText(headingKey, currentLanguage);
            RegisterLocalizedText(resultHeading, headingKey);
            RefreshDetailLine(
                resultDetail,
                detailKey,
                FormatElapsedSeconds(gameManager.ElapsedTime));
        }
    }

    private void RefreshDetailLine(DetailLine detail, GameUiText textKey, string elapsedSeconds)
    {
        detail.Text.text = string.Format(
            CultureInfo.InvariantCulture,
            MainMenuLocalization.GetGameUiText(textKey, currentLanguage),
            elapsedSeconds);
        localizedTextKeys[detail.Text] = textKey;

        string prefixSpriteName = null;
        string suffixSpriteName = null;
        bool useKhmerSprites = currentLanguage == MainMenuLanguage.Khmer &&
            MainMenuLocalization.TryGetKhmerTemplateSpriteNames(
                textKey,
                out prefixSpriteName,
                out suffixSpriteName) &&
            detail.PrefixImage.sprite != null &&
            detail.SuffixImage.sprite != null;
        detail.KhmerSegments.SetActive(useKhmerSprites);
        detail.Text.enabled = !useKhmerSprites;
        if (useKhmerSprites)
        {
            MainMenuLocalization.AssignKhmerSprite(detail.PrefixImage, prefixSpriteName);
            MainMenuLocalization.AssignKhmerSprite(detail.SuffixImage, suffixSpriteName);
            detail.KhmerValue.text = elapsedSeconds;
            ApplyFontRole(detail.KhmerValue, MainMenuFontRole.SubtitleStat, currentLanguage);
        }
    }

    private void RegisterLocalizedText(TMP_Text text, GameUiText textKey)
    {
        localizedTextKeys[text] = textKey;
        text.text = MainMenuLocalization.GetGameUiText(textKey, currentLanguage);
        if (MainMenuLocalization.TryGetKhmerSpriteName(textKey, out string spriteName))
        {
            MainMenuLocalization.ApplyLocalizedVisual(
                text,
                currentLanguage,
                spriteName,
                localizedTexts.TryGetValue(text, out MainMenuFontRole role)
                    ? GetKhmerSpriteScale(textKey, role, currentLanguage)
                    : 1f);
        }
        else
        {
            MainMenuLocalization.ApplyLocalizedVisual(text, currentLanguage, null);
        }
    }

    private static float GetKhmerSpriteScale(
        GameUiText textKey,
        MainMenuFontRole role,
        MainMenuLanguage language)
    {
        if (language == MainMenuLanguage.Khmer &&
            role == MainMenuFontRole.HudStat &&
            (textKey == GameUiText.Lives ||
                textKey == GameUiText.Timer ||
                textKey == GameUiText.TimeSurvived))
        {
            return KhmerHudLabelSpriteScale;
        }

        return 1f;
    }

    private void ValidateTemplates()
    {
        ValidateTemplate(GameUiText.LostInSeconds);
        ValidateTemplate(GameUiText.SurvivedForSeconds);
        ValidateTemplate(GameUiText.WonInSeconds);
    }

    private void ValidateTemplate(GameUiText key)
    {
        string template = MainMenuLocalization.GetGameUiText(key, currentLanguage);
        const string placeholder = "{0}";
        int firstPlaceholder = template.IndexOf(placeholder, StringComparison.Ordinal);
        if (firstPlaceholder < 0 ||
            template.IndexOf(placeholder, firstPlaceholder + placeholder.Length, StringComparison.Ordinal) >= 0)
        {
            Debug.LogError("Result template must contain exactly one {0} placeholder: " + key + ".", this);
            return;
        }

        try
        {
            string.Format(CultureInfo.InvariantCulture, template, "12");
        }
        catch (FormatException exception)
        {
            Debug.LogError("Invalid result format for " + key + ": " + exception.Message, this);
        }
    }

    private void PauseGame()
    {
        gameManager.PauseGame();
    }

    private void ResumeGame()
    {
        gameManager.ResumeGame();
    }

    private void ReplayGame()
    {
        gameManager.ReplayGame();
    }

    private void ReturnToMainMenu()
    {
        gameManager.ReturnToMainMenu();
    }

    private static string FormatElapsedTime(float elapsedTime)
    {
        int totalSeconds = Mathf.FloorToInt(elapsedTime);
        return $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
    }

    private static string FormatElapsedSeconds(float elapsedTime)
    {
        return Mathf.RoundToInt(elapsedTime).ToString(CultureInfo.InvariantCulture);
    }
}
