using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;

public class GameBallScript : MonoBehaviour
{
    // Component references
    private Rigidbody2D rb; // Rigidbody reference
    private AudioSource audioS; // Reference to the audio source component

    private GameObject pocket; // Variable reference to the pocket the ball is falling into

    public GameControllerScript GameController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); // Get rigidbody component
        audioS = GetComponent<AudioSource>(); // Get audio source component
    }

    private void FixedUpdate()
    {
        if (pocket != null) // Check if the ball is in a pockets area
        {
            Vector2 direction = ((Vector2)transform.position - (Vector2)pocket.transform.position).normalized; // Get direction to pocket
            rb.linearVelocity -= direction * 0.01f; // Accelerate towards pocket

            if (pocket.transform.position.y <= transform.position.y + 0.25f && pocket.transform.position.y >= transform.position.y - 0.25f) // If ball is in pocket it will fall in
            {
                transform.localScale *= 0.9f; // Lower the scale over time as a pseudo-animation for falling in the pocket

                if (pocket.transform.position.y <= transform.position.y + 0.2f && pocket.transform.position.y >= transform.position.y - 0.2f) // If ball futher in pocket it will dissapear
                {
                    pocket.GetComponent<PocketScript>().BallPocketed();
                    GameController.BallPocketed(this.gameObject); // Call the game controller function for when a ball is pocketed, in this case it will return the cue ball to its origin and end the current players turn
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
        transform.localScale = new Vector3(0.5f, 0.5f, 0); // reset scale
    }

    private void OnCollisionEnter2D(Collision2D collision) // When the rigidbody collides with another
    {
        audioS.volume = Mathf.Clamp((rb.linearVelocityX + rb.linearVelocityY) / 20, 0.1f, 1); // volume based on balls speed clamped to not be too quiet
        audioS.Play(); // play sound
    }
}
