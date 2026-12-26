using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public sealed class SettingsController : MonoBehaviour
{
    private const string MasterVolumeKey = "RollingBall.Settings.MasterVolume";
    private const string MusicVolumeKey = "RollingBall.Settings.MusicVolume";
    private const string SfxVolumeKey = "RollingBall.Settings.SfxVolume";
    private const string FullscreenKey = "RollingBall.Settings.Fullscreen";

    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;
    [SerializeField] private Toggle fullscreenToggle;
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private string masterMixerParameter = "MasterVolume";
    [SerializeField] private string musicMixerParameter = "MusicVolume";
    [SerializeField] private string sfxMixerParameter = "SfxVolume";
    [SerializeField] private AudioSource[] musicSources = new AudioSource[0];
    [SerializeField] private AudioSource[] sfxSources = new AudioSource[0];

    private bool warnedAboutMixerParameters;

    public void Configure(
        Slider masterSlider,
        Slider musicSlider,
        Slider sfxSlider,
        Toggle fullscreen,
        AudioMixer mixer,
        AudioSource[] assignedMusicSources,
        AudioSource[] assignedSfxSources)
    {
        masterVolumeSlider = masterSlider;
        musicVolumeSlider = musicSlider;
        sfxVolumeSlider = sfxSlider;
        fullscreenToggle = fullscreen;
        audioMixer = mixer;
        musicSources = assignedMusicSources ?? new AudioSource[0];
        sfxSources = assignedSfxSources ?? new AudioSource[0];
    }

    private void Awake()
    {
        ConfigureAudioSlider(
            masterVolumeSlider,
            MasterVolumeKey,
            AudioListener.volume,
            SetMasterVolume,
            true);
        ConfigureAudioSlider(
            musicVolumeSlider,
            MusicVolumeKey,
            GetInitialVolume(musicSources),
            SetMusicVolume,
            audioMixer != null || HasSources(musicSources));
        ConfigureAudioSlider(
            sfxVolumeSlider,
            SfxVolumeKey,
            GetInitialVolume(sfxSources),
            SetSfxVolume,
            audioMixer != null || HasSources(sfxSources));

        if (masterVolumeSlider != null)
        {
            SetMasterVolume(masterVolumeSlider.value);
        }

        if (musicVolumeSlider != null && musicVolumeSlider.interactable)
        {
            SetMusicVolume(musicVolumeSlider.value);
        }

        if (sfxVolumeSlider != null && sfxVolumeSlider.interactable)
        {
            SetSfxVolume(sfxVolumeSlider.value);
        }

        if (fullscreenToggle != null)
        {
            fullscreenToggle.isOn = PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) != 0;
            fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
        }
    }

    private void OnDestroy()
    {
        if (masterVolumeSlider != null)
        {
            masterVolumeSlider.onValueChanged.RemoveListener(SetMasterVolume);
        }

        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.onValueChanged.RemoveListener(SetMusicVolume);
        }

        if (sfxVolumeSlider != null)
        {
            sfxVolumeSlider.onValueChanged.RemoveListener(SetSfxVolume);
        }

        if (fullscreenToggle != null)
        {
            fullscreenToggle.onValueChanged.RemoveListener(SetFullscreen);
        }
    }

    private void ConfigureAudioSlider(
        Slider slider,
        string preferenceKey,
        float defaultValue,
        UnityEngine.Events.UnityAction<float> listener,
        bool available)
    {
        if (slider == null)
        {
            return;
        }

        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.interactable = available;
        slider.SetValueWithoutNotify(PlayerPrefs.GetFloat(preferenceKey, defaultValue));
        slider.onValueChanged.AddListener(listener);
    }

    private void SetMasterVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat(MasterVolumeKey, value);
        SetMixerVolume(masterMixerParameter, value);
    }

    private void SetMusicVolume(float value)
    {
        SetSourceVolumes(musicSources, value);
        PlayerPrefs.SetFloat(MusicVolumeKey, value);
        SetMixerVolume(musicMixerParameter, value);
    }

    private void SetSfxVolume(float value)
    {
        SetSourceVolumes(sfxSources, value);
        PlayerPrefs.SetFloat(SfxVolumeKey, value);
        SetMixerVolume(sfxMixerParameter, value);
    }

    private void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        PlayerPrefs.SetInt(FullscreenKey, isFullscreen ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void SetMixerVolume(string parameter, float value)
    {
        if (audioMixer == null)
        {
            return;
        }

        float decibels = value <= 0f ? -80f : Mathf.Log10(value) * 20f;
        if (!audioMixer.SetFloat(parameter, decibels) && !warnedAboutMixerParameters)
        {
            warnedAboutMixerParameters = true;
            Debug.LogWarning(
                "A Main Menu AudioMixer parameter is not exposed. Expose the configured volume parameters " +
                "or assign Music/SFX AudioSources in SettingsController.",
                this);
        }
    }

    private static void SetSourceVolumes(AudioSource[] sources, float value)
    {
        for (int i = 0; i < sources.Length; i++)
        {
            if (sources[i] != null)
            {
                sources[i].volume = value;
            }
        }
    }

    private static float GetInitialVolume(AudioSource[] sources)
    {
        for (int i = 0; i < sources.Length; i++)
        {
            if (sources[i] != null)
            {
                return sources[i].volume;
            }
        }

        return 1f;
    }

    private static bool HasSources(AudioSource[] sources)
    {
        for (int i = 0; i < sources.Length; i++)
        {
            if (sources[i] != null)
            {
                return true;
            }
        }

        return false;
    }
}
