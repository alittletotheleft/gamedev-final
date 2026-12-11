using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-100)]
public class Bootstrapper : MonoBehaviour
{
    [SerializeField] private SceneReference scene;

    public void Awake()
    {
        if (!SceneManager.GetSceneByName(scene.SceneName).isLoaded)
        {
            SceneManager.LoadScene(scene.SceneName, LoadSceneMode.Additive);
        }
        Destroy(gameObject);
    }
}
