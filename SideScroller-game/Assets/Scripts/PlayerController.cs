using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Player stats")]

    [SerializeField] float moveSpeed;

    [SerializeField] float jumpForce;

    [SerializeField] bool isGrounded;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] Transform groundCheckPosition;

    Vector2 moveVector;
    Rigidbody2D playerRb;

   [SerializeField] float springForce;

    Vector2 isMoving;
    Animator anim;

    private void Start()
    {
        playerRb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        CheckForGround();
        isMoving = playerRb.linearVelocity.normalized;


        if (isMoving.x != 0 & isGrounded)
        {
            anim.SetBool("isWalking", true);
        }
        else
        {
            anim.SetBool("isWalking", false);
        }

        if (isMoving.y > 0 & !isGrounded)
        {
            anim.SetBool("isJumping", true);
        }
        else
        {
            anim.SetBool("isJumping", false);
        }

    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.started & isGrounded)
        {
            Debug.Log("Jump");
            Jump();
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveVector = context.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        playerRb.linearVelocity = new Vector2(moveVector.x * moveSpeed, playerRb.linearVelocity.y);

        if (moveVector.x > 0)
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }


        if (moveVector.x < 0)
        {
            transform.rotation = Quaternion.Euler(0, 180, 0);
        }
    }

    void Jump()
    {
        playerRb.linearVelocityY = 0;
        playerRb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    void CheckForGround()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheckPosition.position, 0.2f, groundLayer);
    }

    public void SpringBounce()
    {
        playerRb.linearVelocityY = 0;
        playerRb.AddForce(Vector2.up * springForce, ForceMode2D.Impulse);
    }

    public void Scaleup()
    {
        transform.localScale = Vector3.one;
    }

    public void ScaleDown()
    {
        transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
    }

    private void OnDrawGizmosSelected()
    {

        if (isGrounded)
        {
            Gizmos.color = Color.green;
        }
        else
        {
            Gizmos.color = Color.red;
        }

        Gizmos.DrawWireSphere(groundCheckPosition.position, 0.2f);

       

    }
}