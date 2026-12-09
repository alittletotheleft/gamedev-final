using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class DebrisComponent : MonoBehaviour
{
    [SerializeField] private GameState gameState;
    [SerializeField] private GameObject[] debrisList;
    [SerializeField] private Vector2Int debrisCountRange = new(8, 12);
    [SerializeField] private float explosionForce = 5f;
    [SerializeField] private float explosionUpwardModifier = 3f;

    public void SpawnDebris(Bounds bounds)
    {
        if (debrisList.Length == 0)
        {
            Debug.LogWarning($"[{gameObject.name}]: No debris objects were found to initialize.");
            return;
        }

        int debrisCount = Random.Range(debrisCountRange.x, debrisCountRange.y + 1);
        for (int i = 0; i < debrisCount; i++)
        {
            GameObject randomDebris = debrisList[Random.Range(0, debrisList.Length)];
            Vector3 randomPosition = new(
                Random.Range(bounds.min.x, bounds.max.x),
                Random.Range(bounds.min.y, bounds.max.y),
                Random.Range(bounds.min.z, bounds.max.z)
            );

            GameObject go = Instantiate(randomDebris, randomPosition, Quaternion.identity);
            Rigidbody rb = go.GetComponent<Rigidbody>();
            if (rb == null)
            {
                Debug.LogWarning($"[{gameObject.name}]: Could not find Rigidbody on {randomDebris.name}.");
                continue;
            }
            float explosionRadius = Mathf.Max(bounds.min.x, bounds.min.z, bounds.max.x, bounds.max.z);
            rb.AddExplosionForce(explosionForce, transform.position, explosionRadius, explosionUpwardModifier, ForceMode.Impulse);
        
            // Move to level scene for easier unloading
            Scene currentLevelScene = SceneManager.GetSceneByName(gameState.CurrentLevel.Scene.SceneName);
            if (currentLevelScene.IsValid() && currentLevelScene.isLoaded)
            {
                SceneManager.MoveGameObjectToScene(go, currentLevelScene);
            }
        }
    }
}