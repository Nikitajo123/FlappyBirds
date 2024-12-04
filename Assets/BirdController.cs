using UnityEngine;

public class BirdController : MonoBehaviour
{
    public float flapStrength = 5f;      // The strength of the bird's flap.
    public float forwardSpeed = 2f;     // Speed at which the bird moves to the right.
    public float rotationFactor = 5f;   // Tilt based on vertical velocity.
    public AudioClip flapSound;         // Sound played when the bird flaps.
    public AudioClip hitSound;          // Sound played when the bird hits something.

    private Rigidbody2D rb;
    private AudioSource audioSource;
    private Animator animator;          // Reference to the Animator component.
    private bool isGameOver = false;    // Tracks if the game is over.

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        animator = GetComponent<Animator>(); // Get the Animator component attached to the bird.

        if (animator == null)
        {
            Debug.LogError("Animator component not found on the bird!");
        }
    }

    void Update()
    {
        if (isGameOver) return; // Stop updates if the game is over.

        // Jump and play the flap animation when the player presses the spacebar.
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, flapStrength); // Add vertical velocity.
            animator.SetTrigger("Flap"); // Trigger the "Flap" animation.
            audioSource.PlayOneShot(flapSound); // Play flap sound.
        }

        // Adjust bird's rotation based on vertical velocity.
        float verticalVelocity = rb.linearVelocity.y;
        float rotationAngle = Mathf.Clamp(verticalVelocity * rotationFactor, -90f, 90f);
        transform.rotation = Quaternion.Euler(0f, 0f, rotationAngle);
    }

    void FixedUpdate()
    {
        if (!isGameOver)
        {
            // Constantly move the bird to the right.
            rb.linearVelocity = new Vector2(forwardSpeed, rb.linearVelocity.y);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isGameOver)
        {
            audioSource.PlayOneShot(hitSound); // Play the hit sound when colliding.
            isGameOver = true; // Set game over when the bird collides with something.
        }
    }

    public bool IsGameOver()
    {
        return isGameOver;
    }
}
