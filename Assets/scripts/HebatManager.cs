using UnityEngine;
using System.Collections;

public class HebatManager : MonoBehaviour
{
    public static HebatManager instance;

    public GameObject hebatBoard;
    public GameObject buttonReplay;
    public GameObject buttonNext;
    public AudioSource hebatSound;

    public int jumlahHaiwan = 6;
    private int jumlahDijumpai = 0;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    public void TambahHaiwanJumpa()
    {
        jumlahDijumpai++;
        Debug.Log("Haiwan dijumpai: " + jumlahDijumpai);

        if (jumlahDijumpai >= jumlahHaiwan)
        {
            // Tunggu 2 saat sebelum paparkan hebatBoard
            StartCoroutine(TunjukHebatDenganDelay());
        }
    }

    IEnumerator TunjukHebatDenganDelay()
    {
        yield return new WaitForSeconds(2f); // Tunggu 2 saat

        // Mainkan bunyi jika diset
        if (hebatSound != null)
        {
            hebatSound.Play();
        }

        // Tunjukkan papan hebat dan butang
        hebatBoard.SetActive(true);
        buttonReplay.SetActive(true);
        buttonNext.SetActive(true);
    }
}
