using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RedButton : MonoBehaviour
{
    public GameObject bridge;
    public Transform instB;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.tag == "Arrow")
        {
            //Instantiate(bridge, instB);
            bridge.gameObject.SetActive(true);
            this.gameObject.SetActive(false);
        }
    }
}
