using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject selectedskin;
    public GameObject Player;
    public GameObject gameOverUI; // Reference to your game over UI (you can add it in the Unity editor)

    private Sprite playersprite;

    void Start()
    {
        playersprite = selectedskin.GetComponent<SpriteRenderer>().sprite;
        Player.GetComponent<SpriteRenderer>().sprite = playersprite;
        if (gameOverUI != null)
        {
            gameOverUI.SetActive(false); // Hide game over UI initially
        }
    }

    // Game Over logic
    public void GameOver()
    {
        // Show the game over UI
        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true);
        }

        // Pause the game
        Time.timeScale = 0f;

        // Additional logic like resetting the score or playing sound can go here
    }

    public void RestartGame()
    {
        // Reset the time scale when restarting the game
        Time.timeScale = 1f;

        // Optionally, reset game state (e.g., reload the scene)
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}
