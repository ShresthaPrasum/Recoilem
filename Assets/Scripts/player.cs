using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float jumpForce = 13f;
    public Transform groundCheck;
    public LayerMask groundLayer;

    [HideInInspector] public bool isGrounded;

    private Rigidbody2D rb;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);


        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    void FixedUpdate()
    {
        

        float move = 0f;
        if (Keyboard.current.dKey.isPressed){
            move += 1f;
        }

        if (Keyboard.current.aKey.isPressed){
            move -= 1f;
        }
        
    }

}