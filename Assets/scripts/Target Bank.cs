using UnityEngine;

public class TargetBank : MonoBehaviour
{
    [SerializeField] private Target[] targets;

    [Tooltip("Bonus for the first completion. Multiplied by how many times it's been completed.")]
    [SerializeField] private int bonusPoints = 1000;

    [Tooltip("Seconds the targets stay lit before resetting.")]
    [SerializeField] private float resetDelay = 1f;

    [SerializeField] private AudioClip completeSound;

    private int timesCompleted;

    // Start is called before the first frame update. It initializes the completion count and ensures all targets are unlit at the start of the game.
    private void OnEnable()
    {
        foreach (Target target in targets)
        {
            target.OnLit += HandleTargetLit;
        }
    }

    // Unsubscribe from the OnLit event when the TargetBank is disabled to prevent memory leaks and unintended behavior.
    private void OnDisable()
    {
        foreach (Target target in targets)
        {
            target.OnLit -= HandleTargetLit;
        }
    }

    // Handles the event when a target is lit. It checks if all targets in the bank are lit, and if so, awards bonus points, plays a sound, and schedules a reset of the targets after a delay.
    private void HandleTargetLit(Target litTarget)
    {
        foreach (Target target in targets)
        {
            if (!target.IsLit) return; // at least one is still unlit
        }

        timesCompleted++;
        int bonus = bonusPoints * timesCompleted;
        ScoreEvents.AddPoints(bonus);
        AudioManager.Play(completeSound);
        Debug.Log($"Target bank complete! Bonus +{bonus}");

        Invoke(nameof(ResetTargets), resetDelay);
    }

    // Resets all targets in the bank to their unlit state. This method is called after a delay when all targets have been lit.
    private void ResetTargets()
    {
        foreach (Target target in targets)
        {
            target.SetLit(false);
        }
    }
}