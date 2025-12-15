using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class HebatBoardController : MonoBehaviour
{
    public GameObject hebatBoard;
    public GameObject replayButton;
    public GameObject nextButton;
    public AudioSource popupSound;
    public float delayBeforeShow = 1.5f;

    private TypewriterHighlighter typewriterScript;

    void Start()
    {
        hebatBoard?.SetActive(false);
        replayButton?.SetActive(false);
        nextButton?.SetActive(false);

        typewriterScript = FindObjectOfType<TypewriterHighlighter>();

        if (IsLastScene())
        {
            StartCoroutine(WaitForTextAndAudio());
        }
    }

    bool IsLastScene()
    {
        string sceneName = SceneManager.GetActiveScene().name.ToLower();
        return sceneName == "gagak6" || sceneName == "arnab4" || sceneName == "ali5";
    }

    IEnumerator WaitForTextAndAudio()
    {
        while (typewriterScript != null && !typewriterScript.isTypewriterFinished)
            yield return null;

        if (typewriterScript != null && typewriterScript.narrationAudio != null)
        {
            while (typewriterScript.narrationAudio.isPlaying)
                yield return null;
        }

        ShowEndGameUI();
    }

    void ShowEndGameUI()
    {
        hebatBoard?.SetActive(true);
        replayButton?.SetActive(true);
        nextButton?.SetActive(true);
        popupSound?.Play();
    }

    public void ReplayScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadNextScene()
    {
        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextScene < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextScene);
    }
}
