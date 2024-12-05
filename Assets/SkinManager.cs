using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class SkinManager : MonoBehaviour
{
    public SpriteRenderer sr;                // SpriteRenderer for the skin.
    public List<Sprite> skins = new List<Sprite>(); // List of available skins.
    private int selectedSkin = 0;            // Currently selected skin index.
    public GameObject playerskin;            // Reference to the player object.
    private Animator animator;               // Animator component on the player.

    public static int SkinIndex = 0;         // Static variable to store the selected skin index.

    void Start()
    {
        animator = playerskin.GetComponent<Animator>();

        if (animator != null)
        {
            animator.enabled = false; // Ensure animations are off by default for selection.
        }

        // Load the selected skin at game start.
        selectedSkin = SkinIndex;
        sr.sprite = skins[selectedSkin];
    }

    public void NextOption()
    {
        selectedSkin = (selectedSkin + 1) % skins.Count; // Loop to the next skin.
        sr.sprite = skins[selectedSkin];
    }

    public void BackOption()
    {
        selectedSkin = (selectedSkin - 1 + skins.Count) % skins.Count; // Loop to the previous skin.
        sr.sprite = skins[selectedSkin];
    }

    public void PlayGame()
    {
        if (animator != null)
        {
            animator.enabled = true;
        }

        if (playerskin.GetComponent<Animator>() != null)
        {
            playerskin.GetComponent<Animator>().enabled = false; // Temporarily disable animations
            Debug.Log("Animator disabled for testing.");
        }

        // Start the game without reloading the scene
        BirdController birdController = playerskin.GetComponent<BirdController>();
        if (birdController != null)
        {
            birdController.StartGame();
        }

        Debug.Log("Game started with selected skin: " + selectedSkin);
    }


}
