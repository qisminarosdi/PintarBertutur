using UnityEngine;

public class RopeCollisionHandler : MonoBehaviour
{
    public ParticleSystem topSparkEffect;   // Sparkle effect for the Top Rope
    public ParticleSystem bottomSparkEffect; // Sparkle effect for the Bottom Rope
    public Transform balloonTransform;      // Reference to the Balloon

    private float balloonStopOffset = 0.1f; // Slight offset to stop the balloon

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Balloon"))
        {
            // Check which rope the balloon touched
            if (gameObject.name == "Top Rope")
            {
                // Stop the balloon from rising
                balloonTransform.position = new Vector3(
                    balloonTransform.position.x,
                    transform.position.y - balloonStopOffset,
                    balloonTransform.position.z
                );

                // Play the top spark effect
                if (topSparkEffect != null)
                {
                    topSparkEffect.Play();
                }
            }
            else if (gameObject.name == "Bottom Rope")
            {
                // Stop the balloon from falling
                balloonTransform.position = new Vector3(
                    balloonTransform.position.x,
                    transform.position.y + balloonStopOffset,
                    balloonTransform.position.z
                );

                // Play the bottom spark effect
                if (bottomSparkEffect != null)
                {
                    bottomSparkEffect.Play();
                }
            }
        }
    }
}
