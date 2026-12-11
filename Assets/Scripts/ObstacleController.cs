/**************************************************************
* This script is attached to each obstacle in the scene
* Its purpose is to give each obstacle a random size and speed
*
* Ethan
* December 1, 2026 v1.0
**************************************************************/
using UnityEngine;

public class ObstacleController : MonoBehaviour
{
    [Header("Initial Value Options")]
    [Tooltip("The minimum size of an obstacle")]
    [Range(0.4f, 0.6f)]
    [SerializeField] private float minSize = 0.5f;

    [Tooltip("The maximum size of an obstacle")]
    [Range(1.5f, 2.5f)]
    [SerializeField] private float maxSize = 2.0f;

    [Tooltip("The minimum starting speed in units per second")]
    [Min(0.1f)]
    [SerializeField] private float minStartingSpeed = 2.2f;

    [Tooltip("The maximum starting speed in units per second")]
    [Min(0.1f)]
    [SerializeField] private float maxStartingSpeed = 3.4f;

    private const float MinBounceHeight = 10.5f;
    private const float MaxBounceHeight = 12f;
    private const float MinHorizontalSpeed = 1.5f;
    private Rigidbody2D obstacleBody;

    private void Start()
    {
        obstacleBody = GetComponent<Rigidbody2D>();
        float randomSize = Random.Range(minSize, maxSize);
        transform.localScale = new Vector3(randomSize, randomSize, 1f);

        // Start at a diagonal so every obstacle travels across rows and columns.
        float angle = (Random.Range(30f, 60f) + 90f * Random.Range(0, 4)) * Mathf.Deg2Rad;
        Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        float randomSpeed = Random.Range(minStartingSpeed, maxStartingSpeed);
        obstacleBody.linearVelocity = direction * randomSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name != "Border_Bottom")
            return;

        Vector2 velocity = obstacleBody.linearVelocity;
        if (Mathf.Abs(velocity.x) < MinHorizontalSpeed)
            velocity.x = obstacleBody.position.x > 0f ? -MinHorizontalSpeed : MinHorizontalSpeed;

        // Set the launch speed for a bounce that reaches the upper half under gravity.
        float gravity = -Physics2D.gravity.y * obstacleBody.gravityScale;
        float bounceHeight = Random.Range(MinBounceHeight, MaxBounceHeight);
        velocity.y = Mathf.Sqrt(2f * gravity * bounceHeight);
        obstacleBody.linearVelocity = velocity;
    }
}
