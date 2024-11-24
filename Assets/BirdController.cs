using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BirdController : MonoBehaviour
{
    public float flapStrength = 5f;
    public float rotationFactor = 5f;  
    private Rigidbody2D rb;

    public AudioClip flapSound;  
    private AudioSource audioSource;  

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();  
    }

    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.linearVelocity = Vector2.up * flapStrength;  

            audioSource.PlayOneShot(flapSound);  
        }

        
        float verticalVelocity = rb.linearVelocity.y;
        float rotationAngle = Mathf.Clamp(verticalVelocity * rotationFactor, -90f, 90f);  
        transform.rotation = Quaternion.Euler(0f, 0f, rotationAngle);
    }
}
