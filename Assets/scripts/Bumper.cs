using UnityEngine;

public class Bumper : MonoBehaviour
{
    [SerializeField] private float kickForce = 8f;
    [SerializeField] private int basePoints = 100;
    [SerializeField] private int maxMultiplier = 3;
    [SerializeField] private AudioClip hitSound;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Ball"))
        {
            return;
        }

        Rigidbody2D ballBody = collision.rigidbody;

        // Calculate the direction from the bumper to the ball and apply an impulse force
        Vector2 direction = (ballBody.position - (Vector2)transform.position).normalized;
        ballBody.AddForce(direction * kickForce, ForceMode2D.Impulse);

        // Calculate points with a random multiplier
        int multiplier = Random.Range(1, maxMultiplier + 1);
        int points = basePoints * multiplier;

        Debug.Log($"Bumper hit: {points} (x{multiplier})");
        ScoreEvents.AddPoints(points);
        AudioManager.Play(hitSound);
    }
}