using System.Collections;
using UnityEngine;
using UnityEngine.Video;

public class UVokalController : MonoBehaviour
{
    public VideoPlayer video;

    public GameObject aObj;
    public GameObject aImage;
    public GameObject yamImage;
    public GameObject ayamImage;

    public GameObject hebatBoard;
    public GameObject nextBtn;
    public GameObject replayBtn;

    public AudioClip hebatSound;
    private AudioSource audioSource;

    private bool hasSwitched = false;
    private bool hasEventAt14s = false; // From previous modification
    private bool hasReplayed = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        video.loopPointReached += OnVideoEnd;
        StartCoroutine(StartNewVideoWithDelay(0.1f));
    }

    void Update()
    {
        // Munculkan gambar selepas 12s
        if (video.isPlaying && video.time >= 12f && !hasSwitched)
        {
            aObj.SetActive(false);
            ShowWithPopIn(aImage);
            ShowWithPopIn(yamImage);
            ShowWithPopIn(ayamImage);
            hasSwitched = true;
        }

        // Contoh: Lakukan sesuatu pada 14 saat (jika "duration video is 14a" bermaksud peristiwa pada 14s)
        if (video.isPlaying && video.time >= 14f && !hasEventAt14s)
        {
            Debug.Log("Video has reached 14 seconds!"); // You can replace this with any action
            hasEventAt14s = true;
        }
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        HideGroupImages();

        // Determine the delay based on whether the images popped in during this video segment
        float delayBeforeNextAction = 0f;
        if (hasSwitched) // If the images (aImage, yamImage, ayamImage) were shown
        {
            delayBeforeNextAction = 2f; // Apply a 2-second delay
        }

        if (!hasReplayed)
        {
            // First time video ends: Replay after the calculated delay
            StartCoroutine(ReplayAfterDelay(delayBeforeNextAction));
        }
        else
        {
            // Second time (or subsequent) video ends: Show final UI after the calculated delay
            StartCoroutine(ShowHebatBoardAndButtonsAfterDelay(delayBeforeNextAction));
        }
    }

    IEnumerator ReplayAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay); // Use the calculated delay
        hasReplayed = true;
        StartCoroutine(StartNewVideoWithDelay(0.1f));
    }

    // New Coroutine to handle showing the final UI elements after a delay
    IEnumerator ShowHebatBoardAndButtonsAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay); // Use the calculated delay
        ShowWithPopIn(hebatBoard, true);
        ShowWithPopIn(nextBtn);
        ShowWithPopIn(replayBtn);
    }

    public void ReplayVideo()
    {
        hasReplayed = false; // Reset to ensure the sequence restarts correctly
        StartCoroutine(StartNewVideoWithDelay(0.1f));
    }

    IEnumerator StartNewVideoWithDelay(float waitTime)
    {
        video.Stop();
        yield return new WaitForSeconds(waitTime);

        ResetAllVisuals();
        hasSwitched = false;        // Reset for the new video playback
        hasEventAt14s = false;      // Reset for the new video playback

        aObj.SetActive(true); // ✅ Muncul semula setiap kali mula

        video.time = 0;
        video.Play();
    }

    void ResetAllVisuals()
    {
        aObj.SetActive(false);
        ResetObjectState(aImage);
        ResetObjectState(yamImage);
        ResetObjectState(ayamImage);
        ResetObjectState(hebatBoard);
        ResetObjectState(nextBtn);
        ResetObjectState(replayBtn);
    }

    void HideGroupImages()
    {
        aImage.SetActive(false);
        yamImage.SetActive(false);
        ayamImage.SetActive(false);
    }

    void ResetObjectState(GameObject obj)
    {
        obj.SetActive(false);
        obj.transform.localScale = Vector3.zero;

        CanvasGroup cg = obj.GetComponent<CanvasGroup>();
        if (cg != null)
        {
            cg.alpha = 0;
        }
    }

    void ShowWithPopIn(GameObject obj, bool playSound = false)
    {
        CanvasGroup cg = obj.GetComponent<CanvasGroup>();
        obj.SetActive(true);
        obj.transform.localScale = Vector3.zero;
        if (cg != null) cg.alpha = 0;

        LeanTween.scale(obj, Vector3.one, 0.5f).setEaseOutBack();

        if (cg != null)
        {
            LeanTween.value(obj, 0f, 1f, 0.5f)
                .setOnUpdate((float val) => { cg.alpha = val; });
        }

        if (playSound && audioSource != null && hebatSound != null)
        {
            audioSource.PlayOneShot(hebatSound);
        }
    }
}