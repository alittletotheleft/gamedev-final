using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameState gameState;
    [SerializeField] private LevelData defaultLevel;

    private void Start()
    {
        InitializeGameState();
    }

    private void Update()
    {
        gameState.CurrentLevelTime -= Time.deltaTime;
        // Debug.Log($"[Game]: Time left: {Mathf.CeilToInt(gameState.CurrentLevelTime) / 60:D1}:{Mathf.CeilToInt(gameState.CurrentLevelTime) % 60:D2} ({gameState.CurrentLevelTime})");
    }

    private void InitializeGameState()
    {
        // Find current level
        LevelManager currentLevelManager = TryGetCurrentLevelManager();
        if (currentLevelManager == null)
        {
            Debug.LogError("[Game] ERROR: Could not find current level manager. Help");
        }
        
        gameState.CurrentLevel = currentLevelManager.Level;
        gameState.CurrentLevelTime = gameState.CurrentLevel.LevelTime;
        
        // Get buildings inside level
        Transform mapTransform = currentLevelManager.Map.transform;
        int count = 0;
        for (int i = 0; i < mapTransform.childCount; i++)
        {
            if (mapTransform.GetChild(i).CompareTag("Building"))
            {
                count++;
            }
        }
        gameState.BuildingCount = count;
        Debug.Log($"building count {gameState.BuildingCount}");
    }

    private LevelManager TryGetCurrentLevelManager()
    {
        LevelManager currentLevelManager = FindAnyObjectByType<LevelManager>();
        if (currentLevelManager != null)
        {
            return currentLevelManager;
        }
        return null;
    }
}
