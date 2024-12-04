using UnityEngine;

public class BirdController : MonoBehaviour
{
    public float flapStrength = 5f;      // The strength of the bird's flap.
    public float forwardSpeed = 2f;     // Speed at which the bird moves to the right.
    public float rotationFactor = 5f;   // Tilt based on vertical velocity.

    private Rigidbody2D rb;
    private AudioSource audioSource;    // Audio source for sound effects.
    private bool isGameOver = false;    // Tracks if the game is over.

    public AudioClip flapSound;         // Sound played when the bird flaps.

    private Animator animator;          // Animator for the bird's animations.

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();  // Get the Animator component attached to the bird.
    }

    void Update()
    {
        if (isGameOver) return; // Stop updates if the game is over.

        // Jump when the player presses the spacebar.
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, flapStrength); // Add vertical velocity.
            audioSource.PlayOneShot(flapSound);                    // Play flap sound.

            animator.SetTrigger("Flap");  // Trigger the flap animation only when space is pressed.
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
        isGameOver = true; // Set game over when the bird collides with something.
    }

    public bool IsGameOver()
    {
        return isGameOver;
    }
}
