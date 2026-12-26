using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum MainMenuLanguage
{
    English,
    Khmer
}

[Serializable]
public sealed class MainMenuLocalizedLabel
{
    public TMP_Text text;
    [TextArea] public string english;
    [TextArea] public string khmer;
}

public sealed class MainMenuLocalization : MonoBehaviour
{
    private const string LanguagePreferenceKey = "RollingBall.MainMenu.Language";
    private const float KhmerButtonSpritePixelsPerUnit = 3f;
    private const float KhmerLabelSpritePixelsPerUnit = 4f;
    private const string KhmerButtonResourcesPath = "KhmerMenu/Buttons/";
    private const string KhmerLabelResourcesPath = "KhmerMenu/Labels/";

    [SerializeField] private TMP_FontAsset englishFont;
    [SerializeField] private TMP_FontAsset khmerFont;
    [SerializeField] private List<MainMenuLocalizedLabel> labels = new List<MainMenuLocalizedLabel>();
    [SerializeField] private TMP_Text languageToggleLabel;
    [SerializeField] private Image languageToggleBackground;
    [SerializeField] private Outline languageToggleOutline;

    private MainMenuLanguage currentLanguage;
    private readonly Dictionary<string, Sprite> generatedSprites = new Dictionary<string, Sprite>();
    private readonly Dictionary<TMP_Text, Image> khmerLabelImages = new Dictionary<TMP_Text, Image>();
    private readonly Dictionary<Button, ButtonVisualState> originalButtonVisuals =
        new Dictionary<Button, ButtonVisualState>();

    public MainMenuLanguage CurrentLanguage => currentLanguage;

    private sealed class ButtonVisualState
    {
        public Sprite sprite;
        public Image.Type imageType;
        public Color imageColor;
        public ColorBlock colors;
        public Outline outline;
        public bool outlineEnabled;
    }

    public void Configure(
        TMP_FontAsset english,
        TMP_FontAsset khmer,
        List<MainMenuLocalizedLabel> localizedLabels,
        TMP_Text toggleLabel,
        Image toggleBackground,
        Outline toggleOutline)
    {
        englishFont = english;
        khmerFont = khmer;
        labels = localizedLabels ?? new List<MainMenuLocalizedLabel>();
        languageToggleLabel = toggleLabel;
        languageToggleBackground = toggleBackground;
        languageToggleOutline = toggleOutline;
    }

    private void Start()
    {
        currentLanguage = (MainMenuLanguage)PlayerPrefs.GetInt(
            LanguagePreferenceKey,
            (int)MainMenuLanguage.English);

        if (!Enum.IsDefined(typeof(MainMenuLanguage), currentLanguage))
        {
            currentLanguage = MainMenuLanguage.English;
        }

        ApplyLanguage();
    }

    public void ToggleLanguage()
    {
        SetLanguage(currentLanguage == MainMenuLanguage.English
            ? MainMenuLanguage.Khmer
            : MainMenuLanguage.English);
    }

    public void SetLanguage(MainMenuLanguage language)
    {
        if (!Enum.IsDefined(typeof(MainMenuLanguage), language))
        {
            throw new ArgumentOutOfRangeException(nameof(language), language, "Unsupported menu language.");
        }

        currentLanguage = language;
        PlayerPrefs.SetInt(LanguagePreferenceKey, (int)language);
        PlayerPrefs.Save();
        ApplyLanguage();
    }

    private void ApplyLanguage()
    {
        bool isKhmer = currentLanguage == MainMenuLanguage.Khmer;
        TMP_FontAsset activeFont = isKhmer ? khmerFont : englishFont;

        for (int i = 0; i < labels.Count; i++)
        {
            MainMenuLocalizedLabel localizedLabel = labels[i];
            if (localizedLabel == null || localizedLabel.text == null)
            {
                continue;
            }

            TMP_Text text = localizedLabel.text;
            if (isKhmer)
            {
                text.text = localizedLabel.khmer;
                if (activeFont != null)
                {
                    text.font = activeFont;
                }

                if (TryApplyKhmerButton(text))
                {
                    continue;
                }

                if (TryApplyKhmerLabel(text, localizedLabel.english))
                {
                    continue;
                }

                text.enabled = true;
                if (activeFont != null)
                {
                    text.font = activeFont;
                }

                Debug.LogError(
                    "No shaped Khmer sprite is configured for Main Menu label '" +
                    text.gameObject.name + "'.",
                    text);
            }
            else
            {
                RestoreButtonVisual(text);
                SetKhmerLabelImageEnabled(text, false);
                text.enabled = true;
                text.text = localizedLabel.english;
                if (activeFont != null)
                {
                    text.font = activeFont;
                }
            }
        }

        bool languageToggleUsesSprite = false;
        if (languageToggleLabel != null)
        {
            if (isKhmer)
            {
                languageToggleLabel.text = "ភាសាខ្មែរ";
                if (activeFont != null)
                {
                    languageToggleLabel.font = activeFont;
                }

                languageToggleUsesSprite = TryApplyKhmerButton(languageToggleLabel);
                if (!languageToggleUsesSprite)
                {
                    languageToggleUsesSprite = TryApplyKhmerLabel(languageToggleLabel, null);
                }

                if (!languageToggleUsesSprite)
                {
                    languageToggleLabel.enabled = true;
                    if (activeFont != null)
                    {
                        languageToggleLabel.font = activeFont;
                    }

                    Debug.LogError("No shaped Khmer sprite is configured for the language toggle.", this);
                }
            }
            else
            {
                RestoreButtonVisual(languageToggleLabel);
                SetKhmerLabelImageEnabled(languageToggleLabel, false);
                languageToggleLabel.enabled = true;
                languageToggleLabel.text = "EN";
                if (activeFont != null)
                {
                    languageToggleLabel.font = activeFont;
                }
            }
        }

        if (languageToggleBackground != null)
        {
            languageToggleBackground.color = isKhmer && languageToggleUsesSprite
                ? Color.white
                : isKhmer
                    ? new Color(0.16f, 0.17f, 0.20f, 0.98f)
                    : new Color(0.11f, 0.12f, 0.14f, 0.98f);
        }

        if (languageToggleOutline != null)
        {
            languageToggleOutline.effectColor = isKhmer
                ? new Color(0.85f, 0.78f, 0.66f, 1f)
                : new Color(0.76f, 0.60f, 0.39f, 1f);
        }

        if (isKhmer && khmerFont == null)
        {
            Debug.LogWarning(
                "Khmer menu is selected, but MainMenuLocalization.khmerFont is empty. " +
                "Import or generate a Khmer TMP_FontAsset and assign it in the Inspector.",
                this);
        }
    }

    private bool TryApplyKhmerButton(TMP_Text text)
    {
        Button button = text.GetComponentInParent<Button>(true);
        string resourceName = GetKhmerButtonResourceName(button);
        if (button == null || string.IsNullOrEmpty(resourceName))
        {
            return false;
        }

        Image image = button.targetGraphic as Image;
        if (image == null)
        {
            return false;
        }

        if (!originalButtonVisuals.TryGetValue(button, out ButtonVisualState original))
        {
            Outline outline = button.GetComponent<Outline>();
            original = new ButtonVisualState
            {
                sprite = image.sprite,
                imageType = image.type,
                imageColor = image.color,
                colors = button.colors,
                outline = outline,
                outlineEnabled = outline != null && outline.enabled
            };
            originalButtonVisuals.Add(button, original);
        }

        Sprite sprite = LoadSprite(
            KhmerButtonResourcesPath + resourceName,
            KhmerButtonSpritePixelsPerUnit);
        if (sprite == null)
        {
            Debug.LogError(
                "Missing shaped Khmer button sprite at Resources/" +
                KhmerButtonResourcesPath + resourceName + ".png",
                button);
            return false;
        }

        image.sprite = sprite;
        image.type = Image.Type.Simple;
        image.color = Color.white;
        if (original.outline != null)
        {
            original.outline.enabled = false;
        }

        ColorBlock colors = original.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1f, 0.97f, 0.92f, 1f);
        colors.pressedColor = new Color(0.90f, 0.88f, 0.84f, 1f);
        colors.selectedColor = colors.highlightedColor;
        colors.disabledColor = new Color(1f, 1f, 1f, 0.55f);
        button.colors = colors;

        SetKhmerLabelImageEnabled(text, false);
        text.enabled = false;
        return true;
    }

    private void RestoreButtonVisual(TMP_Text text)
    {
        Button button = text.GetComponentInParent<Button>(true);
        if (button == null || !originalButtonVisuals.TryGetValue(button, out ButtonVisualState original))
        {
            return;
        }

        Image image = button.targetGraphic as Image;
        if (image != null)
        {
            image.sprite = original.sprite;
            image.type = original.imageType;
            image.color = original.imageColor;
        }

        button.colors = original.colors;
        if (original.outline != null)
        {
            original.outline.enabled = original.outlineEnabled;
        }
    }

    private bool TryApplyKhmerLabel(TMP_Text text, string englishLabel)
    {
        string resourceName = GetKhmerLabelResourceName(text, englishLabel);
        if (string.IsNullOrEmpty(resourceName))
        {
            return false;
        }

        Sprite sprite = LoadSprite(
            KhmerLabelResourcesPath + resourceName,
            KhmerLabelSpritePixelsPerUnit);
        if (sprite == null)
        {
            Debug.LogError(
                "Missing shaped Khmer label sprite at Resources/" +
                KhmerLabelResourcesPath + resourceName + ".png",
                text);
            return false;
        }

        Image image = GetKhmerLabelImage(text);
        image.sprite = sprite;
        image.color = Color.white;
        image.preserveAspect = false;
        image.raycastTarget = false;
        image.enabled = true;

        RectTransform rect = image.rectTransform;
        Vector2 nativeSize = sprite.rect.size / KhmerLabelSpritePixelsPerUnit;
        if (IsLeftAligned(text.alignment))
        {
            rect.anchorMin = new Vector2(0f, 0.5f);
            rect.anchorMax = new Vector2(0f, 0.5f);
            rect.pivot = new Vector2(0f, 0.5f);
            rect.anchoredPosition = new Vector2(text.margin.x, 0f);
        }
        else
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
        }

        rect.sizeDelta = nativeSize;
        text.enabled = false;
        return true;
    }

    private void SetKhmerLabelImageEnabled(TMP_Text text, bool enabled)
    {
        if (text == null)
        {
            return;
        }

        Image image;
        if (khmerLabelImages.TryGetValue(text, out image))
        {
            image.enabled = enabled;
        }
    }

    private Image GetKhmerLabelImage(TMP_Text text)
    {
        if (khmerLabelImages.TryGetValue(text, out Image image))
        {
            return image;
        }

        Transform existing = text.transform.Find("Khmer Shaped Label");
        if (existing != null)
        {
            image = existing.GetComponent<Image>();
        }

        if (image == null)
        {
            GameObject imageObject = new GameObject(
                "Khmer Shaped Label",
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(Image));
            imageObject.transform.SetParent(text.transform, false);
            image = imageObject.GetComponent<Image>();
            imageObject.transform.SetAsLastSibling();
        }

        khmerLabelImages.Add(text, image);
        return image;
    }

    private Sprite LoadSprite(string resourcePath, float pixelsPerUnit)
    {
        if (generatedSprites.TryGetValue(resourcePath, out Sprite cachedSprite))
        {
            return cachedSprite;
        }

        Texture2D texture = Resources.Load<Texture2D>(resourcePath);
        if (texture == null)
        {
            return null;
        }

        Sprite sprite = Sprite.Create(
            texture,
            new Rect(0f, 0f, texture.width, texture.height),
            new Vector2(0.5f, 0.5f),
            pixelsPerUnit);
        generatedSprites.Add(resourcePath, sprite);
        return sprite;
    }

    private static string GetKhmerButtonResourceName(Button button)
    {
        if (button == null)
        {
            return null;
        }

        switch (button.gameObject.name)
        {
            case "Play Button":
                return "PlayButton";
            case "Settings Button":
                return "SettingsButton";
            case "Quit Button":
                return "QuitButton";
            case "Settings Close Button":
                return "CloseButton";
            case "Language Toggle":
                return "LanguageToggle";
            default:
                return null;
        }
    }

    private static string GetKhmerLabelResourceName(TMP_Text text, string englishLabel)
    {
        switch (text.text)
        {
            case "\u1785\u17B6\u1794\u17CB\u1795\u17D2\u178A\u17BE\u1798":
                return "PlayButtonLabel";
            case "\u1780\u17B6\u179A\u1780\u17C6\u178E\u178F\u17CB":
                if (text.gameObject.name == "Label")
                {
                    return "SettingsButtonLabel";
                }
                break;
            case "\u1785\u17B6\u1780\u1785\u17C1\u1789":
                return "QuitButtonLabel";
            case "\u1794\u17B7\u1791":
                return "CloseButtonLabel";
        }

        if (text.gameObject.name == "Label")
        {
            switch (englishLabel)
            {
                case "PLAY":
                    return "PlayButtonLabel";
                case "SETTINGS":
                    return "SettingsButtonLabel";
                case "QUIT":
                    return "QuitButtonLabel";
                case "CLOSE":
                    return "CloseButtonLabel";
            }
        }

        switch (text.gameObject.name)
        {
            case "Language Label":
                return "LanguageToggleLabel";
            case "Loading Label":
                return "Loading";
            case "Settings Title":
                return "SettingsTitle";
            case "Master Volume Label":
                return "MasterVolume";
            case "Music Volume Label":
                return "Music";
            case "SFX Volume Label":
                return "Sfx";
            case "Fullscreen Label":
                return "Fullscreen";
            default:
                return null;
        }
    }

    private static bool IsLeftAligned(TextAlignmentOptions alignment)
    {
        return alignment == TextAlignmentOptions.TopLeft ||
            alignment == TextAlignmentOptions.MidlineLeft ||
            alignment == TextAlignmentOptions.BottomLeft;
    }

    private void OnDestroy()
    {
        foreach (KeyValuePair<string, Sprite> sprite in generatedSprites)
        {
            if (sprite.Value != null)
            {
                Destroy(sprite.Value);
            }
        }
    }
}
