
using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    public int score = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            score++;

            Debug.Log("GOOOL! Jumlah gol: " + score);
        }
    }
}
