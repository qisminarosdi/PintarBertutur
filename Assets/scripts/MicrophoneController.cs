using UnityEngine;

// Add this for Android permission handling
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

public class MicrophoneController : MonoBehaviour
{
    [Header("Microphone Settings")]
    public float sensitivity = 200f;
    public float minVolumeThreshold = 0.01f;

    private AudioClip microphoneInput;
    private bool isMicrophoneActive;

    public static float CurrentVolume { get; private set; }

    void Start()
    {
        if (Microphone.devices.Length == 0)
        {
            Debug.LogError("No microphone detected!");
            return;
        }

        // Android microphone permission handling
#if UNITY_ANDROID
        if (!Permission.HasUserAuthorizedPermission(Permission.Microphone))
        {
            Permission.RequestUserPermission(Permission.Microphone);
            // Note: On Android, the app will continue but microphone won't work until permission is granted
        }
#endif

        microphoneInput = Microphone.Start(null, true, 1, 44100);
        isMicrophoneActive = true;
    }

    void Update()
    {
        if (!isMicrophoneActive) return;

        CurrentVolume = GetMicrophoneVolume() * sensitivity;
        CurrentVolume = Mathf.Max(0, CurrentVolume - minVolumeThreshold);
    }

    private float GetMicrophoneVolume()
    {
        float[] data = new float[128];
        int position = Microphone.GetPosition(null);
        if (position <= 0) return 0f;

        microphoneInput.GetData(data, position);

        float sum = 0f;
        foreach (float sample in data)
        {
            sum += Mathf.Abs(sample);
        }
        return sum / data.Length;
    }

    void OnDestroy()
    {
        if (isMicrophoneActive && Microphone.IsRecording(null))
        {
            Microphone.End(null);
        }
    }
}