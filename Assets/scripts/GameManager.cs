using System.Collections;
using UnityEngine;

// Keeps track of the player's lives and respawns the ball when it falls into the drain.
public class GameManager : MonoBehaviour
{
    [Header("References")]
    [Tooltip("The ball's Rigidbody2D.")]
    [SerializeField] private Rigidbody2D ball;

    [Tooltip("Where the ball reappears, just above the plunger.")]
    [SerializeField] private Transform spawnPoint;

    [Header("Settings")]
    [Tooltip("How many balls the player gets.")]
    [SerializeField] private int startingLives = 3;

    [Tooltip("Seconds to wait before the ball reappears.")]
    [SerializeField] private float respawnDelay = 1f;

    // Current lives Private so only the GameManager can change it.
    private int lives;

    // Set up lives at the start of the game.
    private void Start()
    {
        lives = startingLives;
    }

    // Start listening for the drain event when this object is enabled.
    private void OnEnable()
    {
        Drain.OnBallDrained += HandleBallDrained;
    }

    // Stop listening when disabled, otherwise the event keeps a reference to a destroyed object and causes errors.
    private void OnDisable()
    {
        Drain.OnBallDrained -= HandleBallDrained;
    }

    // Runs every time the ball falls into the drain.
    private void HandleBallDrained()
    {
        lives--;
        Debug.Log($"Ball drained! Lives left: {lives}");

        if (lives > 0)
        {
            StartCoroutine(Respawn());
        }
        else
        {
            // Switch the ball's physics off so it stays out of play.
            ball.simulated = false;
            Debug.Log("Game Over");
        }
    }

    // waits then puts the ball back on the plunger.
    private IEnumerator Respawn()
    {
        // Physics off straight away so the ball can't trigger the drain twice.
        ball.simulated = false;

        yield return new WaitForSeconds(respawnDelay);

        // Move the ball to the spawn point and remove any leftover movement.
        ball.transform.position = spawnPoint.position;
        ball.linearVelocity = Vector2.zero;
        ball.angularVelocity = 0f;

        // Physics back on so it settles onto the plunger.
        ball.simulated = true;
    }
}