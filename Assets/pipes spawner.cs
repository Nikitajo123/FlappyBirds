using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipePrefab;   // The pipe prefab
    public Transform bird;         // Reference to the bird
    public BirdController birdController; // Reference to the BirdController script
    public float spawnInterval = 1.5f;  // Time between spawns
    public float minYGap = -4f;    // Minimum Y position for pipes
    public float maxYGap = 4f;     // Maximum Y position for pipes
    public float spawnDistance = 10f; // Distance ahead of the bird

    private float timeSinceLastSpawn;

    void Start()
    {
        timeSinceLastSpawn = 0f;
    }

    void Update()
    {
        if (birdController.IsGameOver()) return;

        timeSinceLastSpawn += Time.deltaTime;

        if (timeSinceLastSpawn >= spawnInterval)
        {
            SpawnPipe();
            timeSinceLastSpawn = 0f;
        }
    }

    void SpawnPipe()
    {
        float gapYPosition = Random.Range(minYGap, maxYGap); // Random Y position
        Vector3 spawnPosition = new Vector3(bird.position.x + spawnDistance, gapYPosition, 0);
        Instantiate(pipePrefab, spawnPosition, Quaternion.identity);
    }


}
