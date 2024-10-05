using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class PlayerMove : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer rbSprite;

    [SerializeField]
    private GameObject Animation;

    [Header("Force")]
    [SerializeField]
    private float forceX;
    [SerializeField]
    private float forceDown;
    [SerializeField][Range(0, 1)] float LerpConstant = 1;

    [SerializeField] float speed;


    [Header("Jump")]
    [SerializeField] float forceJump = 30;
    [SerializeField] private bool isGrounded;
    [SerializeField] private int jumpCount ;
    [SerializeField] private int maxJump = 2;

    [Header("Gravity")]
    public float baseGravity = 2f;
    public float maxFallSpeed = 18f;
    public float fallSpeedMultipler = 2f;

    private Animator animator;

    [SerializeField]
    PlayerMoveController controls;

    void Start()
    {
        isGrounded = true;
        rb = GetComponent<Rigidbody2D>();
        rbSprite = Animation.GetComponent<SpriteRenderer>();
        animator = Animation.GetComponent<Animator>();
        jumpCount = maxJump;

    }
    void Awake()
    {
        controls = new PlayerMoveController();
        controls.ActionMap.Jump.performed += ctx => Jump();
    }

    // Update is called once per frame
    void Update()
    {
        Gravity();
    }

    private void FixedUpdate()
    {
        float h = Input.GetAxisRaw("Horizontal");
        Vector2 movement = new Vector2(h * forceX, rb.velocity.y);
        rb.velocity = Vector2.Lerp(rb.velocity, movement, LerpConstant);
        rbSprite.flipX = false;

        speed = Mathf.Abs(rb.velocity.x);
        animator.SetFloat("Speed", speed);

        if (h > 0)
        {
            Vector3 rotate = transform.eulerAngles;
            rotate.y = 0;
            Animation.transform.eulerAngles = rotate;
            //rbSprite.flipX = false;
        }
        else if (h < 0)
        {
            Vector3 rotate = transform.eulerAngles;
            rotate.y = 180;
            Animation.transform.eulerAngles = rotate;

            //rbSprite.flipX = true;
        }

    }
    private void Jump()
    {

        if (jumpCount > 0 || isGrounded == true)
        {
            rb.velocity = new Vector2(rb.velocity.x, forceJump);
            jumpCount--;
            animator.SetBool("IsJumping", true);
        }
        if (jumpCount <= 0 && isGrounded == true)
        {
            jumpCount = maxJump;
        }

    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumpCount = maxJump;
            isGrounded = true;

            animator.SetBool("IsJumping", false);
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    private void Gravity()
    {
        // falling gravity rection
        if (rb.velocity.y < 0)
        {
            rb.gravityScale = baseGravity * fallSpeedMultipler; // Fall incresingly faster
            rb.velocity = new Vector2(rb.velocity.x, Mathf.Max(rb.velocity.y, -maxFallSpeed));
        }
        else
        {
            rb.gravityScale = baseGravity;
        }
    }

    void OnEnable()
    {
        controls.ActionMap.Enable();
    }
    private void OnDisable()
    {
        controls.ActionMap.Disable();
    }
}
