using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneNavigator : MonoBehaviour
{
    public string targetScene; // The name of the target scene to load
    public AudioClip clickSound; // Sound effect for button click

    // Method to handle scene navigation
    public void NavigateToScene()
    {
        if (clickSound != null)
        {
            AudioSource audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.clip = clickSound;
            audioSource.volume = 1.0f; // Set volume of click sound
            audioSource.Play();

            StartCoroutine(WaitForSoundToFinish(audioSource)); // Wait until click sound finishes
        }
        else
        {
            Debug.LogWarning("Click sound is not set! Proceeding to load the scene.");
            LoadScene();
        }
    }

    private System.Collections.IEnumerator WaitForSoundToFinish(AudioSource audioSource)
    {
        yield return new WaitWhile(() => audioSource.isPlaying); // Wait for sound to finish
        Destroy(audioSource); // Destroy the AudioSource after sound finishes
        LoadScene(); // Load the scene after sound finishes
    }

    // Load the target scene
    private void LoadScene()
    {
        if (!string.IsNullOrEmpty(targetScene)) // Check if target scene name is provided
        {
            SceneManager.LoadScene(targetScene);
        }
        else
        {
            Debug.LogError("Target scene name is not set!");
        }
    }
}
