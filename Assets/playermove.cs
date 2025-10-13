using System.Xml;
using UnityEngine;
using UnityEngine.InputSystem;

public class playercontroller : MonoBehaviour
{

    float movementX;
    float movementY;
    [SerializeField] float speed = 6f;

    [SerializeField] float jumpPower = 5f;



    [SerializeField] Rigidbody2D rb;
    bool jumping = false;

    private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        animator.SetBool("walking", movementX != 0);
    }

    void OnMove(InputValue value)
    {
        Vector2 v = value.Get<Vector2>();

        movementX = v.x;




        Debug.Log(v);

    }

    void OnJump()

    {
        if (touchingGround)
        {
            jumping = true;
        }
    }
    void FixedUpdate()
    {
        float xmoveDistance = movementX * speed;
        //float ymoveDistance = movementY * speed * Time.fixedDeltaTime;

        rb.linearVelocityX = xmoveDistance;

        if (touchingGround && jumping)
        {
            rb.AddForce(jumpPower * Vector2.up, ForceMode2D.Impulse);
            jumping = false;

        }


        //transform.position = new Vector2(transform.position.x + xmoveDistance);
        //, transform.position.y + ymoveDistance);
    }

    bool touchingGround;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        rb.AddForce(new Vector2(0, 0));
        //Debug.Log("bounce");

        if (collision.gameObject.CompareTag("bounce pad"))
            rb.AddForce(new Vector2(0, 300));

        if (collision.gameObject.CompareTag("Ground"))
        {
            touchingGround = true;
        }

    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            touchingGround = false;
    }
    
}      
    
