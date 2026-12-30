using UnityEngine;

public class GameManager : MonoBehaviour
{
    public int scoreP1, scoreP2;
    public Score scoreTextLeft, scoreTextRight;
    

    public void OnSCoreZoneReached(int id)
    {
        if (id == 1)
            scoreP2++;
        if (id == 2)
            scoreP1++;
        updateScore();
    }

    private void updateScore()
    {
        scoreTextLeft.setScore(scoreP1);
        scoreTextRight.setScore(scoreP2);
    }
}
