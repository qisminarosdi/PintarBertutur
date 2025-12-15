using UnityEngine;

public class FloatingButton : MonoBehaviour
{
    public float floatSpeed = 1f; // Speed of the float
    public float floatAmplitude = 10f; // Amplitude of the float

    private Vector3 initialPosition;

    void Start()
    {
        initialPosition = transform.localPosition; // Store the initial position
    }

    void Update()
    {
        // Create a smooth up-and-down floating effect
        transform.localPosition = initialPosition +
                                  new Vector3(0, Mathf.Sin(Time.time * floatSpeed) * floatAmplitude, 0);
    }
}
