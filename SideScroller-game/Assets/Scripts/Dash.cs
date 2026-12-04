using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Dash : MonoBehaviour
{
    [SerializeField] bool isDashing;
    [SerializeField] bool canDash;
    [SerializeField] float dashForce;
    [SerializeField] float gravity;

    Rigidbody2D playerRb;

    private void Start()
    {
        playerRb = GetComponent<Rigidbody2D>();
    }





    public void OnDash(InputAction.CallbackContext context)
    {
        if (context.started & canDash)
        {
            StartCoroutine("Dashy");
        }
    }


    IEnumerator Dashy()
    {
        isDashing = true;
        canDash = false;
        playerRb.linearVelocity = Vector2.zero;
        playerRb.gravityScale = 0;
        yield return new WaitForSeconds(0.1f);


        playerRb.linearVelocityX = transform.right.x * dashForce;
        yield return new WaitForSeconds(0.1f);


        playerRb.linearVelocity = Vector2.zero;
        yield return new WaitForSeconds(0.1f);


        playerRb.gravityScale = gravity;
        isDashing = false;
    }
}
