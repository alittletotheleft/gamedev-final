using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [Header("Sub-managers")]
    [SerializeField] private GameUIManager gameUIManager;

    [Header("Data")]
    [SerializeField] private GameState gameState;
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private LevelData defaultLevel;
    [SerializeField] private VoidEvent ev_GameStart;
    [SerializeField] private VoidEvent ev_GameEnd;
    [SerializeField] private VoidEvent ev_GamePause;
    [SerializeField] private VoidEvent ev_GameUnpause;
    public static bool IsRunning { get; private set; }
    public static bool IsPaused { get; private set; }

    private void Start()
    {
        Initialize();
        StartGame();
    }

    private void Update()
    {
        if (!IsRunning || IsPaused) return;
        gameState.CurrentLevelTime -= Time.deltaTime;
    }

    private void Initialize()
    {
        gameState.Initialize();
        playerStats.Initialize();
        gameUIManager.Initialize();
        IsRunning = false;
        IsPaused = false;
    }

    private void StartGame()
    {
        ev_GameStart.Invoke();
        IsRunning = true;
    }

    private void EndGame()
    {
        ev_GameEnd.Invoke();
        IsRunning = false;
    }

    public void Pause(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (!IsPaused)
            {
                IsPaused = true;
                OnGamePaused();
            }
            else
            {
                IsPaused = false;
                OnGameUnpaused();
            }
        }
    }

    public void OnGamePaused()
    {
        Time.timeScale = 0f;
        IsPaused = true;
        gameUIManager.Pause();
    }

    public void OnGameUnpaused()
    {
        Time.timeScale = 1f;
        IsPaused = false;
        gameUIManager.Unpause();
    }
}
