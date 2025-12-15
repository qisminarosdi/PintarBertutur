using UnityEngine;
using UnityEngine.UI; // Required for UI elements like Canvas, Slider, Button
using TMPro;          // Required for TextMeshProUGUI
using UnityEngine.Audio; // Required for AudioMixer

public class SettingsManager : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject settingsPanel; // Drag your SettingsPanel GameObject here
    public Button openSettingsButton; // Drag the button that opens settings (e.g., from your main menu)
    public Button closeSettingsButton; // Drag the CloseSettingsButton here
    public Slider musicVolumeSlider; // Drag your MusicVolumeSlider here
    // Removed: public Slider soundVolumeSlider;

    // NEW: Public variable for the Exit Game Button
    public Button exitApplicationButton; // Drag your Exit Application Button here

    [Header("Audio Mixer")]
    public AudioMixer mainMixer; // Drag your Master Audio Mixer here

    private const string MUSIC_VOLUME_KEY = "MusicVolume";
    // Removed: private const string SOUND_VOLUME_KEY = "SoundVolume";

    void Awake()
    {
        // Ensure the settings panel is initially hidden
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        // Load saved preferences or set default values
        LoadSettings();

        // Add listeners to buttons and sliders
        if (openSettingsButton != null)
        {
            openSettingsButton.onClick.AddListener(OpenSettingsPanel);
        }
        if (closeSettingsButton != null)
        {
            closeSettingsButton.onClick.AddListener(CloseSettingsPanel);
        }
        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
        }

        // NEW: Add listener for the Exit Application Button
        if (exitApplicationButton != null)
        {
            exitApplicationButton.onClick.AddListener(QuitApplication);
        }
    }

    void OnDestroy()
    {
        // Remove listeners to prevent memory leaks, especially important for long-lived objects
        if (openSettingsButton != null)
        {
            openSettingsButton.onClick.RemoveListener(OpenSettingsPanel);
        }
        if (closeSettingsButton != null)
        {
            closeSettingsButton.onClick.RemoveListener(CloseSettingsPanel);
        }
        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.onValueChanged.RemoveListener(SetMusicVolume);
        }
        // NEW: Remove listener for the Exit Application Button
        if (exitApplicationButton != null)
        {
            exitApplicationButton.onClick.RemoveListener(QuitApplication);
        }
        SaveSettings(); // Save settings when the application is about to quit or object is destroyed
    }

    public void OpenSettingsPanel()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
            Debug.Log("Settings Panel Opened");
        }
    }

    public void CloseSettingsPanel()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
            Debug.Log("Settings Panel Closed");
        }
        SaveSettings(); // Save settings when closing the panel
    }

    public void SetMusicVolume(float volume)
    {
        float dbVolume = volume > 0.0001f ? Mathf.Log10(volume) * 20f : -80f;

        if (mainMixer != null)
        {
            mainMixer.SetFloat("MusicVolume", dbVolume);
        }
    }

    private void LoadSettings()
    {
        float musicVol = PlayerPrefs.GetFloat(MUSIC_VOLUME_KEY, 0.75f);

        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.value = musicVol;
            SetMusicVolume(musicVol);
        }
    }

    private void SaveSettings()
    {
        if (musicVolumeSlider != null)
        {
            PlayerPrefs.SetFloat(MUSIC_VOLUME_KEY, musicVolumeSlider.value);
        }
        PlayerPrefs.Save();
        Debug.Log("Settings Saved.");
    }

    // NEW: Function to quit the application
    public void QuitApplication()
    {
        SaveSettings(); // Always save settings before quitting

        Debug.Log("Quitting Application...");

        // This line only works in a built game (exe, apk, etc.), not in the Unity Editor Play mode.
        // In the editor, it will stop Play mode.
        Application.Quit();

        // Optional: If you want to handle quitting differently in the editor vs. build,
        // you can use UnityEditor.EditorApplication.isPlaying = false;
        // However, UnityEditor namespace can only be used in Editor scripts, not runtime scripts.
        // For general purpose, Application.Quit() is standard.
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}