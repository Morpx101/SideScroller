using UnityEngine;


public class CameraController : MonoBehaviour
{
    [SerializeField] Transform playerTransform;
    [SerializeField] float cameraMoveSpeed;
    Vector3 offset;

    private void Start()
    {
        offset = transform.position - playerTransform.position;
    }


    void FixedUpdate()
    {
        transform.position = Vector3.Lerp(transform.position, playerTransform.position + offset, cameraMoveSpeed * Time.deltaTime);
    }
}