
using UnityEngine;

public class MatchManager : MonoBehaviour
{
    public int homeScore = 0;
    public int awayScore = 0;

    public float matchTime = 90f;

    void Update()
    {
        if (matchTime > 0)
        {
            matchTime -= Time.deltaTime;
        }
        else
        {
            matchTime = 0;
            Debug.Log("PERLAWANAN TAMAT!");
        }
    }

    public void HomeGoal()
    {
        homeScore++;
        Debug.Log("Gol pasukan sendiri: " + homeScore);
    }

    public void AwayGoal()
    {
        awayScore++;
        Debug.Log("Gol pasukan lawan: " + awayScore);
    }
}
