using UnityEngine;

// This script handles the behavior of the ball in the pinball game, specifically playing a sound when it hits walls based on the impact speed.
public class Ball : MonoBehaviour
{
    [SerializeField] private AudioClip wallHitSound;

    [Tooltip("Which layers count as walls.")]
    [SerializeField] private LayerMask wallLayers;

    [Tooltip("Hits slower than this are silent (stops buzzing while rolling).")]
    [SerializeField] private float minImpactSpeed = 0.5f;

    [Tooltip("Hits at this speed or faster play at full volume.")]
    [SerializeField] private float maxImpactSpeed = 15f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if the collision is with a wall by using the wallLayers LayerMask. This is done by checking if the layer of the collided object is included in the wallLayers mask.
        bool hitWall = (wallLayers.value & (1 << collision.gameObject.layer)) != 0;
        if (!hitWall) return;

        // Calculate the impact speed from the collision's relative velocity. If the impact speed is below the minimum threshold, no sound is played to avoid unnecessary noise from slow collisions.
        float impactSpeed = collision.relativeVelocity.magnitude;
        if (impactSpeed < minImpactSpeed) return;

        // Calculate the volume based on the impact speed, clamping it between 0 and 1. This ensures that hits at or above maxImpactSpeed play at full volume, while slower hits are quieter.
        float volume = Mathf.Clamp01(impactSpeed / maxImpactSpeed);
        AudioManager.Play(wallHitSound, volume);
    }
}