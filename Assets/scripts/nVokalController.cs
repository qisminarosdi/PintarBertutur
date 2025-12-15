using System.Collections;
using UnityEngine;
using UnityEngine.Video;

public class NVokalController : MonoBehaviour
{
    public VideoPlayer video;

    public GameObject nObj;
    public GameObject nImage;
    public GameObject asiImage;
    public GameObject nasiImage;

    public GameObject hebatBoard;
    public GameObject nextBtn;
    public GameObject replayBtn;

    public AudioClip hebatSound;
    private AudioSource audioSource;

    private bool hasSwitched = false;
    private bool hasReplayed = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        video.loopPointReached += OnVideoEnd;
        StartCoroutine(StartNewVideoWithDelay(0.1f));
    }

    void Update()
    {
        if (video.isPlaying && video.time >= 13f && !hasSwitched)
        {
            nObj.SetActive(false);
            ShowWithPopIn(nImage);
            ShowWithPopIn(asiImage);
            ShowWithPopIn(nasiImage);
            hasSwitched = true;
        }
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        HideGroupImages();
        if (!hasReplayed)
        {
            StartCoroutine(ReplayAfterDelay(1f));
        }
        else
        {
            ShowWithPopIn(hebatBoard, true);
            ShowWithPopIn(nextBtn);
            ShowWithPopIn(replayBtn);
        }
    }

    IEnumerator ReplayAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        hasReplayed = true;
        StartCoroutine(StartNewVideoWithDelay(0.1f));
    }

    public void ReplayVideo()
    {
        hasReplayed = false;
        StartCoroutine(StartNewVideoWithDelay(0.1f));
    }

    IEnumerator StartNewVideoWithDelay(float waitTime)
    {
        video.Stop();
        yield return new WaitForSeconds(waitTime);

        ResetAllVisuals();
        hasSwitched = false;
        nObj.SetActive(true);
        video.time = 0;
        video.Play();
    }

    void ResetAllVisuals()
    {
        nObj.SetActive(false);
        ResetObjectState(nImage);
        ResetObjectState(asiImage);
        ResetObjectState(nasiImage);
        ResetObjectState(hebatBoard);
        ResetObjectState(nextBtn);
        ResetObjectState(replayBtn);
    }

    void HideGroupImages()
    {
        nImage.SetActive(false);
        asiImage.SetActive(false);
        nasiImage.SetActive(false);
    }

    void ResetObjectState(GameObject obj)
    {
        obj.SetActive(false);
        obj.transform.localScale = Vector3.zero;

        CanvasGroup cg = obj.GetComponent<CanvasGroup>();
        if (cg != null) cg.alpha = 0;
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

        if (playSound && audioSource && hebatSound)
            audioSource.PlayOneShot(hebatSound);
    }
}
