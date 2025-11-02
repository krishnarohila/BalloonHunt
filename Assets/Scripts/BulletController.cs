using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletController : MonoBehaviour
{

    public GameObject targetRed;
    public GameObject targetYellow;
    public GameObject targetGreen;
    public GameManager gameManager;

    private Rigidbody2D rb;
    private Vector3 movingVelocity;

    private bool hasHitBalloon;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        movingVelocity = rb.velocity;

        // Find the Gamemanager to use it's score increment function
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        // Determine if the bullet has hit a balloon
        hasHitBalloon = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (hasHitBalloon)
        {
            Destroy(gameObject);
        }
        float rightBorder = Camera.main.ViewportToWorldPoint(new Vector3(1, 0.5f, 0)).x;
        if (transform.position.x > rightBorder)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name.StartsWith(targetRed.name))
        {
            // Destroy the balloon that was burst
            hasHitBalloon = true;
            gameManager.IncrementScore(1f);
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.name.StartsWith(targetYellow.name))
        {
            // Destroy the balloon that was burst
            hasHitBalloon = true;
            gameManager.IncrementScore(2f);
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.name.StartsWith(targetGreen.name))
        {
            // Destroy the balloon that was burst
            hasHitBalloon = true;
            gameManager.IncrementScore(3f);
            Destroy(collision.gameObject);
        }
    }
}