using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Keeps track of the player's lives and respawns the ball when it falls into the drain.
public class GameManager : MonoBehaviour
{
    // Events for when the score, lives, or game over state changes. The int parameter represents the new value.
    public static event Action<int> OnScoreChanged;
    public static event Action<int> OnLivesChanged;
    public static event Action<int> OnGameOver;

    public static int BallsInPlay { get; private set; } = 1; // Tracks the number of balls currently in play. Starts at 1 since the game begins with one ball.]


    [Header("References")]
    [Tooltip("The ball's Rigidbody2D.")]
    [SerializeField] private Rigidbody2D ball;

    [Tooltip("Where the ball reappears, just above the plunger.")]
    [SerializeField] private Transform spawnPoint;

    [Tooltip("Ball prefab used to spawn extra balls for multiball.")]
    [SerializeField] private Rigidbody2D ballPrefab;

    [Header("Settings")]
    [Tooltip("How many balls the player gets.")]
    [SerializeField] private int startingLives = 3;

    [Tooltip("Seconds to wait before the ball reappears.")]
    [SerializeField] private float respawnDelay = 1f;

    // The player's current lives and score.
    private int lives;
    private int score;

    private readonly List<Rigidbody2D> balls = new List<Rigidbody2D>();

    // Start listening to events when enabled, so we can respond to scoring and ball drains.
    private void OnEnable()
    {
        Drain.OnBallDrained += HandleBallDrained;
        ScoreEvents.OnPointsScored += AddScore;
        Saucer.OnMultiballRequested += SpawnExtraBall;
    }

    // Stop listening to events when disabled, so we don't respond to scoring and ball drains when the game is not active.
    private void OnDisable()
    {
        Drain.OnBallDrained -= HandleBallDrained;
        ScoreEvents.OnPointsScored -= AddScore;
        Saucer.OnMultiballRequested -= SpawnExtraBall;
    }

    // Initialize the game state when the game starts.
    private void Start()
    {
        //Make sure a new game never starts frozen.
        Time.timeScale = 1f;

        lives = startingLives;
        score = 0;

        balls.Clear();
        balls.Add(ball); // Add the initial ball to the list of balls in play.
        BallsInPlay = balls.Count;

        OnScoreChanged?.Invoke(score);
        OnLivesChanged?.Invoke(lives);
    }

    // Adds points to the player's score and invokes the OnScoreChanged event.
    private void AddScore(int points)
    {
        // If the player has no lives left, don't add points.
        if (lives <= 0) return;

        score += points;
        OnScoreChanged?.Invoke(score);
    }

    // Spawns an extra ball from the prefab and launches it for multiball.
    private void SpawnExtraBall(Vector2 position, Vector2 impulse)
    {
        Rigidbody2D extraBall = Instantiate(ballPrefab, position, Quaternion.identity);
        extraBall.AddForce(impulse, ForceMode2D.Impulse);

        balls.Add(extraBall);
        BallsInPlay = balls.Count;
        Debug.Log("Multiball!");
    }

    // Handles the ball being drained by decrementing lives, invoking the OnLivesChanged event, and respawning the ball or ending the game if no lives remain.
    private void HandleBallDrained(Rigidbody2D drainedBall)
    {
        // During multiball, losing a ball costs no life, so just remove it.
        if (balls.Count > 1)
        {
            balls.Remove(drainedBall);
            BallsInPlay = balls.Count;

            // If the main ball drained, another ball becomes the main ball.
            if (drainedBall == ball)
            {
                ball = balls[0];
            }

            Destroy(drainedBall.gameObject);
            return;
        }

        lives--;
        OnLivesChanged?.Invoke(lives);
        Debug.Log($"Ball drained! Lives left: {lives}");

        if (lives > 0)
        {
            StartCoroutine(Respawn());
        }
        else
        {
            // Disable physics on the ball so it doesn't interact with anything after the game is over.
            ball.simulated = false;
            Debug.Log("Game Over");
            HighScore.TrySave(score); // Save the score if it's a new high score
            OnGameOver?.Invoke(score); // Invoke the OnGameOver event with the final score
        }
    }

    // Coroutine to respawn the ball after a delay, resetting its position and velocity.
    private IEnumerator Respawn()
    {
        // Disable physics on the ball so it doesn't interact with anything while waiting to respawn.
        ball.simulated = false;

        yield return new WaitForSeconds(respawnDelay);

        // Reset the ball's position and velocity to the spawn point.
        ball.transform.position = spawnPoint.position;
        ball.linearVelocity = Vector2.zero;
        ball.angularVelocity = 0f;

        // Re-enable physics on the ball so it can interact with the game world again.
        ball.simulated = true;
    }
}