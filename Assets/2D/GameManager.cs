using UnityEngine;
using TMPro; 

public class GameManager : MonoBehaviour
{
    public int playerScore;
    public int opponentScore;
    public TextMeshProUGUI playerText;
    public TextMeshProUGUI opponentText;

    public void PlayerScored()
    {
        playerScore++;
        playerText.text = playerScore.ToString();
    }

    public void OpponentScored()
    {
        opponentScore++;
        opponentText.text = opponentScore.ToString();
    }
}