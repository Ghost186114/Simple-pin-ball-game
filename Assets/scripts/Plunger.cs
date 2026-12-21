using UnityEngine;
using UnityEngine.InputSystem;

public class Plunger : MonoBehaviour
{
    [SerializeField] private InputAction launchAction;
    [SerializeField] private float minForce = 8f;
    [SerializeField] private float maxForce = 26f;
    [SerializeField] private float chargeTime = 1f;
    [SerializeField, Range(0f, 0.2f)] private float variance = 0.05f;
    [SerializeField] private AudioClip launchSound;

    private Rigidbody2D ballOnPlunger;
    private float charge;

    private void OnEnable()
    {
        launchAction.Enable();
    }

    private void OnDisable()
    {
        launchAction.Disable();
    }

    private void Update()
    {
        // Ignore input while the game is paused.
        if (PauseMenu.IsPaused) return;


        if (launchAction.IsPressed())
        {
            // Fill from 0 to 1 over chargeTime seconds
            charge = Mathf.Clamp01(charge + Time.deltaTime / chargeTime);
        }

        if (launchAction.WasReleasedThisFrame())
        {
            if (ballOnPlunger != null)
            {
                float force = Mathf.Lerp(minForce, maxForce, charge);
                force *= Random.Range(1f - variance, 1f + variance);
                ballOnPlunger.AddForce(Vector2.up * force, ForceMode2D.Impulse);
                AudioManager.Play(launchSound);
            }

            charge = 0f;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            ballOnPlunger = collision.rigidbody;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            ballOnPlunger = null;
        }
    }
}