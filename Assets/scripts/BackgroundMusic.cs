using UnityEngine;
using UnityEngine.SceneManagement; // For scene management
using UnityEngine.Audio; // NEW: Required for AudioMixerGroup

public class BackgroundMusic : MonoBehaviour
{
    public static BackgroundMusic instance;
    public AudioClip backgroundMusic;    // Music to play in background
    private AudioSource audioSource;

    // NEW: Reference to the Music Audio Mixer Group
    public AudioMixerGroup musicMixerGroup; // Assign this in the Inspector!

    // List of scenes where the background music should stop
    public string[] scenesToStopMusic;

    void Awake()
    {
        // Ensure only one instance of BackgroundMusic exists
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject); // Prevent background music from being destroyed during scene transitions

        // Add AudioSource component and set it up
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = backgroundMusic;
        audioSource.loop = true;
        audioSource.volume = 0.41f;  // Adjust the volume if needed (this will be overridden by mixer if assigned)

        // NEW: Assign the output Audio Mixer Group
        if (musicMixerGroup != null)
        {
            audioSource.outputAudioMixerGroup = musicMixerGroup;
            Debug.Log("BackgroundMusic AudioSource output set to Music Mixer Group.");
        }
        else
        {
            Debug.LogWarning("Music Mixer Group not assigned to BackgroundMusic script. Music volume might not be controlled by settings.");
        }

        audioSource.Play();  // Start playing the music

        // Subscribe to scene events
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    // When a new scene is loaded, check if music should stop or resume
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // If the scene is in the "scenesToStopMusic" array, stop the music
        foreach (var stopScene in scenesToStopMusic)
        {
            if (scene.name == stopScene)
            {
                StopMusic(); // Stop music during the specified scenes
                return;
            }
        }

        // Resume music if the scene is not in the "scenesToStopMusic" list
        ResumeMusic();
    }

    // When a scene is unloaded (when the user exits the scene), resume the music
    void OnSceneUnloaded(Scene scene)
    {
        // Check if the scene being unloaded is one that stops the music
        foreach (var stopScene in scenesToStopMusic)
        {
            if (scene.name == stopScene)
            {
                ResumeMusic(); // Resume music after exiting the gameplay scene
                return;
            }
        }
    }

    // Stop the background music
    public void StopMusic()
    {
        if (audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }

    // Resume playing the background music
    public void ResumeMusic()
    {
        if (!audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }

    // Unsubscribe from events when the object is destroyed to prevent memory leaks
    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
    }
}