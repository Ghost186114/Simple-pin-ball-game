using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Displays the main menu and handles starting the game or quitting the application.
public class MainMenu : MonoBehaviour
{
    [Tooltip("Name of the game scene to load when Play is pressed.")]
    [SerializeField] private string gameSceneName = "Game";

    [SerializeField] private TMP_Text highScoreText;

    // Start is called before the first frame update. It initializes the high score display by retrieving the high score from the HighScore class and formatting it for display.
    private void Start()
    {
        highScoreText.text = $"High Score: {HighScore.Get():N0}";
    }

    // Called by the Play button. Loads the game scene specified by gameSceneName.
    public void PlayGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    // Called by the Quit button. Exits the application. In the Unity Editor, it stops play mode instead of quitting the editor.
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}