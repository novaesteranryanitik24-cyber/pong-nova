using UnityEngine;

public class GoalZone : MonoBehaviour
{
    [SerializeField] private bool isPlayerSide;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ball"))
        {
            if (isPlayerSide)
                FindObjectOfType<GameManager>().OpponentScored();
            else
                FindObjectOfType<GameManager>().PlayerScored();
        }
    }
}