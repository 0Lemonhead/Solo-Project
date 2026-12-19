using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;

public class GameBallScript : MonoBehaviour
{
    private GameObject pocket;

    private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        if (pocket != null)
        {
            Vector2 direction = ((Vector2)transform.position - (Vector2)pocket.transform.position).normalized;
            rb.linearVelocity -= direction * 0.01f;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Pockets"))
        {
            pocket = other.gameObject;
            Debug.Log("Pocket Entered");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        pocket = null;
    }
}
