using UnityEngine;

public class ScoreComponent : MonoBehaviour
{
    [SerializeField] private GameState gameState;
    [SerializeField] private VoidEvent ev_ScoreChange;
    [SerializeField] private int score = 500;

    public void Increment()
    {
        gameState.Score += score;
        ev_ScoreChange.Invoke();
    }

    public void Increment(int value)
    {
        gameState.Score += value;
        ev_ScoreChange.Invoke();
    }
}
