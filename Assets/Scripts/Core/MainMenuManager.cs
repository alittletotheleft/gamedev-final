using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private SceneEvent ev_SceneLoad;
    [SerializeField] private SceneReference gameCoreScene;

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
