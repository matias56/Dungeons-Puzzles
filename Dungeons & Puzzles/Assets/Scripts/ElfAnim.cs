using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class ElfAnim : MonoBehaviour
{
    public Animator anim;
    public Elf elf;
    private string currentAnimaton;
    const string ELF_IDLE = "ElfIdle";
    const string ELF_WALK = "ElfWalk";
    const string ELF_JUMP = "ElfJump";
    const string ELF_ATTACK = "ElfShoot";
    const string ELF_FALL = "ElfFall";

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
        if (elf.movX < 0f || elf.movX > 0 && elf.rb.velocity.x != 0)
        {

            if (!isAnimationPlaying(anim, ELF_JUMP))
            {
                if (elf.grounded)
                {
                    ChangeAnimationState(ELF_WALK);
                }
                else if (!elf.grounded)
                {
                    ChangeAnimationState(ELF_FALL);
                }
            }
        }
        else if (!isAnimationPlaying(anim, ELF_JUMP))
        {
            if (elf.grounded)
            {
                ChangeAnimationState(ELF_IDLE);
            }
            else if (!elf.grounded)
            {
                ChangeAnimationState(ELF_FALL);
            }
        }


        if (elf.grounded && elf.isShoot == true)
        {

        }




        if (elf.grounded && elf.isJump)
        {
            elf.isJump = false;
            elf.grounded = false;
            ChangeAnimationState(ELF_JUMP);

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
        if (anim.GetCurrentAnimatorStateInfo(0).IsName(stateName) && anim.GetCurrentAnimatorStateInfo(0).normalizedTime < 1.0f)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}

