using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class HaiwanClick : MonoBehaviour
{
    public GameObject popupGambar;
    public AudioSource audioHaiwan;
    public GameObject tickGambar;
    public GameObject haiwanTersembunyi;

    public AudioSource tickSound;

    private CanvasGroup canvasGroup;

    void Start()
    {
        // Pastikan ada CanvasGroup pada popupGambar
        canvasGroup = popupGambar.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = popupGambar.AddComponent<CanvasGroup>();
        }
    }

    public void OnHaiwanClicked()
    {
        popupGambar.SetActive(true);
        popupGambar.transform.localScale = Vector3.one * 1.3f;

        // Muncul dengan bounce
        LeanTween.scale(popupGambar, Vector3.one, 0.6f).setEaseOutElastic();

        // Munculkan alpha (fade in)
        canvasGroup.alpha = 1;

        audioHaiwan.Play();
        StartCoroutine(TutupSelepasDelay());
    }

    IEnumerator TutupSelepasDelay()
    {
        yield return new WaitForSeconds(6f);

        // Bounce + Fade Out serentak
        LeanTween.scale(popupGambar, Vector3.one * 0.6f, 0.5f).setEaseInBack();
        LeanTween.alphaCanvas(canvasGroup, 0f, 0.5f);

        yield return new WaitForSeconds(0.5f); // Tunggu animasi tamat

        popupGambar.SetActive(false);
        popupGambar.transform.localScale = Vector3.one; // Reset saiz
        canvasGroup.alpha = 1f; // Reset alpha

        tickGambar.SetActive(true);
        if (tickSound != null) tickSound.Play();

        haiwanTersembunyi.SetActive(false);

        // ➕ Tambah kepada kiraan haiwan yang sudah dijumpai
        HebatManager.instance.TambahHaiwanJumpa();
    }
}
