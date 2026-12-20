using UnityEngine;

public class GameControllerScript : MonoBehaviour
{
    bool playerTurn; // whos turn is it - true for player 1, false for player 2

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (Random.Range(0, 1) == 0) // Use random to determine which player starts
        {
            playerTurn = true;
        }
        else
        {
            playerTurn = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
