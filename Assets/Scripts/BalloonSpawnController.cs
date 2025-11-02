using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BalloonSpawnController : MonoBehaviour
{
    public GameObject balloonRedPrefab; // Assign the balloon prefab in the Inspector
    public GameObject balloonYellowPrefab; // Assign the balloon prefab in the Inspector
    public GameObject balloonGreenPrefab; // Assign the balloon prefab in the Inspector
    public Transform plank; // Reference to the plank object
    public float spawnInterval = 1.2f; // Time interval between spawns

    private float plankWidth;

    void Start()
    {
        // Get the screen's right edge in world units
        float screenRight = Camera.main.ViewportToWorldPoint(new Vector3(1, 0.5f, Camera.main.nearClipPlane)).x;

        // Get the plant's width
        float plantWidth = GetComponent<SpriteRenderer>().bounds.size.x;

        // Set X so that the right edge aligns exactly with the screen edge
        float plantX = screenRight - (plantWidth / 2f);

        // Get Y just below screen bottom
        float belowScreenY = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 0f, Camera.main.nearClipPlane)).y - 1f;

        // Set position
        transform.position = new Vector3(plantX, belowScreenY, transform.position.z);
        // Get the width of the plank using its collider
        BoxCollider2D plankCollider = plank.GetComponent<BoxCollider2D>();
        if (plankCollider != null)
        {
            plankWidth = plankCollider.size.x * plank.localScale.x;
        }
        else
        {
            Debug.LogError("Plank must have a BoxCollider2D!");
            return;
        }

        // Start spawning balloons
        StartCoroutine(SpawnBalloons());
    }

    IEnumerator SpawnBalloons()
    {
        while (true)
        {
            SpawnBalloon();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnBalloon()
    {
        float lengthToConsider = plankWidth * 0.8f;
        // Generate a random X position along the plank
        float randomX = Random.Range(-lengthToConsider / 2, lengthToConsider / 2);

        // Calculate spawn position (on top of the plank)
        Vector3 spawnPosition = new Vector3(plank.position.x + randomX, plank.position.y, 0f);

        // Select the balloon
        float rand = Random.Range(0f, 1f);

        GameObject selectedBalloon = null;

        if (rand < 0.6f)
        {
            selectedBalloon = balloonRedPrefab;  // 60%
        }
        else if (rand < 0.9f)
        {
            selectedBalloon = balloonYellowPrefab;  // 30%
        }
        else
        {
            selectedBalloon = balloonGreenPrefab;  // 10%
        }
        // Instantiate the balloon
        Instantiate(selectedBalloon, spawnPosition, Quaternion.identity);
    }
}
