using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float jumpForce = 13f;

    public float groundAccel = 60f;

    public float airAccel = 18f;

    public float airDrag = 4f;
    public Transform groundCheck;
    public LayerMask groundLayer;

    [HideInInspector] public bool isGrounded;

    private Rigidbody2D rb;

    private Animator animator;

    private float recoilTimer;

    public string homeSceneName = "Home";


    void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
        animator.SetBool("isGrounded", isGrounded);

        if(Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(homeSceneName);
        }

        if(isGrounded)
        {
            recoilTimer = 0f;
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    void FixedUpdate()
    {
        if(recoilTimer > 0f)
        {
            recoilTimer -= Time.fixedDeltaTime;
            return;
        }

        float move = 0f;
        
        if (Keyboard.current.dKey.isPressed){
            move += 1f;
        }

        if (Keyboard.current.aKey.isPressed){
            move -= 1f;
        }
        
        float targetX = move * moveSpeed;

        float currentX = rb.linearVelocity.x;

        if (isGrounded)
        {
            float newX = Mathf.MoveTowards(currentX, targetX, groundAccel * Time.fixedDeltaTime);
            
            if(move ==1f || move == -1f)
            {
                animator.SetBool("isRunning", true);
            }
            else
            {
                animator.SetBool("isRunning", false);
            }

            rb.linearVelocity = new Vector2(newX, rb.linearVelocity.y);
        }

        else
        {
            if(move != 0f && Mathf.Abs(currentX)> moveSpeed && Mathf.Sign(move) == Mathf.Sign(currentX))
            {
                return;
            }

            float rate = (move != 0f) ? airAccel : airDrag;

            float newX = Mathf.MoveTowards(currentX, targetX, rate * Time.fixedDeltaTime);

            rb.linearVelocity = new Vector2(newX, rb.linearVelocity.y);
        }
    }

    public void AddRecoil(Vector2 force, float lockTime)
    {
        rb.linearVelocity = force;

        recoilTimer = lockTime;
    }
}