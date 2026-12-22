using System.Net.Sockets;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;

public class QBallScript : MonoBehaviour
{
    // Component references
    private Rigidbody2D rb; // Rigidbody references
    private LineRenderer lr; // Line renderer component (for aiming)
    private AudioSource audioS;

    // AudioSources
    public AudioClip BallClick;
    public AudioClip CueThunk;

    private GameObject pocket; // Variable reference to the pocket the ball is falling into
    public GameControllerScript GameController; // Reference to the script of the game controller

    // Shot vars
    private bool dragging; // bool for if the player is clicking and dragging
    public float powerMult = 1; // Shot power multiplier

    private GameObject cue; // reference to cue child for aiming visualisation

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); // Get rigidbody component
        lr = GetComponent<LineRenderer>(); // Get line renderer component
        audioS = GetComponent<AudioSource>();

        cue = transform.GetChild(0).gameObject; // Get cue
    }

    // Update is called once per frame
    void Update()
    {
        // This code is mostly my own, but the youtube golf tutorial I linked in my project document inspired some of it, mostly structurally
        if (rb.linearVelocity == Vector2.zero && rb.angularVelocity == 0)
        {
            GameController.UpdateUI(GameController.nextPlayerTurn); // Update ui to show next players turn

            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition); // Get the mouses position as a vector 2 in the game plane
            float distance = Vector2.Distance(transform.position, mousePos); // get the distance between the mouse and the ball
            Vector2 direction = (mousePos - (Vector2)transform.position).normalized; // Get the direction from the ball to the mouse position

            cue.SetActive(true); // Turn on cue

            if (Input.GetMouseButtonDown(0) && distance <= 1) // If the player clicks on the ball then start dragging
            {
                dragging = true;
            }

            if (Input.GetMouseButtonUp(0) && dragging) // When the player releases click hit the ball
            {
                HitBall(distance, direction); // call function to his ball
            }

            if (dragging)
            {
                cue.transform.right = direction; // rotate cue to mouse pos when dragging
                cue.transform.position = mousePos; // Have cue follow mouse position asif drawing it back

                // I got this code from the golf-game tutorial video i linked, also the setup for the line renderer
                // I modified it a little bit to fit what i wanted
                // Render line
                lr.SetPosition(0, transform.position); // Set line renderer origin to ball position
                lr.SetPosition(1, (Vector2)transform.position - (direction * distance * powerMult) / 2); // Set line point to roughly where the ball should go based on the shot power
            }
            else { cue.transform.position = transform.position;  } // Reset cue position when not dragging
            
        }
        else 
        {
            cue.SetActive(false); // Turn off cue
            lr.SetPosition(0, transform.position); // Reset line position (sub for turning it off)
            lr.SetPosition(1, transform.position);
        } 
    }

    void FixedUpdate()
    {
        if (pocket != null) // Check if the ball is in a pockets area
        {
            Vector2 pocketDir = ((Vector2)transform.position - (Vector2)pocket.transform.position).normalized; // Get direction to pocket
            rb.linearVelocity -= pocketDir * 0.01f; // Accelerate towards pocket

            if (pocket.transform.position.y <= transform.position.y + 0.25f && pocket.transform.position.y >= transform.position.y - 0.25f) // If ball is in pocket it will fall in
            {
                transform.localScale *= 0.9f; // Lower the scale over time

                if (pocket.transform.position.y <= transform.position.y + 0.2f && pocket.transform.position.y >= transform.position.y - 0.2f) // If ball futher in pocket it will dissapear
                {
                    pocket.GetComponent<PocketScript>().BallPocketed();
                    GameController.BallPocketed(this.gameObject); // Call the game controller function for when a ball is pocketed, in this case it will return the cue ball to its origin and end the current players turn
                }
            }
        }
    }

    // Function for applying hit force to ball
    private void HitBall(float distance, Vector2 direction) 
    {
        // the following is artially from golf tutorial
        dragging = false; // Set dragging to false

        if (distance <= 0.5f) { return; } // Cancel if the mouse is too close to the ball

        GameController.nextPlayerTurn = !GameController.playerTurn; // Update next turn var to the next player

        rb.linearVelocity = -direction * distance * powerMult; // Set the velocity of the ball to the direction of the mouse with the power based on the drag distance

        // This is my own
        audioS.clip = CueThunk; // change sound source to cue thunk
        audioS.volume = distance / 10; // volume based on drag distance
        audioS.Play(); // play sound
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
        transform.localScale = new Vector3(0.45f, 0.45f, 0); // reset scale
    }

    private void OnCollisionEnter2D(Collision2D collision) // When the rigidbody collides with another
    {
        audioS.clip = BallClick; // Set sound source to ball click
        audioS.volume = Mathf.Clamp((rb.linearVelocityX + rb.linearVelocityY) / 20, 0.1f, 1); // alter volume based on ball speed clamped to not be too quiet
        audioS.Play(); // play click
    }
}
