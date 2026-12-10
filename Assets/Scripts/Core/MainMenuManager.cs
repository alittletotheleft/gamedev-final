using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private SceneEvent ev_SceneLoad;
    [SerializeField] private SceneReference gameCoreScene;
    // [SerializeField] private Canvas settingsUI;

    private void Start()
    {
        // if (settingsUI != null)
        //     settingsUI.gameObject.SetActive(false);
    }

    public void OnPlayed()
    {
        ev_SceneLoad.Invoke(new SceneEventOption
            {
                sceneReference = gameCoreScene,
                setActive = true
            }
        );
    }

    // public void OnSettingsOpened()
    // {
    //     if (settingsUI != null)
    //         settingsUI.gameObject.SetActive(true);
    // }


    // public void OnSettingsClosed()
    // {
    //     if (settingsUI != null)
    //         settingsUI.gameObject.SetActive(false);
    // }

    public void OnExited()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
