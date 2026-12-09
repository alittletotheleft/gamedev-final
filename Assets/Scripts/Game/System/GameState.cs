using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Game State", menuName = "ScriptableObjects/Data/Game State")]
public class GameState : ScriptableObject
{
    [Header("Events")]
    [SerializeField] private VoidEvent ev_TimeChange;
    [SerializeField] private VoidEvent ev_ScoreChange;

    private LevelData currentLevel;
    public LevelData CurrentLevel { get => currentLevel; set { currentLevel = value; } }
    private int score;
    public int Score
    {
        get => score;
        set
        {
            score = Mathf.Clamp(value, 0, value);
            ev_ScoreChange.Invoke();
        }
    }
    private float currentLevelTime;
    private float previousLevelTime;
    public float CurrentLevelTime
    {
        get => currentLevelTime;
        set
        {
            currentLevelTime = Mathf.Clamp(value, 0f, value);
            if (Mathf.CeilToInt(currentLevelTime) != Mathf.CeilToInt(previousLevelTime))
            {
                ev_TimeChange.Invoke();
                previousLevelTime = currentLevelTime;
            }
        }
    }
    private int maxBuildingCount;
    public int MaxBuildingCount { get => maxBuildingCount; set { maxBuildingCount = Mathf.Clamp(value, 0, value); } }
    private int buildingCount;
    public int BuildingCount { get => buildingCount; set { buildingCount = Mathf.Clamp(value, 0, maxBuildingCount); } }
    public float BuildingProgression { get => (float)buildingCount / maxBuildingCount; }
    private bool isGameRunning;
    public bool IsGameRunning { get => isGameRunning; set { isGameRunning = value; } }

    public void Initialize()
    {
        // Find current level
        LevelManager currentLevelManager = TryGetCurrentLevelManager();
        if (currentLevelManager == null)
        {
            Debug.LogError("[Game] ERROR: Could not find current level manager. Help");
        }

        currentLevel = currentLevelManager.Level;
        currentLevelTime = CurrentLevel.LevelTime;
        previousLevelTime = currentLevelTime;
        Score = 0;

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
        buildingCount = count;
        maxBuildingCount = count;
        // Debug.Log($"[GameState]: {mapTransform.childCount}, {BuildingCount}, {MaxBuildingCount}, {BuildingProgression}");

        IsGameRunning = false;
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
