
using UnityEngine;

public class Football : MonoBehaviour
{
    public Rigidbody ball;
    public float kickPower = 12f;

    public void Shoot()
    {
        ball.AddForce(
            transform.forward * kickPower,
            ForceMode.Impulse
        );
    }

    public void Pass()
    {
        ball.AddForce(
            transform.forward * 6f,
            ForceMode.Impulse
        );
    }
}
