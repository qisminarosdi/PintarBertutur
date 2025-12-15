using UnityEngine;

public class StarController : MonoBehaviour
{
    public GameObject noGlowStars;
    public GameObject glowStars;
    public float loudnessThreshold = 0.1f;
    public float fadeDuration = 4f; // Time to fade in/out

    private AudioClip micClip;

    void Start()
    {
        StartMicrophone();
    }

    void Update()
    {
        float loudness = GetLoudnessFromMicrophone();
        if (loudness > loudnessThreshold)
        {
            noGlowStars.SetActive(false);
            glowStars.SetActive(true);
        }
        else
        {
            noGlowStars.SetActive(true);
            glowStars.SetActive(false);
        }
    }

    void StartMicrophone()
    {
        if (Microphone.devices.Length > 0)
        {
            micClip = Microphone.Start(null, true, 1, 44100);
        }
        else
        {
            Debug.LogError("No microphone detected!");
        }
    }

    float GetLoudnessFromMicrophone()
    {
        if (micClip == null) return 0;

        int micPosition = Microphone.GetPosition(null) - 256;
        if (micPosition < 0) return 0;

        float[] samples = new float[256];
        micClip.GetData(samples, micPosition);
        float sum = 0;
        foreach (float sample in samples)
        {
            sum += sample * sample;
        }
        return Mathf.Sqrt(sum / samples.Length);
    }
}
