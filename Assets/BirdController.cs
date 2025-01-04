using UnityEngine;

public class BirdController : MonoBehaviour
{
    public float flapStrength = 5f;
    public float forwardSpeed = 2f;
    public float rotationFactor = 5f;
    public AudioClip flapSound;
    public AudioClip hitSound;

    private Rigidbody2D rb;
    private AudioSource audioSource;
    private Animator animator;
    private bool isGameOver = false;
    private bool gameStarted = false;
    private float defaultGravityScale;
    private GameManager gameManager; // Reference to the GameManager to handle game over logic

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
        gameManager = FindObjectOfType<GameManager>(); // Find the GameManager in the scene

        if (animator == null)
        {
            Debug.LogError("Animator component not found on the bird!");
        }

        // Store the default gravity scale
        defaultGravityScale = rb.gravityScale;
        rb.gravityScale = 0f; // Disable gravity initially to prevent the bird from falling before the game starts.

        // Ensure the bird is not moving before the game starts.
        rb.linearVelocity = Vector2.zero;
    }

    void Update()
    {
        if (isGameOver || !gameStarted) return; // Stop updates if game is over or not started.

        // Jump when the spacebar is pressed.
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, flapStrength); // Add vertical velocity for jumping.
            animator.SetTrigger("Flap"); // Trigger the flap animation.
            audioSource.PlayOneShot(flapSound); // Play the flap sound.
        }

        // Adjust bird's rotation based on vertical velocity.
        float verticalVelocity = rb.linearVelocity.y;
        float rotationAngle = Mathf.Clamp(verticalVelocity * rotationFactor, -90f, 90f);
        transform.rotation = Quaternion.Euler(0f, 0f, rotationAngle);
    }

    void FixedUpdate()
    {
        if (isGameOver || !gameStarted) return;

        // Constantly move the bird to the right.
        rb.linearVelocity = new Vector2(forwardSpeed, rb.linearVelocity.y); // Ensure the bird keeps moving forward.
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isGameOver)
        {
            audioSource.PlayOneShot(hitSound); // Play the hit sound when colliding.
            isGameOver = true; // Set the game over state

            // Stop the bird's movement
            rb.linearVelocity = Vector2.zero; // Stop the bird's velocity
            rb.angularVelocity = 0f; // Stop any rotation
            rb.constraints = RigidbodyConstraints2D.FreezeAll; // Freeze position and rotation

            // Trigger the game over logic from the GameManager
            gameManager.GameOver();
        }
    }

    public void StartGame()
    {
        if (!gameStarted)
        {
            gameStarted = true;
            rb.gravityScale = defaultGravityScale;
            rb.linearVelocity = new Vector2(forwardSpeed, 0f); // Ensure initial forward movement
        }
    }

    public bool IsGameOver()
    {
        return isGameOver;
    }
}
