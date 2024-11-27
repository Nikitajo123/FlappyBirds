using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PauseButtonController : MonoBehaviour
{
    public GameObject pauseWindow;  // Reference to the pause window UI
    public BirdController birdController;  // Reference to the bird controller to pause/resume the game

    void Start()
    {
        // Ensure the pause window is hidden at the start
        if (pauseWindow != null)
        {
            pauseWindow.SetActive(false);
        }
    }

    public void OnPauseButtonClicked()
    {
        // Show the pause window
        if (pauseWindow != null)
        {
            pauseWindow.SetActive(true);
        }
        // Pause the game
        Time.timeScale = 0f;
        birdController.IsGameOver(); // Ensure any other game logic stops running
    }
}
