// The great thing about making something once
// Is that you don't have to make it again!
// Hopefully

using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private SceneReference coreScene;
    [SerializeField] private SceneReference defaultScene;
    private bool isLoading;

    private void Awake()
    {
        isLoading = false;
    }

    private void Start()
    {
        if (SceneManager.sceneCount == 1)
        {
            StartCoroutine(LoadNewScene(new SceneEventOption { sceneReference = defaultScene }));
        }
    }

    private void EnsureCoreActiveScene()
    {
        Scene core = SceneManager.GetSceneByName(coreScene.SceneName);
        if (SceneManager.GetActiveScene() != core)
        {
            SceneManager.SetActiveScene(core);
        }
    }

    private IEnumerator UnloadAllScenes()
    {
        Scene core = SceneManager.GetSceneByName(coreScene.SceneName);
        for (int i = SceneManager.sceneCount - 1; i >= 0; i--)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (!scene.IsValid() || scene == core)
            {
                continue;
            }
            yield return SceneManager.UnloadSceneAsync(scene);
        }
    }

    private IEnumerator LoadNewScene(SceneEventOption options)
    {
        isLoading = true;

        EnsureCoreActiveScene();
        Debug.Log($"{name}: Unloading all scenes...");
        yield return StartCoroutine(UnloadAllScenes());
        Debug.Log($"{name}: Loading new scene \"{options.sceneReference.SceneName}\"...");
        yield return SceneManager.LoadSceneAsync(options.sceneReference.SceneName, LoadSceneMode.Additive);

        isLoading = false;
    }

    public void OnSceneLoad(SceneEventOption options)
    {
        if (isLoading) return;
        StartCoroutine(LoadNewScene(options));
    }
}