using UnityEngine;
using UnityEngine.UI;

public class MicrophoneSensitivity : MonoBehaviour
{
    public StarController starController;
    public Slider sensitivitySlider;

    void Start()
    {
        sensitivitySlider.onValueChanged.AddListener(UpdateSensitivity);
    }

    void UpdateSensitivity(float value)
    {
        starController.loudnessThreshold = value;
    }
}
