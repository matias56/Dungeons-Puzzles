using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dwarf : MonoBehaviour
{
    public float speed;
    public float jumpForce;
    public Rigidbody2D rb;
    public Animator anim;
    public bool grounded;
    public SpriteRenderer sp;
    public Transform attackPoint;
   
    public float initTimer = 1.5f;
    public float attackRange = 0.5f;
    public bool isFlip = true;
    public LayerMask obstacleLayer;
    public bool attack;
    public bool isIdle;

    public float movX;

    public bool isJump;
    const string DWARF_JUMP = "DwarfJump";


    private string currentAnimaton;
    const string DWARF_IDLE = "DwarfIdle";
    const string DWARF_FALL = "DwarfFall";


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

        if(grounded)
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
            Attack();  
           
        }


     
        if (!isAnimationPlaying(anim, DWARF_JUMP))
        {
            if (grounded)
            {
                ChangeAnimationState(DWARF_IDLE);
            }
            else if (!grounded)
            {
                ChangeAnimationState(DWARF_FALL);
            }
        }

        if (grounded && isJump)
        {

            grounded = false;
            isJump = false;


            ChangeAnimationState(DWARF_JUMP);

        }

    }

    private void FixedUpdate()
    {
       
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Floor" || other.gameObject.tag == "Box")
        {
            grounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.tag == "Floor" || other.gameObject.tag == "Box")
        {
            grounded = false;
        }
    }

    public void Attack()
    {
        anim.SetTrigger("Attack");

        attack = true;

        Collider2D[] hitThings = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, obstacleLayer);

        foreach (Collider2D obstacle in hitThings)
        {
            obstacle.GetComponent<Obstacle>().TakeDamage(50);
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
