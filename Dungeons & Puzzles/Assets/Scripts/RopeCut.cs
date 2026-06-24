using UnityEngine;

public class RopeCut : MonoBehaviour
{
    [Header("Bridge Connection")]
    [Tooltip("Drag the Bridge GameObject here from the Inspector")]
    public Rigidbody2D bridgeRigidbody;

    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        if (hitInfo.CompareTag("Arrow"))
        {
            SeverRope();
            
            Destroy(hitInfo.gameObject); 
        }
    }

    void SeverRope()
    {
        if (bridgeRigidbody != null)
        {
            bridgeRigidbody.bodyType = RigidbodyType2D.Dynamic;
        }

        
        Destroy(gameObject);
    }
}