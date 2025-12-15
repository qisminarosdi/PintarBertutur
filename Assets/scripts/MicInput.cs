using UnityEngine;

public class MicInput : MonoBehaviour
{
    public static float MicLoudness;
    private string device;
    private AudioClip clipRecord;
    private const int sampleWindow = 128;

    void Start()
    {
        device = Microphone.devices[0];
        clipRecord = Microphone.Start(device, true, 10, 44100);
    }

    void Update()
    {
        MicLoudness = GetMaxVolume();
    }

    float GetMaxVolume()
    {
        float maxVolume = 0f;
        float[] waveData = new float[sampleWindow];
        int micPos = Microphone.GetPosition(device) - (sampleWindow + 1);
        if (micPos < 0) return 0;
        clipRecord.GetData(waveData, micPos);
        for (int i = 0; i < sampleWindow; i++)
        {
            float wavePeak = waveData[i] * waveData[i];
            if (maxVolume < wavePeak)
                maxVolume = wavePeak;
        }
        return maxVolume;
    }
}
