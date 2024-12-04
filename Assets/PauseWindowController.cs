using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseWindowController : MonoBehaviour
{
    public GameObject PauseWindow; // Assign the Pause Window GameObject in the Inspector

    private bool isPaused = false;

    void Start()
    {
        // Ensure the pause window is hidden when the game starts
        PauseWindow.SetActive(false);
    }

    void Update()
    {
        // Check if the player presses the pause button (default is Escape key)
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {
        // Show the pause window and stop the game's time
        PauseWindow.SetActive(true);
        Time.timeScale = 0f; // Stops the game
        isPaused = true;
    }

    public void ResumeGame()
    {
        // Hide the pause window and resume the game's time
        PauseWindow.SetActive(false);
        Time.timeScale = 1f; // Resumes the game
        isPaused = false;
    }


public void QuitGame()
    {
        // Optional: Add functionality to quit the game from the pause menu
        Debug.Log("Quitting Game...");
        Application.Quit();
    }

}
