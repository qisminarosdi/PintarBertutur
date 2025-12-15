using System.Collections;
using UnityEngine;
using UnityEngine.Video;

public class EVokalController : MonoBehaviour
{
    public VideoPlayer video;

    public GameObject e1Obj;
    public GameObject e1Image;
    public GameObject makImage;
    public GameObject emakImage;

    public GameObject e2Obj;
    public GameObject e2Image;
    public GameObject korImage;
    public GameObject ekorImage;

    public GameObject hebatBoard;
    public GameObject nextBtn;
    public GameObject replayBtn;

    public AudioClip hebatSound;
    private AudioSource audioSource;

    private bool shownE1Images = false;
    private bool switchedToE2 = false;
    private bool shownE2Images = false;
    private bool hasReplayed = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        video.loopPointReached += OnVideoEnd;
        StartCoroutine(StartNewVideoWithDelay(0.1f));
    }

    void Update()
    {
        if (video.isPlaying)
        {
            // Show e1 images at 16s
            if (video.time >= 16f && !shownE1Images)
            {
                e1Obj.SetActive(false);
                ShowWithPopIn(e1Image);
                ShowWithPopIn(makImage);
                ShowWithPopIn(emakImage);
                shownE1Images = true;
            }

            // Switch to e2Obj at 20s
            if (video.time >= 20f && shownE1Images && !switchedToE2)
            {
                HideGroup1Images();
                e2Obj.SetActive(true);
                switchedToE2 = true;
            }

            // Show e2 images at 28s
            if (video.time >= 28f && switchedToE2 && !shownE2Images)
            {
                e2Obj.SetActive(false);
                ShowWithPopIn(e2Image);
                ShowWithPopIn(korImage);
                ShowWithPopIn(ekorImage);
                shownE2Images = true;
            }
        }
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        HideGroup2Images();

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
        shownE1Images = false;
        switchedToE2 = false;
        shownE2Images = false;

        e1Obj.SetActive(true);
        video.time = 0;
        video.Play();
    }

    void ResetAllVisuals()
    {
        e1Obj.SetActive(false);
        e2Obj.SetActive(false);
        ResetObjectState(e1Image);
        ResetObjectState(makImage);
        ResetObjectState(emakImage);
        ResetObjectState(e2Image);
        ResetObjectState(korImage);
        ResetObjectState(ekorImage);
        ResetObjectState(hebatBoard);
        ResetObjectState(nextBtn);
        ResetObjectState(replayBtn);
    }

    void HideGroup1Images()
    {
        e1Image.SetActive(false);
        makImage.SetActive(false);
        emakImage.SetActive(false);
    }

    void HideGroup2Images()
    {
        e2Image.SetActive(false);
        korImage.SetActive(false);
        ekorImage.SetActive(false);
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
