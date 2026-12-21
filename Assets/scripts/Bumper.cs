using UnityEngine;

public class Bumper : MonoBehaviour
{
    [SerializeField] private float kickForce = 8f;
    [SerializeField] private int basePoints = 100;
    [SerializeField] private int maxMultiplier = 3;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Ball"))
        {
            return;
        }

        Rigidbody2D ballBody = collision.rigidbody;

        // An arrow from the bumper's center to the ball, with a length of 1
        Vector2 direction = (ballBody.position - (Vector2)transform.position).normalized;
        ballBody.AddForce(direction * kickForce, ForceMode2D.Impulse);

        // The maximum is excluded for whole numbers, so add 1 to include it
        int multiplier = Random.Range(1, maxMultiplier + 1);
        int points = basePoints * multiplier;

        Debug.Log($"Bumper hit: {points} (x{multiplier})");
    }
}