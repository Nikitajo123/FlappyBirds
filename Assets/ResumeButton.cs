using UnityEngine;

public class ResumeButton : MonoBehaviour
{
    public PauseWindowController pauseWindowController; 

    public void OnResumeButtonClicked()
    {
        // Called when the Resume button is clicked
        if (pauseWindowController != null)
        {
            pauseWindowController.ResumeGame();
        }
        else
        {
            Debug.LogWarning("PauseWindowController reference is missing!");
        }
    }

}
