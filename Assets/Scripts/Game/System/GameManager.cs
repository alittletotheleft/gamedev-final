using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameState gameState;
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private LevelData defaultLevel;
    [SerializeField] private VoidEvent ev_GameStart;
    [SerializeField] private VoidEvent ev_TimeChange;
    // private int previousTime;

    private void Start()
    {
        Initialize();
        StartGame();
    }

    private void Update()
    {
        if (!gameState.IsGameRunning) return;
        gameState.CurrentLevelTime -= Time.deltaTime;
        // if (Mathf.CeilToInt(gameState.CurrentLevelTime) != previousTime)
        // {
        //     ev_TimeChange.Invoke();
        //     previousTime = Mathf.CeilToInt(gameState.CurrentLevelTime);
        // }
    }

    private void Initialize()
    {
        gameState.Initialize();
        playerStats.Initialize();
        // previousTime = Mathf.CeilToInt(gameState.CurrentLevelTime);
    }

    private void StartGame()
    {
        ev_GameStart.Invoke();
        gameState.IsGameRunning = true;
    }
}
