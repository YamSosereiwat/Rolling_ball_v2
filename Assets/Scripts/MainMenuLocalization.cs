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

public enum GameUiText
{
    Pause,
    Paused,
    Resume,
    MainMenu,
    Replay,
    GameWin,
    GameLose,
    Lives,
    Timer,
    CompletionTime,
    TimeSurvived,
    LostInSeconds,
    SurvivedForSeconds,
    WonInSeconds
}

public enum MainMenuFontRole
{
    Title,
    SubtitleStat,
    HudStat,
    Button
}

[Serializable]
public sealed class MainMenuLocalizedLabel
{
    public TMP_Text text;
    [TextArea] public string english;
    [TextArea] public string khmer;
    public string khmerSpriteName;
}

public sealed class MainMenuLocalization : MonoBehaviour
{
    private const string LanguagePreferenceKey = "RollingBall.MainMenu.Language";
    private const MainMenuLanguage DefaultLanguage = MainMenuLanguage.English;
    private const string KhmerLabelResourcePath = "KhmerMenu/GameUiLabels/";
    private const string KhmerSpriteVisualName = "Khmer Sprite Visual";
    private static readonly Dictionary<string, Rect> KhmerSpriteContentBounds =
        new Dictionary<string, Rect>(StringComparer.Ordinal)
        {
            { "Play", new Rect(20f / 356f, 45f / 205f, 319f / 356f, 142f / 205f) },
            { "Resume", new Rect(20f / 161f, 18f / 122f, 114f / 161f, 86f / 122f) },
            { "MainMenu", new Rect(22f / 413f, 12f / 161f, 368f / 413f, 131f / 161f) },
            { "Replay", new Rect(22f / 523f, 12f / 165f, 475f / 523f, 135f / 165f) },
            { "Pause", new Rect(22f / 189f, 18f / 131f, 139f / 189f, 95f / 131f) },
            { "Paused", new Rect(22f / 338f, 18f / 131f, 288f / 338f, 95f / 131f) },
            { "GameWin", new Rect(23f / 479f, 12f / 129f, 433f / 479f, 99f / 129f) },
            { "GameLose", new Rect(23f / 502f, 12f / 153f, 453f / 502f, 123f / 153f) }
        };
    public const float UiScaleFactor = 1.5f;
    private const float GameplayTitleFontSize = 39f;
    private const float SubtitleStatFontSize = 33f;
    private const float HudStatFontSize = 31.5f;
    private const float GameplayButtonFontSize = 27f;
    [SerializeField] private TMP_FontAsset englishFont;
    [SerializeField] private TMP_FontAsset khmerFont;
    [SerializeField] private List<MainMenuLocalizedLabel> labels = new List<MainMenuLocalizedLabel>();
    [SerializeField] private TMP_Text languageToggleLabel;
    [SerializeField] private Image languageToggleBackground;
    [SerializeField] private Outline languageToggleOutline;

    private MainMenuLanguage currentLanguage;
    private static MainMenuLanguage activeLanguage;
    private static bool hasActiveLanguage;
    private static TMP_FontAsset cachedEnglishFont;
    private static TMP_FontAsset cachedKhmerFont;
    private static Material cachedEnglishMaterial;
    private static Material cachedKhmerMaterial;
    private static readonly Dictionary<string, Sprite> cachedKhmerSprites =
        new Dictionary<string, Sprite>(StringComparer.Ordinal);
    public MainMenuLanguage CurrentLanguage => currentLanguage;
    public static TMP_FontAsset KhmerFontAsset => ResolveFontAsset(MainMenuLanguage.Khmer);
    public static Material KhmerFontMaterial => cachedKhmerMaterial;
    public static MainMenuLanguage ActiveLanguage
    {
        get
        {
            if (!hasActiveLanguage)
            {
                activeLanguage = DefaultLanguage;
                hasActiveLanguage = true;
                PlayerPrefs.SetInt(LanguagePreferenceKey, (int)DefaultLanguage);
                PlayerPrefs.Save();
            }

            return activeLanguage;
        }
    }

    public static event Action<MainMenuLanguage> LanguageChanged;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void InitializeDefaultLanguage()
    {
        activeLanguage = DefaultLanguage;
        hasActiveLanguage = true;
        PlayerPrefs.SetInt(LanguagePreferenceKey, (int)DefaultLanguage);
        PlayerPrefs.Save();
    }

    public static float ScaleUi(float value)
    {
        return value * UiScaleFactor;
    }

    public static string GetGameUiText(GameUiText text, MainMenuLanguage language)
    {
        if (language == MainMenuLanguage.Khmer)
        {
            switch (text)
            {
                case GameUiText.Pause:
                    return "ផ្អាក";
                case GameUiText.Paused:
                    return "បានផ្អាក";
                case GameUiText.Resume:
                    return "បន្ត";
                case GameUiText.MainMenu:
                    return "ម៉ឺនុយដើម";
                case GameUiText.Replay:
                    return "លេងម្តងទៀត";
                case GameUiText.GameWin:
                    return "អ្នកបានឈ្នះ";
                case GameUiText.GameLose:
                    return "អ្នកបានចាញ់";
                case GameUiText.Lives:
                    return "ជីវិត";
                case GameUiText.Timer:
                    return "ពេលវេលា";
                case GameUiText.CompletionTime:
                    return "រយៈពេលបញ្ចប់";
                case GameUiText.TimeSurvived:
                    return "រយៈពេលរស់រាន";
                case GameUiText.LostInSeconds:
                    return "អ្នកបានចាញ់ក្នុងរយៈពេល {0} វិនាទី";
                case GameUiText.SurvivedForSeconds:
                    return "អ្នកបានរស់រានអស់រយៈពេល {0} វិនាទី";
                case GameUiText.WonInSeconds:
                    return "អ្នកបានឈ្នះក្នុងរយៈពេល {0} វិនាទី";
                default:
                    throw new ArgumentOutOfRangeException(nameof(text), text, "Unsupported game UI text.");
            }
        }

        if (language == MainMenuLanguage.English)
        {
            switch (text)
            {
                case GameUiText.Pause:
                    return "Pause";
                case GameUiText.Paused:
                    return "PAUSED";
                case GameUiText.Resume:
                    return "RESUME";
                case GameUiText.MainMenu:
                    return "MAIN MENU";
                case GameUiText.Replay:
                    return "REPLAY";
                case GameUiText.GameWin:
                    return "YOU WIN!";
                case GameUiText.GameLose:
                    return "GAME OVER";
                case GameUiText.Lives:
                    return "Lives";
                case GameUiText.Timer:
                    return "Time";
                case GameUiText.CompletionTime:
                    return "Completion Time";
                case GameUiText.TimeSurvived:
                    return "Time Survived";
                case GameUiText.LostInSeconds:
                    return "You lost in {0} seconds";
                case GameUiText.SurvivedForSeconds:
                    return "You survived for {0} seconds";
                case GameUiText.WonInSeconds:
                    return "You won in {0} seconds";
                default:
                    throw new ArgumentOutOfRangeException(nameof(text), text, "Unsupported game UI text.");
            }
        }

        throw new ArgumentOutOfRangeException(nameof(language), language, "Unsupported game UI language.");
    }

    public static bool TryGetKhmerSpriteName(GameUiText text, out string spriteName)
    {
        switch (text)
        {
            case GameUiText.Pause:
                spriteName = "Pause";
                return true;
            case GameUiText.Paused:
                spriteName = "Paused";
                return true;
            case GameUiText.Resume:
                spriteName = "Resume";
                return true;
            case GameUiText.MainMenu:
                spriteName = "MainMenu";
                return true;
            case GameUiText.Replay:
                spriteName = "Replay";
                return true;
            case GameUiText.GameWin:
                spriteName = "GameWin";
                return true;
            case GameUiText.GameLose:
                spriteName = "GameLose";
                return true;
            case GameUiText.Lives:
                spriteName = "Lives";
                return true;
            case GameUiText.Timer:
                spriteName = "Timer";
                return true;
            case GameUiText.CompletionTime:
                spriteName = "CompletionTime";
                return true;
            case GameUiText.TimeSurvived:
                spriteName = "TimeSurvived";
                return true;
            default:
                spriteName = null;
                return false;
        }
    }

    public static bool TryGetKhmerTemplateSpriteNames(
        GameUiText text,
        out string prefixSpriteName,
        out string suffixSpriteName)
    {
        switch (text)
        {
            case GameUiText.LostInSeconds:
                prefixSpriteName = "LostInSecondsPrefix";
                suffixSpriteName = "LostInSecondsSuffix";
                return true;
            case GameUiText.SurvivedForSeconds:
                prefixSpriteName = "SurvivedForSecondsPrefix";
                suffixSpriteName = "SurvivedForSecondsSuffix";
                return true;
            case GameUiText.WonInSeconds:
                prefixSpriteName = "WonInSecondsPrefix";
                suffixSpriteName = "WonInSecondsSuffix";
                return true;
            default:
                prefixSpriteName = null;
                suffixSpriteName = null;
                return false;
        }
    }

    public static Sprite LoadKhmerSprite(string spriteName)
    {
        if (string.IsNullOrWhiteSpace(spriteName))
        {
            throw new ArgumentException("A Khmer sprite resource name is required.", nameof(spriteName));
        }

        if (cachedKhmerSprites.TryGetValue(spriteName, out Sprite cachedSprite))
        {
            return cachedSprite;
        }

        string resourcePath = KhmerLabelResourcePath + spriteName;
        Texture2D texture = Resources.Load<Texture2D>(resourcePath);
        if (texture == null)
        {
            Debug.LogError("Missing pre-shaped Khmer UI texture at Resources/" + resourcePath + ".png.");
            return null;
        }

        Rect spriteRect = new Rect(0f, 0f, texture.width, texture.height);
        if (KhmerSpriteContentBounds.TryGetValue(spriteName, out Rect normalizedBounds))
        {
            spriteRect = new Rect(
                normalizedBounds.x * texture.width,
                normalizedBounds.y * texture.height,
                normalizedBounds.width * texture.width,
                normalizedBounds.height * texture.height);
        }

        Sprite sprite = Sprite.Create(
            texture,
            spriteRect,
            new Vector2(0.5f, 0.5f),
            100f);
        sprite.name = spriteName + " Khmer Sprite";
        cachedKhmerSprites.Add(spriteName, sprite);
        return sprite;
    }

    public static bool AssignKhmerSprite(Image image, string spriteName)
    {
        if (image == null)
        {
            throw new ArgumentNullException(nameof(image));
        }

        Sprite sprite = LoadKhmerSprite(spriteName);
        if (sprite == null)
        {
            image.enabled = false;
            return false;
        }

        image.sprite = sprite;
        image.color = Color.white;
        image.preserveAspect = true;
        image.raycastTarget = false;
        image.enabled = true;
        return true;
    }

    public static void ApplyLocalizedVisual(
        TMP_Text text,
        MainMenuLanguage language,
        string khmerSpriteName)
    {
        ApplyLocalizedVisual(text, language, khmerSpriteName, 1f);
    }

    public static void ApplyLocalizedVisual(
        TMP_Text text,
        MainMenuLanguage language,
        string khmerSpriteName,
        float khmerSpriteScale)
    {
        if (text == null)
        {
            throw new ArgumentNullException(nameof(text));
        }

        if (!Enum.IsDefined(typeof(MainMenuLanguage), language))
        {
            throw new ArgumentOutOfRangeException(nameof(language), language, "Unsupported UI language.");
        }

        if (float.IsNaN(khmerSpriteScale) || float.IsInfinity(khmerSpriteScale) || khmerSpriteScale <= 0f)
        {
            throw new ArgumentOutOfRangeException(
                nameof(khmerSpriteScale),
                khmerSpriteScale,
                "Khmer sprite scale must be a finite value greater than zero.");
        }

        if (language == MainMenuLanguage.Khmer && !string.IsNullOrEmpty(khmerSpriteName))
        {
            Sprite sprite = LoadKhmerSprite(khmerSpriteName);
            if (sprite != null)
            {
                Image image = GetOrCreateKhmerSpriteVisual(text, sprite);
                image.sprite = sprite;
                image.color = Color.white;
                image.preserveAspect = true;
                image.raycastTarget = false;
                image.rectTransform.localScale = Vector3.one * khmerSpriteScale;
                image.gameObject.SetActive(true);
                text.enabled = false;
                return;
            }
        }

        Transform existingVisual = text.transform.Find(KhmerSpriteVisualName);
        if (existingVisual != null)
        {
            existingVisual.gameObject.SetActive(false);
        }

        text.enabled = true;
    }

    private static Image GetOrCreateKhmerSpriteVisual(TMP_Text text, Sprite sprite)
    {
        Transform visualTransform = text.transform.Find(KhmerSpriteVisualName);
        if (visualTransform == null)
        {
            GameObject visualObject = new GameObject(
                KhmerSpriteVisualName,
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(Image));
            visualTransform = visualObject.transform;
            visualTransform.SetParent(text.transform, false);
        }

        RectTransform imageRect = (RectTransform)visualTransform;
        RectTransform textRect = text.rectTransform;
        RefreshLayoutBeforeSpriteFit(textRect);
        float labelWidth = textRect.rect.width;
        float labelHeight = textRect.rect.height;
        RectTransform parentRect = textRect.parent as RectTransform;
        if (parentRect != null)
        {
            if (labelWidth <= 0f)
            {
                labelWidth = parentRect.rect.width;
                if (labelWidth <= 0f)
                {
                    labelWidth = LayoutUtility.GetPreferredWidth(parentRect);
                }
            }

            if (labelHeight <= 0f)
            {
                labelHeight = parentRect.rect.height;
                if (labelHeight <= 0f)
                {
                    labelHeight = LayoutUtility.GetPreferredHeight(parentRect);
                }
            }
        }

        float availableWidth = labelWidth - text.margin.x - text.margin.z;
        float availableHeight = labelHeight - text.margin.y - text.margin.w;
        if (sprite.rect.width <= 0f || sprite.rect.height <= 0f)
        {
            throw new InvalidOperationException("Khmer sprite visual requires a non-empty sprite.");
        }

        if (availableWidth > 0f && availableHeight > 0f)
        {
            float spriteAspect = sprite.rect.width / sprite.rect.height;
            float boundsAspect = availableWidth / availableHeight;
            Vector2 fittedSize = boundsAspect > spriteAspect
                ? new Vector2(availableHeight * spriteAspect, availableHeight)
                : new Vector2(availableWidth, availableWidth / spriteAspect);

            imageRect.anchorMin = new Vector2(0.5f, 0.5f);
            imageRect.anchorMax = new Vector2(0.5f, 0.5f);
            imageRect.pivot = new Vector2(0.5f, 0.5f);
            imageRect.anchoredPosition = Vector2.zero;
            imageRect.sizeDelta = fittedSize;
        }
        else
        {
            imageRect.anchorMin = Vector2.zero;
            imageRect.anchorMax = Vector2.one;
            imageRect.offsetMin = new Vector2(text.margin.x, text.margin.w);
            imageRect.offsetMax = new Vector2(-text.margin.z, -text.margin.y);
        }
        imageRect.localScale = Vector3.one;

        Image image = visualTransform.GetComponent<Image>();
        if (image == null)
        {
            image = visualTransform.gameObject.AddComponent<Image>();
        }

        return image;
    }

    private static void RefreshLayoutBeforeSpriteFit(RectTransform textRect)
    {
        Canvas.ForceUpdateCanvases();

        List<RectTransform> layoutRects = new List<RectTransform>();
        for (Transform current = textRect.parent; current != null; current = current.parent)
        {
            if (current is RectTransform rectTransform &&
                current.GetComponent<LayoutGroup>() != null)
            {
                layoutRects.Add(rectTransform);
            }
        }

        for (int i = layoutRects.Count - 1; i >= 0; i--)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(layoutRects[i]);
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(textRect);
        Canvas.ForceUpdateCanvases();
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
        CacheKhmerFont();
    }

    private void Awake()
    {
        CacheKhmerFont();
    }

    private void CacheKhmerFont()
    {
        if (englishFont != null)
        {
            cachedEnglishFont = englishFont;
            cachedEnglishMaterial = englishFont.material;
        }

        khmerFont = Resources.Load<TMP_FontAsset>("KhmerOSbattambang SDF");
        cachedKhmerFont = khmerFont;
        cachedKhmerMaterial = khmerFont != null ? khmerFont.material : null;
    }

    public static void ApplyFontAppearance(TMP_Text text, MainMenuLanguage language)
    {
        if (text == null)
        {
            throw new ArgumentNullException(nameof(text));
        }

        TMP_FontAsset font = ResolveFontAsset(language);
        if (font == null)
        {
            throw new InvalidOperationException(
                "No primary TMP font asset is configured for the selected UI language: " + language + ".");
        }

        Material material = language == MainMenuLanguage.Khmer
            ? cachedKhmerMaterial
            : cachedEnglishMaterial;
        text.font = font;
        text.fontSharedMaterial = material != null ? material : font.material;
        text.fontStyle = FontStyles.Bold;
        float fixedFontSize = text.fontSize;
        text.enableAutoSizing = false;
        text.fontSizeMin = fixedFontSize;
        text.fontSizeMax = fixedFontSize;
        text.isRightToLeftText = false;
        text.characterSpacing = 0f;
        text.lineSpacing = 0f;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.overflowMode = TextOverflowModes.Overflow;
        text.richText = false;
    }

    public static void ApplyGameFontRole(
        TMP_Text text,
        MainMenuLanguage language,
        MainMenuFontRole role)
    {
        ApplyFontAppearance(text, language);

        float fontSize;
        switch (role)
        {
            case MainMenuFontRole.Title:
                fontSize = GameplayTitleFontSize;
                break;
            case MainMenuFontRole.SubtitleStat:
                fontSize = SubtitleStatFontSize;
                break;
            case MainMenuFontRole.HudStat:
                fontSize = HudStatFontSize;
                break;
            case MainMenuFontRole.Button:
                fontSize = GameplayButtonFontSize;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(role), role, "Unsupported game font role.");
        }

        text.enableAutoSizing = false;
        text.fontSize = fontSize;
        text.fontSizeMin = fontSize;
        text.fontSizeMax = fontSize;
    }

    private static TMP_FontAsset ResolveFontAsset(MainMenuLanguage language)
    {
        if (language == MainMenuLanguage.Khmer)
        {
            if (cachedKhmerFont == null)
            {
                cachedKhmerFont = Resources.Load<TMP_FontAsset>("KhmerOSbattambang SDF");
                cachedKhmerMaterial = cachedKhmerFont != null
                    ? cachedKhmerFont.material
                    : null;
            }

            return cachedKhmerFont;
        }

        if (language == MainMenuLanguage.English)
        {
            return cachedEnglishFont != null ? cachedEnglishFont : TMP_Settings.defaultFontAsset;
        }

        throw new ArgumentOutOfRangeException(nameof(language), language, "Unsupported menu language.");
    }

    private void Start()
    {
        currentLanguage = ActiveLanguage;
        ApplyLanguage();
        LanguageChanged?.Invoke(currentLanguage);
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
        activeLanguage = language;
        hasActiveLanguage = true;
        PlayerPrefs.SetInt(LanguagePreferenceKey, (int)language);
        PlayerPrefs.Save();
        ApplyLanguage();
        LanguageChanged?.Invoke(language);
    }

    private void ApplyLanguage()
    {
        bool isKhmer = currentLanguage == MainMenuLanguage.Khmer;

        for (int i = 0; i < labels.Count; i++)
        {
            MainMenuLocalizedLabel localizedLabel = labels[i];
            if (localizedLabel == null || localizedLabel.text == null)
            {
                continue;
            }

            TMP_Text text = localizedLabel.text;
            ApplyFontAppearance(text, currentLanguage);
            text.text = isKhmer ? localizedLabel.khmer : localizedLabel.english;
            ApplyLocalizedVisual(
                text,
                currentLanguage,
                isKhmer ? localizedLabel.khmerSpriteName : null);
        }

        if (languageToggleLabel != null)
        {
            ApplyFontAppearance(languageToggleLabel, currentLanguage);
            languageToggleLabel.text = isKhmer ? "ភាសាខ្មែរ" : "EN";
            ApplyLocalizedVisual(
                languageToggleLabel,
                currentLanguage,
                isKhmer ? "Khmer" : null);
        }

        if (languageToggleBackground != null)
        {
            languageToggleBackground.color = isKhmer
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

}
