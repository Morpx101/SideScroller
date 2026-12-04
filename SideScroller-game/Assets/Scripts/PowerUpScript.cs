using UnityEngine;

public class PowerUpScript : MonoBehaviour
{


    [SerializeField] bool isGrounded;
    Rigidbody2D enemyRb;
    [SerializeField] float enemyMoveSpeed;

    [SerializeField] Transform ledgeCheckTransform;
    [SerializeField] Transform groundCheckPosition;

    [SerializeField] bool ledgeCheck;
    [SerializeField] LayerMask groundLayer;

    PlayerController playerScript;

    void Start()
    {
        enemyRb = GetComponent<Rigidbody2D>();
        playerScript = FindAnyObjectByType<PlayerController>();
    }

    void FixedUpdate()
    {
        enemyRb.linearVelocityX = transform.right.x * enemyMoveSpeed;

        ledgeCheck = Physics2D.OverlapCircle(ledgeCheckTransform.position, 0.2f, groundLayer);
        isGrounded = Physics2D.OverlapCircle(groundCheckPosition.position, 0.2f, groundLayer);

        if (ledgeCheck == false && isGrounded == true)
        {
            transform.rotation *= Quaternion.Euler(0, 180, 0);
        }

    }



    private void OnCollisionEnter2D(Collision2D collision)
    {


        if (collision.gameObject.CompareTag("Player"))
        {
            playerScript.Scaleup();
            Destroy(gameObject);
        }
    }

}

