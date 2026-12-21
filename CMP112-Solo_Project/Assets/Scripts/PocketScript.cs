using System;
using UnityEngine;
using UnityEngine.UIElements;

public class PocketScript : MonoBehaviour
{
    private AudioSource audioS; // audio source component

    private GameObject ball; // the ball in the pocket area

    // AudioSources
    public AudioClip PocketFall;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioS = GetComponent<AudioSource>(); // get audio source component
    }

    // Update is called once per frame
    void Update()
    {
        if (ball != null)
        {
            if (ball.transform.position.x <= transform.position.x + 0.2f && ball.transform.position.x >= transform.position.x - 0.2f)
            {
                if (ball.transform.position.y <= transform.position.y + 0.2f && ball.transform.position.y >= transform.position.y - 0.2f)
                {
                    audioS.clip = PocketFall;
                    audioS.Play();
                }
            }
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        ball = other.gameObject; // get the ball in the pocket area
    }
}
