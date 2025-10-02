using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 40f;
    private float horizontal;
    public float jumpForce = 10f;
    private float jumpTimer;
    public float jumpTime;
    public float offset = 0.5f;

    public bool isJumping;
    

    public Transform groundCheck;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private SpriteRenderer rend;
    [SerializeField] private Camera cam;

    [SerializeField] private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        rend = GetComponent<SpriteRenderer>();
        
    }


    void Update()
    {
        cam.transform.position = new Vector3(transform.position.x * offset, transform.position.y * offset, cam.transform.position.z);
        horizontal = Input.GetAxisRaw("Horizontal");
        Vector2 movement = new Vector2(horizontal * moveSpeed, rb.linearVelocity.y);
        

        if(horizontal < 0)
        {
            rend.flipX = true;
            anim.SetBool("IsRunning", true);
        }
        else if(horizontal > 0)
        {
            rend.flipX = false;
            anim.SetBool("IsRunning", true);
        }
        else
        {
            anim.SetBool("IsRunning", false);
        }
       





        rb.linearVelocity = movement;

        // Ground Check
        Collider2D isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);

       isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        // Variable jump height logic
        if (Input.GetButtonUp("Jump") && rb.linearVelocity.y > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f); // Adjust 0.5f for desired fall speed
        }
    }
}

