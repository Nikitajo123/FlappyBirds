using UnityEngine;

public class BirdAnimationController : MonoBehaviour
{
    private Animator animator;

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Toggle between wings up and wings down when space is pressed
            animator.SetTrigger("Flap");
        }
    }
}
