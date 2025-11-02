using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BalloonController : MonoBehaviour
{
    // public float speed = 2f; // Speed of upward movement

    private float screenTop;
    private float speed;
    public GameManager gameManager;

    void Start()
    {
        // Find the Gamemanager to use it's score increment function
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        // Get the top limit of the screen
        screenTop = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 1f, Camera.main.nearClipPlane)).y;
        speed = Random.Range(4, 6);
    }

    void Update()
    {
        // Random speed for balloon floating up
        // Move the balloon upwards
        transform.position += Vector3.up * speed * Time.deltaTime;

        // Destroy the balloon if it moves off the top of the screen
        if (transform.position.y > screenTop)
        {
            Destroy(gameObject);
            gameManager.DecrementBalloonLife();
        }
    }
}
