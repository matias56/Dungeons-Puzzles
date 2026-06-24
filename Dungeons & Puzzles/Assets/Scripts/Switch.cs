using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Switch : MonoBehaviour
{
    /*public Transform character;
    public List<Transform> otherC;
    public int witchOne;*/
    public Elf elf;
    public Dwarf dwarf;
    public Wizard wiz;
    public Box box;
    public bool elfActive;
    public bool dwarfActive;
    public bool wizActive;
    
   
    // Start is called before the first frame update
    void Start()
    {

        //boxActive = false;
        elfActive = false;
        dwarfActive = false;
        wizActive = true;
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.LeftShift) && box.boxActive == false && PauseMenu.isGamePause == false)
        {
            SwitchPlayer();
        }

        if(box.boxActive == true)
        {

            elf.enabled = false;
            dwarf.enabled = false;
            wiz.enabled = false;
            elfActive = false;
            dwarfActive = false;
            wizActive = false;

            if (Input.GetKeyDown(KeyCode.X))
            {
                wizActive = true;
                box.boxActive = false;
            }
            /*if(Input.GetKeyDown(KeyCode.LeftShift))
            {
                return;
            }*/
        }
    }

    public void SwitchPlayer()
    {
        if(dwarfActive == true)
        {
            elf.enabled = false;
            dwarf.enabled = false;
            wiz.enabled = true;
            elfActive = false;
            dwarfActive = false;
            wizActive = true;
            box.enabled = false;
            //boxActive = false;

        }
        else if (elfActive == true)
        {
            elf.enabled = false;
            dwarf.enabled = true;
            wiz.enabled = false;
            elfActive = false;
            dwarfActive = true;
            wizActive = false;
            box.enabled = false;
            //boxActive = false;
        }

        else if (wizActive == true)
        {
            elf.enabled = true;
            dwarf.enabled = false;
            wiz.enabled = false;
            elfActive = true;
            dwarfActive = false;
            wizActive = false;
            box.enabled = false;
            //boxActive = false;
        }
    }
    
   
}
