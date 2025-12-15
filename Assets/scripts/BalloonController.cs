using UnityEngine;
using System.Linq; // For Microphone.devices
using UnityEngine.UI; // Required for Image UI component (though we're using GameObject directly now)

public class BalloonController : MonoBehaviour
{
    // --- Balloon Movement Parameters ---
    public float ascendForce = 150f;
    public float maxAscendSpeed = 5f; // To prevent infinitely accelerating upwards
    public Transform upperRope;
    public Transform lowerRope;

    // --- Audio Detection Parameters ---
    public float soundThreshold = 0.05f; // Crucial for calibration
    private Rigidbody2D rb;
    private AudioClip microphoneInput;
    private string microphoneDeviceName;
    private int sampleWindow = 256; // Number of audio samples to analyze
    private bool isSoundDetected = false;

    // --- UI Feedback Parameters (Now referencing GameObjects directly) ---
    public GameObject activeMicGameObject;   // Drag your "MicActive_UI" GameObject here in Inspector
    public GameObject inactiveMicGameObject; // Drag your "MicInactive_UI" GameObject here in Inspector
    public float detectedScale = 1.2f; // How much the active UI element scales up
    public float normalScale = 1.0f;   // Normal scale for the inactive UI element
    public float scaleSpeed = 5f;      // How fast the UI element animates its scale

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        // --- Microphone Initialization ---
        if (Microphone.devices.Length > 0)
        {
            microphoneDeviceName = Microphone.devices[0]; // Use the first available microphone
            Debug.Log("Using microphone: " + microphoneDeviceName);

            // Start recording from the microphone, looping indefinitely
            microphoneInput = Microphone.Start(microphoneDeviceName, true, 999, AudioSettings.outputSampleRate);

            // Wait until the microphone starts recording (with a timeout)
            int i = 0;
            while (!(Microphone.GetPosition(microphoneDeviceName) > 0) && i < 10)
            {
                i++;
                System.Threading.Thread.Sleep(100);
            }
            if (i == 10)
            {
                Debug.LogError("Failed to start microphone recording.");
                enabled = false; // Disable the script
                HandleMicErrorUI(); // Show UI error state
                return;
            }
        }
        else
        {
            Debug.LogError("No microphone devices found! Please connect a microphone.");
            enabled = false; // Disable the script
            HandleMicErrorUI(); // Show UI error state
        }

        // --- Initial Balloon Position ---
        // Place the balloon in the vertical middle of the ropes at start
        if (upperRope != null && lowerRope != null)
        {
            transform.position = new Vector2(transform.position.x, (upperRope.position.y + lowerRope.position.y) / 2f);
        }
        else
        {
            Debug.LogWarning("UpperRope or LowerRope not assigned. Balloon might not start in the middle.");
        }

        // --- Initial UI State ---
        // Ensure active mic is hidden and inactive mic is visible and at normal scale
        if (activeMicGameObject != null) activeMicGameObject.SetActive(false);
        if (inactiveMicGameObject != null)
        {
            inactiveMicGameObject.SetActive(true);
            inactiveMicGameObject.transform.localScale = new Vector3(normalScale, normalScale, normalScale);
        }
    }

    void Update()
    {
        // --- Voice Detection ---
        isSoundDetected = DetectSound();

        // --- Boundary Clamping ---
        // Add a small offset to account for the balloon's collider size and prevent sticking to edge
        float offset = 0.5f;
        if (upperRope != null && lowerRope != null)
        {
            float clampedY = Mathf.Clamp(transform.position.y, lowerRope.position.y + offset, upperRope.position.y - offset);
            transform.position = new Vector2(transform.position.x, clampedY);
        }

        // --- UI Feedback Logic (using two GameObjects) ---
        if (activeMicGameObject != null && inactiveMicGameObject != null)
        {
            if (isSoundDetected)
            {
                activeMicGameObject.SetActive(true);
                inactiveMicGameObject.SetActive(false);
                // Apply scaling to the currently active GameObject
                activeMicGameObject.transform.localScale = Vector3.Lerp(activeMicGameObject.transform.localScale, new Vector3(detectedScale, detectedScale, detectedScale), Time.deltaTime * scaleSpeed);
            }
            else
            {
                activeMicGameObject.SetActive(false);
                inactiveMicGameObject.SetActive(true);
                // Apply scaling to the currently active GameObject
                inactiveMicGameObject.transform.localScale = Vector3.Lerp(inactiveMicGameObject.transform.localScale, new Vector3(normalScale, normalScale, normalScale), Time.deltaTime * scaleSpeed);
            }
        }
    }

    void FixedUpdate() // Use FixedUpdate for Rigidbody physics updates
    {
        // --- Balloon Movement ---
        if (isSoundDetected && rb.velocity.y < maxAscendSpeed)
        {
            rb.AddForce(Vector2.up * ascendForce);
        }
        // Descent is handled naturally by the Rigidbody2D's gravity.
    }

    // --- Audio Detection Method ---
    bool DetectSound()
    {
        if (microphoneInput == null || Microphone.GetPosition(microphoneDeviceName) == 0)
        {
            return false; // Microphone not ready or not recording
        }

        float[] samples = new float[sampleWindow];
        // Get recent samples from the microphone buffer
        int micPosition = Microphone.GetPosition(microphoneDeviceName) - (sampleWindow + 1);
        if (micPosition < 0) micPosition = 0; // Handle buffer wrap-around or start-up

        microphoneInput.GetData(samples, micPosition);

        // Calculate RMS (Root Mean Square) for volume detection
        float sum = 0;
        for (int i = 0; i < sampleWindow; i++)
        {
            sum += samples[i] * samples[i]; // Square each sample
        }
        float rms = Mathf.Sqrt(sum / sampleWindow); // Calculate RMS

        // Debug.Log("RMS: " + rms); // Uncomment this line to help calibrate soundThreshold during testing

        return rms > soundThreshold;
    }

    // --- Helper for microphone error UI ---
    void HandleMicErrorUI()
    {
        if (activeMicGameObject != null) activeMicGameObject.SetActive(false);
        if (inactiveMicGameObject != null)
        {
            inactiveMicGameObject.SetActive(true);
            // Optionally, if you want to visually indicate an error on the inactive mic:
            Image inactiveImage = inactiveMicGameObject.GetComponent<Image>();
            if (inactiveImage != null)
            {
                inactiveImage.color = Color.red; // Change color to red for error
            }
        }
    }

    void OnDestroy()
    {
        // --- Microphone Cleanup ---
        if (microphoneDeviceName != null)
        {
            Microphone.End(microphoneDeviceName);
            Debug.Log("Microphone recording stopped.");
        }
    }
}