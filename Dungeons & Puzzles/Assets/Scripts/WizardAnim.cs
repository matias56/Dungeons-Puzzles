using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WizardAnim : MonoBehaviour
{
    public Animator anim;
    public Wizard wiz;
    private string currentAnimaton;
    const string WIZ_IDLE = "WizIdle";
    const string WIZ_WALK = "WizWalk";
    const string WIZ_JUMP = "WizJump";
    const string WIZ_CAST = "WizCast";
    const string WIZ_FALL = "WizFall";
    public float timer = 0.5f;

    private void Start()
    {
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        if (wiz.movX < 0f || wiz.movX > 0 && wiz.rb.velocity.x != 0)
        {

            if (!isAnimationPlaying(anim, WIZ_JUMP))
            {
                if (wiz.grounded)
                {
                    ChangeAnimationState(WIZ_WALK);
                }
                else if (!wiz.grounded)
                {
                    ChangeAnimationState(WIZ_FALL);
                }
            }
        }
        else if (!isAnimationPlaying(anim, WIZ_JUMP))
        {
            if (wiz.grounded)
            {
                ChangeAnimationState(WIZ_IDLE);
            }
            else if (!wiz.grounded)
            {
                ChangeAnimationState(WIZ_FALL);
            }
        }


        if (wiz.grounded && wiz.cast == true)
        {

        }




        if (wiz.grounded && wiz.isJump)
        {
            wiz.isJump = false;
            wiz.grounded = false;
            ChangeAnimationState(WIZ_JUMP);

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
