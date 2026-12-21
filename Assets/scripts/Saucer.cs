using System;
using System.Collections;
using UnityEngine;

public class Saucer : MonoBehaviour
{
    // Event for when multiball is requested. The Vector2 parameters represent the position and force of the new ball.
    public static event Action<Vector2, Vector2> OnMultiballRequested;

    [SerializeField] private int points = 500;
    [SerializeField] private float holdTime = 1.5f;
    [SerializeField] private float ejectForce = 7f;

    [Tooltip("Balls are fired up to this many degrees left or right of straight up.")]
    [SerializeField] private float maxEjectAngle = 35f;

    [Tooltip("Seconds after ejecting before it can catch a ball again.")]
    [SerializeField] private float recaptureDelay = 1f;

    [SerializeField] private AudioClip captureSound;
    [SerializeField] private AudioClip ejectSound;

    private bool isHolding;
    private float lastEjectTime = -10f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Ball")) return;
        if (isHolding || Time.time < lastEjectTime + recaptureDelay) return;

        Rigidbody2D ballBody = other.attachedRigidbody;
        if (ballBody != null)
        {
            StartCoroutine(HoldAndEject(ballBody));
        }
    }

    // Holds the ball for a set time, then ejects it with a force. If this is the only ball on the table, it also requests multiball.
    private IEnumerator HoldAndEject(Rigidbody2D ballBody)
    {
        isHolding = true;
        ScoreEvents.AddPoints(points);
        AudioManager.Play(captureSound);

        // Stop the ball's movement and hold it in place.
        ballBody.linearVelocity = Vector2.zero;
        ballBody.angularVelocity = 0f;
        ballBody.bodyType = RigidbodyType2D.Kinematic;
        ballBody.position = transform.position;

        yield return new WaitForSeconds(holdTime);

        // Eject the ball with a random upward force and reset the holding state.
        lastEjectTime = Time.time;
        isHolding = false;

        if (ballBody == null) yield break;

        ballBody.bodyType = RigidbodyType2D.Dynamic;
        ballBody.AddForce(RandomUpDirection() * ejectForce, ForceMode2D.Impulse);
        AudioManager.Play(ejectSound);

        // If this is the only ball in play, request multiball.
        if (GameManager.BallsInPlay == 1)
        {
            OnMultiballRequested?.Invoke(transform.position, RandomUpDirection() * ejectForce);
        }
    }

    // Generates a random direction vector that is within the specified maximum eject angle from straight up. This is used to give the ball a varied trajectory when ejected.
    private Vector2 RandomUpDirection()
    {
        float angle = UnityEngine.Random.Range(-maxEjectAngle, maxEjectAngle);
        return Quaternion.Euler(0f, 0f, angle) * Vector2.up;
    }
}