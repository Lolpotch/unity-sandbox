using UnityEngine;
using UnityEngine.InputSystem; // new input system

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float jumpForce = 10f;

    [Header("Ground Check Settings")]
    [SerializeField] float groundCheckRadius = 0.1f;
    [SerializeField] Transform groundCheck;
    [SerializeField] LayerMask groundLayer;
    Rigidbody2D rb;
    Vector2 moveInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void OnMove(InputValue inputValue)
    {
        print("MOVE!!");
        Debug.Log(inputValue.Get<Vector2>());
        moveInput = inputValue.Get<Vector2>();
    }

    public void OnJump()
    {
        if (Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer))
        {
            print("JUMP!");
            rb.AddForce(transform.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    void FixedUpdate()
    {
        // rb.linearVelocity = moveInput * moveSpeed;
        rb.linearVelocityX = moveInput.x * moveSpeed; // only change x velocity
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
