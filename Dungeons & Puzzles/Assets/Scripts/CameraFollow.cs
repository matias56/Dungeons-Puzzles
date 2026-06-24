using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Switch swi;
    public Vector3 offset;
    public Transform dwarf;
    public Transform elf;
    public Transform wiz;
    public Transform box;
    public Box b;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(swi.dwarfActive)
        {
            GameObject.FindGameObjectWithTag("Dwarf");
            transform.position = new Vector3(dwarf.position.x + offset.x, dwarf.position.y + offset.y, offset.z);
        }

        if (swi.elfActive)
        {
            GameObject.FindGameObjectWithTag("Elf");
            transform.position = new Vector3(elf.position.x + offset.x, elf.position.y + offset.y, offset.z);
        }

        if (swi.wizActive)
        {
            GameObject.FindGameObjectWithTag("Wizard");
            transform.position = new Vector3(wiz.position.x + offset.x, wiz.position.y + offset.y, offset.z);
        }

        if(b.boxActive)
        {
            GameObject.FindGameObjectWithTag("Box");
            transform.position = new Vector3(box.position.x + offset.x, box.position.y + offset.y, offset.z);
        }
    }
}
