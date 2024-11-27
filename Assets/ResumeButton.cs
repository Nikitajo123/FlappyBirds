using UnityEngine;
using UnityEngine.UI;

public class PauseWindowController : MonoBehaviour
{
    public GameObject pauseWindow;  // Reference to the pause window UI

    public void OnResumeButtonClicked()
    {
        // Hide the pause window
        if (pauseWindow != null)
        {
            pauseWindow.SetActive(false);
        }
        // Resume the game
        Time.timeScale = 1f;
    }
}
