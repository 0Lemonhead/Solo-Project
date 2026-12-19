using System;
using UnityEngine;
using UnityEngine.UIElements;

public class PocketScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.transform.position.x <= transform.position.x + 0.25f && other.transform.position.x >= transform.position.x - 0.25f)
        {
            if (other.transform.position.y <= transform.position.y + 0.25f && other.transform.position.y >= transform.position.y - 0.25f)
            {
                Destroy(other.gameObject);
            }
        }
    }
}
