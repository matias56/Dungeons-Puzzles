using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wizard : MonoBehaviour
{
    public float speed;
    public float jumpForce;
    public Rigidbody2D rb;
    public Animator anim;
    public bool grounded;
    public SpriteRenderer sp;
   

    public float initTimer = 1.5f;
    public float castRange = 0.5f;
    public bool isFlip = true;
    public LayerMask obstacleLayer;
    public LayerMask boxLayer;

    public bool cast;
    public bool isIdle;

    public float movX;

    public bool isJump;
    const string WIZ_JUMP = "WizJump";


    private string currentAnimaton;
    const string WIZ_IDLE = "WizIdle";
    const string WIZ_FALL = "WizFall";

    public Transform castPoint;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        grounded = true;

        isIdle = true;
    }

    // Update is called once per frame
    void Update()
    {
        movX = Input.GetAxisRaw("Horizontal");

        rb.velocity = new Vector2(movX * speed, rb.velocity.y);

        if (grounded)
        {
            isJump = false;
        }

        if (grounded && Input.GetKeyDown(KeyCode.Space))
        {
            isJump = true;
            rb.AddForce(new Vector2(0f, jumpForce));


        }

        if (movX > 0f)
        {
            transform.localScale = new Vector3(1f, 1f, 1f);
            isFlip = true;
            isIdle = false;
        }
        if (movX < 0f)
        {
            transform.localScale = new Vector3(-1f, 1f, 1f);
            isFlip = false;
            isIdle = false;
        }
        if (movX == 0f)
        {
            isIdle = true;
        }

        if (grounded && Input.GetKeyDown(KeyCode.Z))
        {
            Cast();

        }



        if (!isAnimationPlaying(anim, WIZ_JUMP))
        {
            if (grounded)
            {
                ChangeAnimationState(WIZ_IDLE);
            }
            else if (!grounded)
            {
                ChangeAnimationState(WIZ_FALL);
            }
        }

        if (grounded && isJump)
        {

            grounded = false;
            isJump = false;


            ChangeAnimationState(WIZ_JUMP);

        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Floor" || other.gameObject.tag == "Box")
        {
            grounded = true;
        }
    }

    public void Cast()
    {
        anim.SetTrigger("Cast");

        cast = true;

        Collider2D[] controlBoxes = Physics2D.OverlapCircleAll(castPoint.position, castRange, boxLayer);

        foreach(Collider2D box in controlBoxes)
        {
            box.GetComponent<Box>().BoxControl();
        }
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.tag == "Floor" || other.gameObject.tag == "Box")
        {
            grounded = false;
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
