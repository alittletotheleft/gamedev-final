using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GameUIManager : MonoBehaviour
{
    [SerializeField] private GameState gameState;
    [SerializeField] private PlayerStats playerStats;
    [Space]
    [SerializeField] private CanvasGroup gameUI;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text levelProgressionText;
    [SerializeField] private Slider levelProgressionSlider;
    [SerializeField] private TMP_Text debrisText;
    [SerializeField] private Slider debrisSlider;
    [Space]
    [SerializeField] private CanvasGroup pauseUI;
    [Space]
    [SerializeField] private CanvasGroup gameOverUI;
    [Space]
    [SerializeField] private CanvasGroup levelCompleteUI;

    public void Initialize()
    {
        gameUI.gameObject.SetActive(true);
        pauseUI.gameObject.SetActive(false);
        gameOverUI.gameObject.SetActive(false);
        levelCompleteUI.gameObject.SetActive(false);

        UpdateScore();
        UpdateTime();
        UpdateLevelProgression();
        UpdateDebris();
    }

    private void UpdateScore()
    {
        scoreText.SetText($"{gameState.Score:D8}");
    }

    private void UpdateTime()
    {
        timeText.SetText($"{Mathf.CeilToInt(gameState.CurrentLevelTime) / 60:D1}:{Mathf.CeilToInt(gameState.CurrentLevelTime) % 60:D2}");
    }

    private void UpdateLevelProgression()
    {
        // Debug.Log($"[GameUI]: {gameState.BuildingCount}, {gameState.MaxBuildingCount}, {gameState.BuildingProgression}");
        levelProgressionText.SetText($"{100 - Mathf.FloorToInt(gameState.BuildingProgression * 100)}%");
        levelProgressionSlider.value = gameState.MaxBuildingCount - gameState.BuildingCount;
        levelProgressionSlider.maxValue = gameState.MaxBuildingCount;
    }

    private void UpdateDebris()
    {
        debrisText.SetText($"{playerStats.Debris} / {playerStats.MaxDebris}");
        debrisSlider.value = playerStats.Debris;
        debrisSlider.maxValue = playerStats.MaxDebris;
    }

    public void Pause()
    {
        pauseUI.gameObject.SetActive(true);
    }

    public void Unpause()
    {
        pauseUI.gameObject.SetActive(false);
    }

    // public void OnGameStart()
    // {
    //     Initialize();
    // }

    public void OnScoreChanged()
    {
        UpdateScore();
    }

    public void OnTimeChanged()
    {
        UpdateTime();
    }

    public void OnDebrisChanged()
    {
        UpdateDebris();
    }

    public void OnBuildingDestroyed(BuildingEventOption option)
    {
        UpdateLevelProgression();
    }

    // public void OnDebrisCollected(DebrisEventOption option)
    // {
    //     UpdateDebris();
    // }
}
