using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameControllerScript : MonoBehaviour
{
    // Other object references
    public GameObject qBallDot;

    // UI references
    private UIDocument uiDoc; // Ui document component
    private VisualElement turnPanel; // the turn panel
    private Label turnLbl; // The turn label

    public UIDocument winUIDoc; // Win ui document component
    private VisualElement winPanel; // Win ui panel
    private Label winLbl; // Win ui label
    private Button restartBtn; // Win ui restart button
    
    // Turn vars
    public bool playerTurn; // Whos turn is it - true for red, false for yellow
    public bool nextPlayerTurn; // Whos turn is next - true for red, false for yellow


    // Keep track of how many balls each player has left before the black
    int redBalls = 7;
    int yellowBalls = 7;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Main UI
        uiDoc = GetComponent<UIDocument>(); // Get ui document component
        turnPanel = uiDoc.rootVisualElement.Q("TurnPanel"); // Get turn panel UI element
        turnLbl = uiDoc.rootVisualElement.Q("TurnLbl") as Label; // Get turn label UI element

        // Win UI
        winPanel = winUIDoc.rootVisualElement.Q("WinPanel"); // Get turn panel UI element
        winLbl = winUIDoc.rootVisualElement.Q("WinLbl") as Label; // Get turn label UI element

        restartBtn = winUIDoc.rootVisualElement.Q("RestartBtn") as Button; // Get restart button from ui doc
        restartBtn.RegisterCallback<ClickEvent>(OnRestartBtnClick); // Map restart button to function

        winPanel.style.display = DisplayStyle.None; // Make win ui invisible


        redBalls = GameObject.FindGameObjectsWithTag("RedBall").Length; // Count how many red balls are in scene for the red players ball count
        yellowBalls = GameObject.FindGameObjectsWithTag("YellowBall").Length; // Count how many yellow balls are in scene for the yellow players ball count
        // This is so if i were to change the number of balls for any reason i would not have to manually change the code too


        // Use random to determine which player starts
        if (Random.Range(0, 2) == 0) 
        {
            playerTurn = true;
        }
        else
        {
            playerTurn = false;
        }
        Debug.Log(playerTurn);

        // Set next players turn
        nextPlayerTurn = !playerTurn;

        UpdateUI(playerTurn); // Update the turn ui
    }

    // Update is called once per frame
    void Update()
    {

    }

    // Updates the ui to show which players turn it currently is
    public void UpdateUI(bool turn)
    {
        if (turn)
        {
            turnPanel.style.backgroundColor = Color.softRed; // Change turn panel colour
            turnLbl.text = "Red Turn"; // Change turn label text
        }
        else
        {
            turnPanel.style.backgroundColor = Color.softYellow;
            turnLbl.text = "Yellow Turn";
        }

        playerTurn = nextPlayerTurn; // Update the current turn
    }

    // Function for updating player balls and such when a ball is pocketed
    public void BallPocketed(GameObject ball) 
    {
        switch (ball.tag) // Uses the colour of the ball to determine which ball it is
        {
            case "Player": // Cue ball
                ball.transform.position = qBallDot.transform.position; // return cue ball to its starting pos
                ball.GetComponent<Rigidbody2D>().linearVelocity = Vector3.zero; // remove all velocity when the cue ball returns to the cue ball dot
                ball.GetComponent<Rigidbody2D>().angularVelocity = 0;

                nextPlayerTurn = !playerTurn; // End current players turn
                return; // return so cue ball isnt deleted
            case "RedBall": // Red
                Debug.Log("Red potted.");
                redBalls--;
                if (playerTurn) { nextPlayerTurn = playerTurn; } // If player potted correct ball, they get another shot
                else { nextPlayerTurn = !playerTurn; } // If player potted the other players ball, their turn ends
                break;
            case "YellowBall": // Yellow
                Debug.Log("Yellow potted.");
                yellowBalls--;
                if (!playerTurn) { nextPlayerTurn = playerTurn; } // If player potted correct ball, they get another shot
                else { nextPlayerTurn = !playerTurn; } // If player potted the other players ball, their turn ends
                break;

            case "BlackBall": // Black - ends game
                Debug.Log("Black potted.");

                if (playerTurn) // If red pots the black
                {
                    if (redBalls == 0) // If red has no balls remaining
                    {
                        // Red wins
                        winPanel.style.backgroundColor = Color.softRed; // Set win panel colour
                        winLbl.text = "RED WINS!"; // Set win label text
                        Debug.Log("RED WINS!");
                    }
                    else
                    {
                        // Red loses
                        winPanel.style.backgroundColor = Color.softYellow;
                        winLbl.text = "YELLOW WINS!";
                        Debug.Log("YELLOW WINS!");
                    }
                }
                else
                {
                    if (yellowBalls == 0) // If yellow has no balls remaining
                    {
                        // Yellow wins
                        winPanel.style.backgroundColor = Color.softYellow;
                        winLbl.text = "YELLOW WINS!";
                        Debug.Log("YELLOW WINS!");
                    }
                    else
                    {
                        // Yellow loses
                        winPanel.style.backgroundColor = Color.softRed;
                        winLbl.text = "RED WINS!";
                        Debug.Log("RED WINS!");
                    }
                }

                winPanel.style.display = DisplayStyle.Flex; // Make win ui visible

                break;
        }

        Destroy(ball);
    }

    private void OnRestartBtnClick(ClickEvent evt) // runs when restart button is clicked
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Reload scene
    }
}
