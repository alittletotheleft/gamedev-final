using UnityEngine;
using UnityEngine.SceneManagement;

public class Bootstrapper : MonoBehaviour
{
    [SerializeField] private SceneReference scene;

    public void Awake()
    {
        SceneManager.LoadScene(scene.SceneName, LoadSceneMode.Additive);
        Destroy(gameObject);
    }
}
