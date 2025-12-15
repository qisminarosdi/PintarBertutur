using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class StorySceneController : MonoBehaviour
{
    public AudioSource narrationAudio;
    public Button playButton;
    public Button pauseButton;
    public Button nextButton;
    public Button previousButton;
    public Slider progressSlider;

    private string baseName;
    private int currentNumber;

    private Dictionary<string, int> sceneLimits = new Dictionary<string, int>
    {
        { "gagak", 6 },
        { "arnab", 4 },
        { "ali", 5 }
    };

    private void Start()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        baseName = GetSceneBaseName(currentScene, out currentNumber);

        TypewriterHighlighter tw = FindObjectOfType<TypewriterHighlighter>();
        if (tw != null) tw.RestartTypewriter();

        if (narrationAudio != null)
        {
            narrationAudio.Stop();
            narrationAudio.Play();
        }

        playButton?.onClick.AddListener(PlayNarration);
        pauseButton?.onClick.AddListener(PauseNarration);

        nextButton?.onClick.AddListener(() =>
        {
            AutoPlayManager.Instance.isAutoPlayOn = false;
            LoadSceneWithOffset(1);
        });

        previousButton?.onClick.AddListener(() =>
        {
            AutoPlayManager.Instance.isAutoPlayOn = false;
            LoadSceneWithOffset(-1);
        });

        if (previousButton != null) previousButton.interactable = currentNumber > 1;
        if (nextButton != null && sceneLimits.ContainsKey(baseName))
            nextButton.interactable = currentNumber < sceneLimits[baseName];

        if (progressSlider != null && sceneLimits.ContainsKey(baseName))
        {
            progressSlider.minValue = 1;
            progressSlider.maxValue = sceneLimits[baseName];
            progressSlider.value = currentNumber;
            progressSlider.interactable = false;
        }

        if (AutoPlayManager.Instance != null && AutoPlayManager.Instance.isAutoPlayOn)
        {
            PlayNarration();
        }
        else
        {
            pauseButton?.gameObject.SetActive(false);
            playButton?.gameObject.SetActive(true);
        }
    }

    private void Update()
    {
        if (AutoPlayManager.Instance != null && AutoPlayManager.Instance.isAutoPlayOn)
        {
            if (narrationAudio != null && !narrationAudio.isPlaying)
            {
                TypewriterHighlighter tw = FindObjectOfType<TypewriterHighlighter>();
                if (tw != null && tw.isTypewriterFinished)
                {
                    if (sceneLimits.ContainsKey(baseName) && currentNumber < sceneLimits[baseName])
                    {
                        LoadSceneWithOffset(1);
                    }
                    else
                    {
                        AutoPlayManager.Instance.isAutoPlayOn = false;
                        pauseButton?.gameObject.SetActive(false);
                        playButton?.gameObject.SetActive(true);
                    }
                }
            }
        }
    }

    public void PlayNarration()
    {
        AutoPlayManager.Instance.isAutoPlayOn = true;

        narrationAudio?.Stop();
        narrationAudio?.Play();

        FindObjectOfType<TypewriterHighlighter>()?.RestartTypewriter();

        pauseButton?.gameObject.SetActive(true);
        playButton?.gameObject.SetActive(false);
    }

    public void PauseNarration()
    {
        AutoPlayManager.Instance.isAutoPlayOn = false;

        if (narrationAudio != null && narrationAudio.isPlaying)
            narrationAudio.Pause();

        pauseButton?.gameObject.SetActive(false);
        playButton?.gameObject.SetActive(true);
    }

    private string GetSceneBaseName(string sceneName, out int number)
    {
        string baseName = "";
        string numberStr = "";

        foreach (char c in sceneName)
        {
            if (char.IsDigit(c)) numberStr += c;
            else baseName += c;
        }

        if (!int.TryParse(numberStr, out number)) number = 1;
        return baseName.ToLower();
    }

    private void LoadSceneWithOffset(int offset)
    {
        int newNumber = currentNumber + offset;

        if (!sceneLimits.ContainsKey(baseName)) return;
        if (newNumber < 1 || newNumber > sceneLimits[baseName]) return;

        string newScene = baseName + newNumber;
        SceneManager.LoadScene(newScene);
    }
}
