using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunController : MonoBehaviour
{
    public GameObject bullet;
    public float launchForce;
    public Transform shotPoint;
    public GameManager gameManager;
    public RectTransform topPanel;

      private float touchStartTime;

    private float screenTop;
    private float screenTopY;
    private float screenBottom;
    private bool isDragging = false;
    private float gunPadding = 2f;
    private float lastShotTime;
    public float shotCooldown = 0.4f;

    // Start is called before the first frame update
    void Start()
    {
        if (Input.touchSupported) {
            gunPadding = 3.5f;
        }
        // lastShotTime = Time.time;
        float leftBorder = Camera.main.ViewportToWorldPoint(new Vector3(0, 0.5f, 0)).x;
        transform.position = new Vector3(leftBorder + gunPadding, transform.position.y, transform.position.z);

        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        // Get the camera's top limit in world coordinates
        Vector3 screenTop = topPanel.position - new Vector3(0, topPanel.rect.height / 2, 0);
        screenTopY = Camera.main.ScreenToWorldPoint(screenTop).y;
        // screenTop = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 1f, Camera.main.nearClipPlane)).y;

        // Get the camera's bottom limit in world coordinates
        screenBottom = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 0f, Camera.main.nearClipPlane)).y;

    }

    // Update is called once per frame
    void Update()
    {
        if (gameManager.isGamePaused)
        {
            return;
        }
        if (Time.time - lastShotTime >= shotCooldown) {
            // lastShotTime = Time.time;
            if (Input.touchSupported) {
                HandleTouchInput();
            }
            else {
                HandleMouseInput(); // Fallback
            }
        }

    }

    void HandleMouseInput() {
         // Move based on mouse Y position
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0f));
        MoveGun(mouseWorldPos);

        // Shoot bullet on mouse click
        if (Input.GetMouseButtonDown(0))
        {
            lastShotTime = Time.time;
            ShootBullet();
        }
    }

    void HandleTouchInput() {
         // Handle touch input
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            // First touch for dragging OR tapping
            if (touch.phase == TouchPhase.Began)
            {
                isDragging = false;  // Reset dragging
                touchStartTime = Time.time; // Store the time touch started
            }
            else if (touch.phase == TouchPhase.Moved)
            {
                // Move the gun with the first touch (drag)
                isDragging = true;
                Vector3 touchWorldPosition = Camera.main.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, Camera.main.nearClipPlane));
                MoveGun(touchWorldPosition);
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                if (!isDragging && (Time.time - touchStartTime) < 0.2f)
                {
                    // If it was a short tap and not a drag, shoot bullet
                    lastShotTime = Time.time;
                    ShootBullet();
                }
                isDragging = false; // Reset dragging when the touch ends
            }

            // Handle second touch for shooting
            if (Input.touchCount > 1)
            {
                Touch secondTouch = Input.GetTouch(1);
                if (secondTouch.phase == TouchPhase.Began)
                {
                    lastShotTime = Time.time;
                    ShootBullet();
                }
            }
        }
        // Handle mouse input (only if no touches are detected)
        else
        {
            Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, Camera.main.nearClipPlane));
            MoveGun(mouseWorldPosition);
            // Shoot bullet if there is a click
            if (Input.GetMouseButtonDown(0))
            {
                lastShotTime = Time.time;
                ShootBullet();
            }
        }
    }

    void ShootBullet()
    {
            GameObject newBullet = Instantiate(bullet, shotPoint.position, shotPoint.rotation);
            newBullet.GetComponent<Rigidbody2D>().velocity = transform.right * launchForce;
    }

    private void MoveGun(Vector3 inputPosition)
    {
        // Clamp the gun's Y position to stay within the screen limits
        float newPositionY = Mathf.Clamp(inputPosition.y, screenBottom + 0.5f, screenTopY - 1f);
        transform.position = new Vector3(transform.position.x, newPositionY, transform.position.z);
    }
}
