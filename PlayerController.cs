
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 7f;
    public float rotationSpeed = 720f;
    public Rigidbody rb;

    private Vector3 movement;

    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        movement = new Vector3(x, 0, z).normalized;
    }

    void FixedUpdate()
    {
        if (movement.magnitude > 0.1f)
        {
            rb.MovePosition(
                rb.position + movement * moveSpeed * Time.fixedDeltaTime
            );

            Quaternion targetRotation =
                Quaternion.LookRotation(movement);

            rb.MoveRotation(Quaternion.RotateTowards(
                rb.rotation,
                targetRotation,
                rotationSpeed * Time.fixedDeltaTime
            ));
        }
    }
}
