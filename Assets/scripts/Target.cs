using System;
using UnityEngine;

public class Target : MonoBehaviour
{
    // Event that is triggered when the target is hit and lit. The Target parameter allows subscribers to know which target was hit.
    public event Action<Target> OnLit;

    [Tooltip("Points for every hit.")]
    [SerializeField] private int points = 100;

    [SerializeField] private AudioClip hitSound;

    [SerializeField] private Color unlitColour = new Color(0.3f, 0.3f, 0.35f);
    [SerializeField] private Color litColour = new Color(1f, 0.6f, 0.1f);

    // Indicates whether the target is currently lit. This property is read-only from outside the class, but can be set internally.
    public bool IsLit { get; private set; }

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        SetLit(false);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Ball")) return;

        ScoreEvents.AddPoints(points);
        AudioManager.Play(hitSound);

        // If the target is not already lit, light it up and invoke the OnLit event.
        {
            SetLit(true);
            OnLit?.Invoke(this);
        }
    }

    // Sets the lit state of the target and updates its color accordingly. If lit is true, the target will display the lit color; otherwise, it will display the unlit color.
    public void SetLit(bool lit)
    {
        IsLit = lit;
        spriteRenderer.color = lit ? litColour : unlitColour;
    }
}