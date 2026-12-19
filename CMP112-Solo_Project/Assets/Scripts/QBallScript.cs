using Unity.VisualScripting;
using UnityEngine;

public class QBallScript : MonoBehaviour
{
    private Rigidbody2D rb;

    private bool dragging;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition); // Get the mouses position as a vector 2 in the game plane
        float distance = Vector2.Distance(transform.position, mousePos); // get the distance between the mouse and the ball
        Vector2 direction = ((Vector2)transform.position - mousePos).normalized; // Get the direction from the ball to the mouse position

        if (Input.GetMouseButtonDown(0) && distance <= 1) { dragging = true; } // If the player clicks on the ball then start dragging

        if (Input.GetMouseButtonUp(0) && dragging) { HitBall(distance, direction); } // When the player releases click hit the ball
    }

    void FixedUpdate()
    {
        
    }

    // Function for applying hit force to ball
    private void HitBall(float distance, Vector2 direction) 
    {
        dragging = false; // Set dragging to false

        if (distance <= 0.5f) { return; } // Cancel if the mouse is too close to the ball

        rb.linearVelocity = direction * distance; // Set the velocity of the ball to the direction of the mouse with the power based on the drag distance
    }
}
