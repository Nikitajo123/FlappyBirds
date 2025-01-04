using UnityEngine;
using System.Collections.Generic;

public class SkinManager : MonoBehaviour
{
    public SpriteRenderer sr;                // SpriteRenderer for the skin.
    public List<Sprite> skins = new List<Sprite>(); // List of available skins.
    private int selectedSkin = 0;            // Currently selected skin index.
    public GameObject playerskin;            // Reference to the player object.
    private Animator animator;               // Animator component on the player.

    public static int SkinIndex = 0;         // Static variable to store the selected skin index.

    // Individual button references
    public GameObject nextButton;
    public GameObject backButton;
    public GameObject playButton;
    public GameObject glowButton;
    public GameObject panelToHide;
    public GameObject izberi;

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

        // Disable the buttons
        if (nextButton != null) nextButton.SetActive(false);
        if (backButton != null) backButton.SetActive(false);
        if (playButton != null) playButton.SetActive(false);
        if (glowButton != null) glowButton.SetActive(false);
        if (panelToHide != null) panelToHide.SetActive(false);
        if (izberi != null) izberi.SetActive(false);

        // Start the game without reloading the scene
        BirdController birdController = playerskin.GetComponent<BirdController>();
        if (birdController != null)
        {
            birdController.StartGame();
        }

        // Enable pipe spawning
        PipeSpawner pipeSpawner = FindObjectOfType<PipeSpawner>();
        if (pipeSpawner != null)
        {
            pipeSpawner.isGameStarted = true;
        }

        Debug.Log("Game started with selected skin: " + selectedSkin);
    }

}
