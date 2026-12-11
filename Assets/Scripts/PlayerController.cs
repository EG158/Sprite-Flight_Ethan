/**************************************************************
* This script is attached to the player.
* It steers the ship toward the mouse while the left button is
* held and spawns an explosion when the ship hits something.
*
* Ethan
* December 8, 2026 v1.0
**************************************************************/
using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float thrustForce = 2.5f;
    [SerializeField] private GameObject explosionEffect;

    private Rigidbody2D playerRB;
    private AudioSource audioSource;
    private Vector2 thrustDirection;
    private bool isDestroyed;
    private bool hasThrust;

    public event Action FirstThrust;

    private void Start()
    {
        playerRB = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        MovePlayerToMouse();
    }

    private void FixedUpdate()
    {
        if (isDestroyed || thrustDirection == Vector2.zero)
            return;

        playerRB.AddForce(thrustDirection * thrustForce);
        if (!hasThrust)
        {
            hasThrust = true;
            FirstThrust?.Invoke();
        }
    }

    private void MovePlayerToMouse()
    {
        thrustDirection = Vector2.zero;
        Mouse mouse = Mouse.current;
        if (mouse == null || !mouse.leftButton.isPressed)
        {
            if (audioSource.isPlaying)
                audioSource.Stop();

            return;
        }

        Camera gameCamera = Camera.main;
        if (gameCamera == null)
            return;

        if (!audioSource.isPlaying)
            audioSource.Play();

        // Calculate the direction on the ship's plane.
        Vector3 mousePosition = mouse.position.ReadValue();
        mousePosition.z = gameCamera.WorldToScreenPoint(transform.position).z;
        Vector3 target = gameCamera.ScreenToWorldPoint(mousePosition);
        thrustDirection = ((Vector2)(target - transform.position)).normalized;

        // Face the cursor while applying thrust on the physics timestep.
        if (thrustDirection != Vector2.zero)
            transform.up = thrustDirection;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDestroyed)
            return;

        isDestroyed = true;
        GameManager.gameOver = true;
        if (explosionEffect != null)
            Instantiate(explosionEffect, transform.position, transform.rotation);

        Destroy(gameObject);
    }
}
