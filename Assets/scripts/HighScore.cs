using UnityEngine;

public static class HighScore
{
    // Key used to store the high score in PlayerPrefs.
    private const string Key = "HighScore";

    // Indicates whether the last score saved was a new record. This is set when TrySave is called.
    public static bool IsNewRecord { get; private set; }

    // Retrieves the current high score from PlayerPrefs. If no score has been saved yet, it returns 0.
    public static int Get()
    {
        return PlayerPrefs.GetInt(Key, 0);
    }

    // Attempts to save a new score as the high score. If the new score is higher than the current high score, it updates PlayerPrefs and sets IsNewRecord to true. Otherwise, IsNewRecord is set to false.
    public static bool TrySave(int score)
    {
        IsNewRecord = score > Get();

        if (IsNewRecord)
        {
            PlayerPrefs.SetInt(Key, score);
            PlayerPrefs.Save(); // Ensure the new high score is saved to disk immediately.
        }

        return IsNewRecord;
    }
}