using System;
using UnityEngine;
using UnityEngine.UIElements;

public class PocketScript : MonoBehaviour
{
    private AudioSource audioS; // audio source component

    private GameObject ball; // the ball in the pocket area


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioS = GetComponent<AudioSource>(); // get audio source component
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void BallPocketed()
    {
        audioS.Play(); // Play pocket fall-in sound effect
    }
}
