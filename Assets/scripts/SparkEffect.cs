using UnityEngine;

public class SparkEffect : MonoBehaviour
{
    public ParticleSystem sparkEffect;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Balloon"))
        {
            sparkEffect.Play();
        }
    }
}
