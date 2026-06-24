using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DwarfAnim : MonoBehaviour
{
    public Animator anim;
    public Dwarf dwarf;
    private string currentAnimaton;
    const string DWARF_IDLE = "DwarfIdle";
    const string DWARF_WALK = "DwarfWalk";
    const string DWARF_JUMP = "DwarfJump";
    const string DWARF_ATTACK = "DwarfAttack";
    const string DWARF_FALL = "DwarfFall";
    
    public float timer = 0.5f;

    private void Start()
    {
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
       
    }

    private void FixedUpdate()
    {
        if(dwarf.movX < 0f || dwarf.movX > 0 && dwarf.rb.velocity.x != 0)
        {

            if (!isAnimationPlaying(anim, DWARF_JUMP))
            {
                if (dwarf.grounded)
                {
                    ChangeAnimationState(DWARF_WALK);
                }
                else if (!dwarf.grounded)
                {
                    ChangeAnimationState(DWARF_FALL);
                }
            }
        }
        else if(!isAnimationPlaying(anim, DWARF_JUMP))
        {
            if (dwarf.grounded)
            {
                ChangeAnimationState(DWARF_IDLE);
            }
            else if (!dwarf.grounded)
            {
                ChangeAnimationState(DWARF_FALL);
            }
        }


        if (dwarf.grounded && dwarf.attack == true)
        {
            
        }
     
       


       if(dwarf.grounded && dwarf.isJump)
        {
            dwarf.isJump = false;
            dwarf.grounded = false;
            ChangeAnimationState(DWARF_JUMP);
           
        }
       
    }

    void ChangeAnimationState(string newAnimation)
    {
        if (currentAnimaton == newAnimation) return;

        anim.Play(newAnimation);
        currentAnimaton = newAnimation;
    }

    bool isAnimationPlaying(Animator anim, string stateName)
    {
        if(anim.GetCurrentAnimatorStateInfo(0).IsName(stateName) && anim.GetCurrentAnimatorStateInfo(0).normalizedTime < 1.0f)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
