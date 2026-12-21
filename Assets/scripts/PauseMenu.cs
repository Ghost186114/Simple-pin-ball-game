using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    // Tracks whether the game is currently paused. This is a static property so other scripts can check the pause state without needing a reference to the PauseMenu instance.
    public static bool IsPaused { get; private set; }

    [Tooltip("Keys/buttons that toggle pause. Add Escape and Gamepad Start.")]
    [SerializeField] private InputAction pauseAction;

    [Tooltip("The panel shown while paused.")]
    [SerializeField] private GameObject pausePanel;

    [Tooltip("Button selected when the menu opens, so controllers can navigate it.")]
    [SerializeField] private GameObject firstSelected;

    [Tooltip("Name of the main menu scene.")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    // Tracks whether the game is over, so we don't allow pausing after the game ends.
    private bool isGameOver;

    // Awake is called when the script instance is being loaded. It initializes the pause state and ensures the pause panel is hidden at the start of the game.
    private void Awake()
    {
        IsPaused = false;
        pausePanel.SetActive(false);
    }

    // Start listening to the pause action and GameManager events when enabled, so we can pause/resume the game and handle game over state.
    private void OnEnable()
    {
        pauseAction.Enable();
        GameManager.OnGameOver += HandleGameOver;
    }

    // Stop listening to the pause action and GameManager events when disabled, so we don't respond to input or game over events when the menu is not active.
    private void OnDisable()
    {
        pauseAction.Disable();
        GameManager.OnGameOver -= HandleGameOver;
    }

    // OnDestroy is called when the MonoBehaviour will be destroyed. It resets the time scale and pause state to ensure the game is not left in a paused state when the object is destroyed.
    private void OnDestroy()
    {
        Time.timeScale = 1f;
        IsPaused = false;
    }

    // Update is called once per frame. It checks for pause input and toggles the pause state accordingly, but only if the game is not over.
    private void Update()
    {
        if (isGameOver) return;

        if (pauseAction.WasPressedThisFrame())
        {
            if (IsPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    // Pauses the game by setting the time scale to 0, showing the pause panel, and highlighting the first button for controller navigation.
    private void Pause()
    {
        IsPaused = true;
        Time.timeScale = 0f;
        pausePanel.SetActive(true);

        // Highlight the first button so controllers can navigate the menu immediately.
        EventSystem.current.SetSelectedGameObject(firstSelected);
    }

    // Resumes the game by setting the time scale back to 1, hiding the pause panel, and deselecting any UI elements to prevent accidental input.
    public void Resume()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        pausePanel.SetActive(false);

        // Deselect any UI elements to prevent accidental input when the menu closes.
        EventSystem.current.SetSelectedGameObject(null);
    }

    // Restarts the current scene by resetting the time scale and loading the active scene again. This is called when the player chooses to restart from the pause menu.
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Loads the main menu scene by resetting the time scale and loading the specified main menu scene. This is called when the player chooses to return to the main menu from the pause menu.
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    // Handles the game over event by setting the isGameOver flag to true. This prevents the player from pausing the game after it has ended.s
    private void HandleGameOver(int finalScore)
    {
        isGameOver = true;
    }
}