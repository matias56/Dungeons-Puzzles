using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Box : MonoBehaviour
{
    public float speed;
    public Rigidbody2D rb;
    public Elf elf;
    public Dwarf dwarf;
    public Wizard wiz;
    public Box box;
    public bool elfActive;
    public bool dwarfActive;
    public bool wizActive;
    public bool boxActive;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (boxActive == true)
        {
            elf.enabled = false;
            dwarf.enabled = false;
            wiz.enabled = false;
            elfActive = false;
            dwarfActive = false;
            wizActive = false;

            float movX = Input.GetAxisRaw("Horizontal");

            rb.velocity = new Vector2(movX * speed, rb.velocity.y);

            float movY = Input.GetAxisRaw("Vertical");

            rb.velocity = new Vector2(rb.velocity.x, movY * speed);

            

            if (Input.GetKeyDown(KeyCode.X))
            {
                wizActive = true;
                boxActive = false;
            }
        }

       
    }

    public void BoxControl()
    {
        

        box.enabled = true;
        boxActive = true;

       
    }
}
