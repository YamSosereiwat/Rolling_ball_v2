using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public sealed class MainMenuController : MonoBehaviour
{
    [SerializeField] private string gameplaySceneName = "Map";
    [SerializeField, Min(0f)] private float fadeDuration = 0.55f;
    [SerializeField] private GameObject settingsModal;
    [SerializeField] private CanvasGroup transitionOverlay;
    [SerializeField] private TMP_Text loadingLabel;
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button languageToggleButton;
    [SerializeField] private Button settingsBackdropButton;
    [SerializeField] private Button settingsCloseButton;
    [SerializeField] private MainMenuLocalization localization;

    private bool loading;

    public void Configure(
        GameObject modal,
        CanvasGroup overlay,
        TMP_Text loadingText,
        Button play,
        Button settings,
        Button quit,
        Button languageToggle,
        Button settingsBackdrop,
        Button settingsClose,
        MainMenuLocalization menuLocalization)
    {
        settingsModal = modal;
        transitionOverlay = overlay;
        loadingLabel = loadingText;
        playButton = play;
        settingsButton = settings;
        quitButton = quit;
        languageToggleButton = languageToggle;
        settingsBackdropButton = settingsBackdrop;
        settingsCloseButton = settingsClose;
        localization = menuLocalization;
    }

    private void Start()
    {
        if (playButton != null)
        {
            playButton.onClick.AddListener(StartGame);
        }

        if (settingsButton != null)
        {
            settingsButton.onClick.AddListener(OpenSettings);
        }

        if (quitButton != null)
        {
            quitButton.onClick.AddListener(QuitGame);
        }

        if (languageToggleButton != null && localization != null)
        {
            languageToggleButton.onClick.AddListener(localization.ToggleLanguage);
        }

        if (settingsBackdropButton != null)
        {
            settingsBackdropButton.onClick.AddListener(CloseSettings);
        }

        if (settingsCloseButton != null)
        {
            settingsCloseButton.onClick.AddListener(CloseSettings);
        }

        if (settingsModal != null)
        {
            settingsModal.SetActive(false);
        }

        if (transitionOverlay != null)
        {
            transitionOverlay.alpha = 0f;
            transitionOverlay.interactable = false;
            transitionOverlay.blocksRaycasts = false;
        }
    }

    private void OnDestroy()
    {
        if (playButton != null)
        {
            playButton.onClick.RemoveListener(StartGame);
        }

        if (settingsButton != null)
        {
            settingsButton.onClick.RemoveListener(OpenSettings);
        }

        if (quitButton != null)
        {
            quitButton.onClick.RemoveListener(QuitGame);
        }

        if (languageToggleButton != null && localization != null)
        {
            languageToggleButton.onClick.RemoveListener(localization.ToggleLanguage);
        }

        if (settingsBackdropButton != null)
        {
            settingsBackdropButton.onClick.RemoveListener(CloseSettings);
        }

        if (settingsCloseButton != null)
        {
            settingsCloseButton.onClick.RemoveListener(CloseSettings);
        }
    }

    public void StartGame()
    {
        if (!loading)
        {
            StartCoroutine(LoadGame());
        }
    }

    public void OpenSettings()
    {
        if (!loading && settingsModal != null)
        {
            settingsModal.SetActive(true);
        }
    }

    public void CloseSettings()
    {
        if (settingsModal != null)
        {
            settingsModal.SetActive(false);
        }
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private IEnumerator LoadGame()
    {
        if (string.IsNullOrWhiteSpace(gameplaySceneName))
        {
            Debug.LogError("Main Menu has no gameplay scene name configured.");
            yield break;
        }

        if (GameManager.Instance == null)
        {
            GameManager.CreateInstance();
        }

        GameManager.Instance?.BeginGame();
        loading = true;
        CloseSettings();
        if (transitionOverlay != null)
        {
            transitionOverlay.interactable = true;
            transitionOverlay.blocksRaycasts = true;
        }

        yield return FadeTo(1f);

        AsyncOperation operation = SceneManager.LoadSceneAsync(gameplaySceneName, LoadSceneMode.Single);
        if (operation == null)
        {
            Debug.LogError("Could not load gameplay scene '" + gameplaySceneName +
                "'. Add it to Build Settings and verify its scene name.");
            loading = false;
            if (transitionOverlay != null)
            {
                transitionOverlay.interactable = false;
                transitionOverlay.blocksRaycasts = false;
            }

            yield return FadeTo(0f);
            yield break;
        }

        operation.allowSceneActivation = false;
        while (operation.progress < 0.9f)
        {
            yield return null;
        }

        operation.allowSceneActivation = true;
        while (!operation.isDone)
        {
            yield return null;
        }
    }

    private IEnumerator FadeTo(float targetAlpha)
    {
        if (transitionOverlay == null)
        {
            yield break;
        }

        float startingAlpha = transitionOverlay.alpha;
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = fadeDuration > 0f ? Mathf.Clamp01(elapsed / fadeDuration) : 1f;
            transitionOverlay.alpha = Mathf.Lerp(startingAlpha, targetAlpha, progress);
            yield return null;
        }

        transitionOverlay.alpha = targetAlpha;
    }
}
