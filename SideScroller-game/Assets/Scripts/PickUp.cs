
using Unity.VisualScripting;
using UnityEngine;

public class PickUp : MonoBehaviour
{
    public int score = 0;
    float timer = 30;

    public void Update()
    {
        Timer();
    }

    public void Timer()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            timer = 30;
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {


            GameManager_Script manager = FindAnyObjectByType<GameManager_Script>();
            if (manager != null)
            {
                manager.Score();
            }

            Destroy(gameObject);
        }
    }

}
