using UnityEngine;

public class BlockBreaker : MonoBehaviour
{
    [SerializeField] GameObject blockBreakerParticleEffect;

    [SerializeField] GameObject CoinPickup;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("player"))
        {
            if (collision.GetComponent<Rigidbody2D>().linearVelocityY >  -0.1f)
            {
                Instantiate(blockBreakerParticleEffect, transform.position + new Vector3(0, 0.5f, 0), Quaternion.identity);
                Instantiate(CoinPickup, transform.position + new Vector3(0, 0, 0), Quaternion.identity);
                collision.gameObject.GetComponent<Rigidbody2D>().linearVelocityY = 0;
                Destroy(gameObject);
            }
        }
    }

}
