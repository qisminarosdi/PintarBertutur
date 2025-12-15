using System.Collections;
using UnityEngine;
using TMPro;

public class TypewriterHighlighter : MonoBehaviour
{
    public TextMeshProUGUI storyText;
    public AudioSource narrationAudio;
    public AudioSource popupSound;
    [TextArea(3, 10)]
    public string fullText;
    public float wordDelay = 0.6f;
    public float fadeDuration = 0.3f;

    private string[] words;
    private int currentWordIndex = 0;
    public bool isTypewriterFinished = false;

    void Start()
    {
        words = fullText.Split(' ');
        RestartTypewriter();
    }

    public void RestartTypewriter()
    {
        StopAllCoroutines();
        isTypewriterFinished = false;
        currentWordIndex = 0;
        storyText.text = GetColoredText(0);

        narrationAudio?.Play();

        StartCoroutine(PlayStory());
    }

    IEnumerator PlayStory()
    {
        isTypewriterFinished = false;

        for (int i = 0; i < words.Length; i++)
        {
            yield return StartCoroutine(FadeHighlight(i));
            yield return new WaitForSeconds(wordDelay);
            currentWordIndex = i + 1;
        }

        storyText.text = GetColoredText(words.Length);

        if (narrationAudio != null)
        {
            while (narrationAudio.isPlaying)
                yield return null;
        }

        isTypewriterFinished = true;
        popupSound?.Play();
    }

    IEnumerator FadeHighlight(int highlightIndex)
    {
        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float lerp = Mathf.Clamp01(t / fadeDuration);

            Color currentColor = Color.Lerp(Color.black, Color.red, lerp);
            string hexColor = ColorUtility.ToHtmlStringRGB(currentColor);

            storyText.text = GetColoredText(highlightIndex, hexColor);
            yield return null;
        }
    }

    string GetColoredText(int highlightIndex, string highlightHex = "FF0000")
    {
        string result = "";
        for (int i = 0; i < words.Length; i++)
        {
            if (i < currentWordIndex)
                result += $"<color=#FF0000>{words[i]}</color> ";
            else if (i == highlightIndex)
                result += $"<color=#{highlightHex}>{words[i]}</color> ";
            else
                result += $"<color=black>{words[i]}</color> ";
        }
        return result.Trim();
    }
}
