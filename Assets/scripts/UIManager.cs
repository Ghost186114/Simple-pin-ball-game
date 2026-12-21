using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Shows the score, lives and Game Over screen. It only listens to the GameManager's events and never changes game state itself.
public class UIManager : MonoBehaviour
{
    [Header("In-game HUD")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text livesText;

    [Header("Game Over")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text finalScoreText;

    [Tooltip("Shows 'NEW HIGH SCORE!' or the current best.")]
    [SerializeField] private TMP_Text highScoreText;

    [Header("Scenes")]
    [Tooltip("Name of the main menu scene.")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    // Awake is called before any Start methods. It ensures the Game Over panel is hidden at the start of the game.
    private void Awake()
    {
        gameOverPanel.SetActive(false);
    }

    // Start listening to GameManager events when enabled, so we can update the UI accordingly.
    private void OnEnable()
    {
        GameManager.OnScoreChanged += UpdateScore;
        GameManager.OnLivesChanged += UpdateLives;
        GameManager.OnGameOver += ShowGameOver;
    }

    private void OnDisable()
    {
        GameManager.OnScoreChanged -= UpdateScore;
        GameManager.OnLivesChanged -= UpdateLives;
        GameManager.OnGameOver -= ShowGameOver;
    }

    // Updates the score text when the score changes.
    private void UpdateScore(int score)
    {
        scoreText.text = $"Score: {score:N0}";
    }

    private void UpdateLives(int lives)
    {
        livesText.text = $"Lives: {lives}";
    }

    private void ShowGameOver(int finalScore)
    {
        gameOverPanel.SetActive(true);
        finalScoreText.text = $"Final Score: {finalScore:N0}";

        if (HighScore.IsNewRecord)
        {
            highScoreText.text = "NEW HIGH SCORE!";
        }
        else
        {
            highScoreText.text = $"Best: {HighScore.Get():N0}";
        }
    }

    // Reloads the current scene to restart the game when the Restart button is clicked.
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Called by the Main Menu button.
    public void GoToMainMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }
}