using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Elf : MonoBehaviour
{
    public float speed;
    public float jumpForce;
    public Rigidbody2D rb;
    public Animator anim;
    public bool grounded;
    public SpriteRenderer sp;
    public GameObject arrow;
    public Transform firePos;
    public float timer = 0f;
    public float initTimer = 1.5f;
    public bool isShoot;
    public bool isFlip = true;
    public Vector3 _input;
    [SerializeField] private Transform _model;
    public bool isIdle;
    public float movX;
    public LayerMask obstacleLayer;
    const string ELF_JUMP = "ElfJump";
    private string currentAnimaton;
    const string ELF_IDLE = "ElfIdle";
    const string ELF_FALL = "ElfFall";
    public bool isJump;
    public float arrowSpeed = 10f;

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

        if (Input.GetKeyDown(KeyCode.Z))
        {
            Attack();

        }



        if (!isAnimationPlaying(anim, ELF_JUMP))
        {
            if (grounded)
            {
                ChangeAnimationState(ELF_IDLE);
            }
            else if (!grounded)
            {
                ChangeAnimationState(ELF_FALL);
            }
        }

        if (grounded && isJump)
        {

            grounded = false;
            isJump = false;


            ChangeAnimationState(ELF_JUMP);

        }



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
        anim.SetTrigger("Shoot");

        isShoot = true;

        GameObject arrowP = Instantiate(arrow, firePos.position, Quaternion.identity);
        Rigidbody2D rb = arrowP.GetComponent<Rigidbody2D>();

        float direction = transform.localScale.x > 0 ? 1 : -1;

        rb.velocity = new Vector2(direction * arrowSpeed, rb.velocity.y);

        if (direction < 0)
        {
            Vector3 theScale = arrowP.transform.localScale;
            theScale.x *= -1;
            arrowP.transform.localScale = theScale;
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
