using UnityEngine;

public class BalloonMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float maxRiseSpeed = 5f;
    public float fallSpeed = 1f;
    public float floatiness = 0.5f; // Higher = more floaty physics

    [Header("Boundaries")]
    public Transform topRope;
    public Transform bottomRope;

    private Rigidbody2D rb;
    private float topBoundary;
    private float bottomBoundary;
    private float currentVelocity;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        topBoundary = topRope.position.y;
        bottomBoundary = bottomRope.position.y;
    }

    void FixedUpdate()
    {
        // Calculate target speed based on volume
        float targetSpeed = MicrophoneController.CurrentVolume * maxRiseSpeed;

        // Apply floaty physics using SmoothDamp
        float newY = Mathf.SmoothDamp(
            rb.position.y,
            rb.position.y + targetSpeed * Time.fixedDeltaTime,
            ref currentVelocity,
            floatiness
        );

        // Apply boundaries
        newY = Mathf.Clamp(newY, bottomBoundary, topBoundary);

        // Always apply gentle downward force
        if (MicrophoneController.CurrentVolume <= 0)
        {
            newY -= fallSpeed * Time.fixedDeltaTime;
        }

        rb.MovePosition(new Vector2(rb.position.x, newY));
    }

    void OnDrawGizmos()
    {
        if (topRope && bottomRope)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(
                new Vector2(-10, topBoundary),
                new Vector2(10, topBoundary)
            );
            Gizmos.DrawLine(
                new Vector2(-10, bottomBoundary),
                new Vector2(10, bottomBoundary)
            );
        }
    }
}