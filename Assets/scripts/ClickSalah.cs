using UnityEngine;
using System.Collections;

public class ClickSalah : MonoBehaviour
{
    public GameObject xMark;
    public AudioSource salahSound;

    public void OnClickWrong()
    {
        Debug.Log("Klik salah pada background");
        if (salahSound != null) salahSound.Play();

        StartCoroutine(ShowX());
    }

    IEnumerator ShowX()
    {
        xMark.SetActive(true);
        yield return new WaitForSeconds(1.2f);
        xMark.SetActive(false);
    }
}
