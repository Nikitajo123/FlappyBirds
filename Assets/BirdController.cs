using UnityEngine;
using UnityEngine.Events;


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
    private GameManager gameManager;

    public UnityEvent onGameOver; // Event for game over

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
        gameManager = FindObjectOfType<GameManager>();

        if (animator == null)
        {
            Debug.LogError("Animator component not found on the bird!");
        }

        defaultGravityScale = rb.gravityScale;
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;

        // Initialize the onGameOver event
        onGameOver = new UnityEvent();
    }

    void Update()
    {
        if (isGameOver || !gameStarted) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, flapStrength);
            animator.SetTrigger("Flap");
            audioSource.PlayOneShot(flapSound);
        }

        float verticalVelocity = rb.linearVelocity.y;
        float rotationAngle = Mathf.Clamp(verticalVelocity * rotationFactor, -90f, 90f);
        transform.rotation = Quaternion.Euler(0f, 0f, rotationAngle);
    }

    void FixedUpdate()
    {
        if (isGameOver || !gameStarted) return;

        rb.linearVelocity = new Vector2(forwardSpeed, rb.linearVelocity.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isGameOver)
        {
            audioSource.PlayOneShot(hitSound);
            isGameOver = true;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeAll;

            onGameOver?.Invoke(); // Trigger the onGameOver event
            gameManager.GameOver();
        }
    }

    public void StartGame()
    {
        if (!gameStarted)
        {
            gameStarted = true;
            rb.gravityScale = defaultGravityScale;
            rb.linearVelocity = new Vector2(forwardSpeed, 0f);
        }
    }

    public bool IsGameOver()
    {
        return isGameOver;
    }

    public bool HasStarted()
    {
        return gameStarted;
    }
}
