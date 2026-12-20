using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;

public class GameBallScript : MonoBehaviour
{
    private Rigidbody2D rb; // Rigidbody references

    private GameObject pocket; // Variable reference to the pocket the ball is falling into

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); // Get rigidbody component
    }

    private void FixedUpdate()
    {
        if (pocket != null) // Check if the ball is in a pockets area
        {
            Vector2 direction = ((Vector2)transform.position - (Vector2)pocket.transform.position).normalized; // Get direction to pocket
            rb.linearVelocity -= direction * 0.01f; // Accelerate towards pocket

            if (pocket.transform.position.y <= transform.position.y + 0.25f && pocket.transform.position.y >= transform.position.y - 0.25f) // If ball is in pocket it will fall in
            {
                transform.localScale *= 0.9f;

                if (pocket.transform.position.y <= transform.position.y + 0.2f && pocket.transform.position.y >= transform.position.y - 0.2f) // If ball is in pocket it will fall in
                {
                    Destroy(this.gameObject);
                }
            }
        }
    }

    // Functions for pocket fall-in
    private void OnTriggerEnter2D(Collider2D other) // Runs when entering a trigger
    {
        if (other.CompareTag("Pockets")) // Check that the trigger entered is a pocket
        {
            pocket = other.gameObject; // Set the active pocket to the one the ball is in
        }
    }

    private void OnTriggerExit2D(Collider2D collision) // Runs when trigger exited
    {
        pocket = null; // Remove current pocket
    }
}
