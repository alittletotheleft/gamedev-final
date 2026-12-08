using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Game State", menuName = "ScriptableObjects/Data/Game State")]
public class GameState : ScriptableObject
{
    private LevelData currentLevel;
    public LevelData CurrentLevel { get => currentLevel; set { currentLevel = value; } }
    private float currentLevelTime;
    public float CurrentLevelTime { get => currentLevelTime; set { currentLevelTime = Mathf.Clamp(value, 0f, Mathf.Infinity); } }
    private int buildingCount;
    public int BuildingCount { get => buildingCount; set { buildingCount = Mathf.Clamp(value, 0, 100000); } }
}
