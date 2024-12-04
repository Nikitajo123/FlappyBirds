using UnityEngine;

public class ResumeButton : MonoBehaviour
{
    public PauseWindowController pauseWindowController; 

    public void OnResumeButtonClicked()
    {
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
