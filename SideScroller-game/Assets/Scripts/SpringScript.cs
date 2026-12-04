using UnityEngine;


public class SpringScript : MonoBehaviour
{
    PlayerController playerController;
    Animator anim;


    private void Start()
    {
        playerController = FindAnyObjectByType<PlayerController>();
        anim = GetComponent<Animator>();
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            playerController.SpringBounce();
            anim.SetTrigger("SpringTrigger");
        }
    }
}