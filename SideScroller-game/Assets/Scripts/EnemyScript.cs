using JetBrains.Annotations;
using System.Runtime.CompilerServices;
using UnityEngine;

public class EnemyScript : MonoBehaviour
{

    Rigidbody2D enemyRb;
    [SerializeField] float enemyMoveSpeed;

    [SerializeField] Transform ledgeCheckTransform;

    [SerializeField] bool ledgeCheck;
    [SerializeField] LayerMask groundLayer;

    PlayerController playercript;

    void Start()
    {
        enemyRb = GetComponent<Rigidbody2D>();
        playercript = FindAnyObjectByType<PlayerController>();
    }

    void FixedUpdate()
    {
        enemyRb.linearVelocityX = transform.right.x * enemyMoveSpeed;

        ledgeCheck = Physics2D.OverlapCircle(ledgeCheckTransform.position, 0.2f, groundLayer);

        if (ledgeCheck == false)
        {
            transform.rotation *= Quaternion.Euler(0, 180, 0);
        }

    }



    private void OnCollisionEnter2D(Collision2D collision)
    {


        if (collision.gameObject.CompareTag("Player"))
        {
            playercript.ScaleDown();
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {


        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }

}

    
