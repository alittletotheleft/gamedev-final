    using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Sub-managers")]
    [SerializeField] private LevelLoader levelLoader;
    [SerializeField] private GameUIManager gameUIManager;

    [Header("Data")]
    [SerializeField] private GameState gameState;
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private SceneReference gameCore;
    [SerializeField] private LevelData defaultLevel;
    [SerializeField] private VoidEvent ev_GameStart;
    [SerializeField] private VoidEvent ev_GameEnd;
    [SerializeField] private VoidEvent ev_GamePause;
    [SerializeField] private VoidEvent ev_GameUnpause;
    [SerializeField] private SceneEvent ev_SceneLoad;
    [SerializeField] private SceneReference mainMenuScene;
    public static bool IsRunning { get; private set; }
    public static bool IsPaused { get; private set; }

    [Header("Audio")]
    [SerializeField] private MusicEvent ev_MusicPlay;
    [SerializeField] private SoundEffectEvent ev_SoundEffectPlay;
    [SerializeField] private MusicData mus_Game;
    [SerializeField] private SoundEffectData sfx_Pause;

    private void Start()
    {
        InitializeLevel();
    }

    private void Update()
    {
        if (!IsRunning || IsPaused) return;
        gameState.CurrentLevelTime -= Time.deltaTime;
    }

    private void InitializeLevel()
    {
        LevelManager levelManager = gameState.TryGetCurrentLevelManager();
        if (levelManager == null)
        {
            // Load a fuckin level
            StartCoroutine(LoadLevel(defaultLevel, false));
            return;
        }
        InitializeData();
        StartGame();
    }

    private IEnumerator LoadLevel(LevelData level, bool unloadCurrent)
    {
        EnsureCoreSceneActive();
        if (unloadCurrent && gameState.CurrentLevel != null)
        {
            yield return SceneManager.UnloadSceneAsync(gameState.CurrentLevel.Scene.SceneName);
            gameState.CurrentLevel = null;
        }
        yield return SceneManager.LoadSceneAsync(level.Scene.SceneName, LoadSceneMode.Additive);
        InitializeData();
        StartGame();
    }

    private void EnsureCoreSceneActive()
    {
        Scene coreScene = SceneManager.GetSceneByName(gameCore.SceneName);
        if (coreScene.IsValid() && SceneManager.GetActiveScene() != coreScene)
        {
            SceneManager.SetActiveScene(coreScene);
        }
    }

    private void InitializeData()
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
        ev_MusicPlay.Invoke(new MusicEventOption {
            data = mus_Game,
            crossfadeDuration = 0f
        });
        Debug.Log($"{IsRunning} {IsPaused}");
        Debug.Log($"{Time.timeScale}");
    }

    private void EndGame()
    {
        ev_GameEnd.Invoke();
        gameUIManager.GameOver();
        IsRunning = false;
    }

    public void Pause(InputAction.CallbackContext context)
    {
        if (!IsRunning) return;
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
        ev_GamePause.Invoke();
        ev_SoundEffectPlay.Invoke(new SoundEffectEventOption {
            data = sfx_Pause
        });
    }

    public void OnGameUnpaused()
    {
        Time.timeScale = 1f;
        IsPaused = false;
        gameUIManager.Unpause();
        ev_GameUnpause.Invoke();
        ev_SoundEffectPlay.Invoke(new SoundEffectEventOption {
            data = sfx_Pause
        });
    }

    public void OnTimeChanged()
    {
        if (gameState.CurrentLevelTime <= 0f)
        {
            EndGame();
        }
    }

    public void OnGameRestarted()
    {
        StartCoroutine(LoadLevel(gameState.CurrentLevel, true));
    }

    public void OnGameExited()
    {
        Time.timeScale = 1f;
        ev_SceneLoad.Invoke(new SceneEventOption {
            sceneReference = mainMenuScene,
            setActive = true
        });
    }
}
