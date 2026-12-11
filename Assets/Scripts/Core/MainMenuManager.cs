using UnityEngine;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private SceneEvent ev_SceneLoad;
    [SerializeField] private SceneReference gameCoreScene;
    [SerializeField] private TMP_Text versionText;
    [Space]
    [SerializeField] private MusicEvent ev_MusicPlay;
    [SerializeField] private MusicData mus_Game;

    private void Start()
    {
        versionText.SetText($"{Application.version}");
        ev_MusicPlay.Invoke(new MusicEventOption {
            data = mus_Game,
            crossfadeDuration = 0f
        });
    }

    public void OnPlayed()
    {
        ev_SceneLoad.Invoke(new SceneEventOption {
            sceneReference = gameCoreScene,
            setActive = true
        });
    }

    public void OnExited()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
