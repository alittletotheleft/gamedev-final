using System.Collections;
using UnityEditor.TerrainTools;
using UnityEngine;
using UnityEngine.Animations;
using Random = UnityEngine.Random;

public class Building : MonoBehaviour, IDamageable
{
    [SerializeField] private Collider mainCollider;
    [SerializeField] private int baseHealth = 20;
    [SerializeField] private float shakeIntensity = 1f;
    [SerializeField] private float shakeDuration = 0.35f;
    [SerializeField] private AnimationCurve shakeCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);
    [SerializeField] private float explosionForce = 5f;
    [SerializeField] private float explosionUpwardModifier = 3f;
    [SerializeField] private GameObject[] debrisList;
    [SerializeField] private Vector2Int debrisCountRange = new(8, 12);
    private Vector3 originalPosition;
    private int health;
    private Coroutine shakeCoroutine;

    private void Start()
    {
        originalPosition = transform.position;
        health = baseHealth;
        shakeCoroutine = null;
    }

    public void Damage(int damageValue)
    {
        health -= damageValue;
        if (health <= 0)
        {
            Debug.Log($"[{gameObject.name}]: I have died.");
            DestroySelf();
            return;
        }
        
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
        }
        shakeCoroutine = StartCoroutine(Shake());
        Debug.Log($"[{gameObject.name}]: Health: {health}");
    }

    private IEnumerator Shake()
    {
        float time = 0f;
        while (time < shakeDuration)
        {
            float actualIntensity = Mathf.Lerp(0f, shakeIntensity, shakeCurve.Evaluate(time / shakeDuration));
            Vector3 shakePosition = new(
                Random.Range(originalPosition.x - actualIntensity, originalPosition.x + actualIntensity),
                Random.Range(originalPosition.y - actualIntensity, originalPosition.y + actualIntensity),
                Random.Range(originalPosition.z - actualIntensity, originalPosition.z + actualIntensity)
            );
            transform.position = shakePosition;
            time += Time.deltaTime;
            yield return null;
        }
        transform.position = originalPosition;
        shakeCoroutine = null;
    }

    private void SpawnDebris()
    {
        int debrisCount = Random.Range(debrisCountRange.x, debrisCountRange.y + 1);
        for (int i = 0; i < debrisCount; i++)
        {
            GameObject randomDebris = debrisList[Random.Range(0, debrisList.Length)];
            Vector3 randomPosition = new(
                Random.Range(mainCollider.bounds.min.x, mainCollider.bounds.max.x),
                Random.Range(mainCollider.bounds.min.y, mainCollider.bounds.max.y),
                Random.Range(mainCollider.bounds.min.z, mainCollider.bounds.max.z)
            );

            GameObject go = Instantiate(randomDebris, randomPosition, Quaternion.identity);
            Rigidbody rb = go.GetComponent<Rigidbody>();
            if (rb == null)
            {
                Debug.LogWarning($"[{gameObject.name}]: Could not find Rigidbody on {randomDebris.name}.");
                continue;
            }
            float explosionRadius = Mathf.Max(mainCollider.bounds.min.x, mainCollider.bounds.min.z, mainCollider.bounds.max.x, mainCollider.bounds.max.z);
            rb.AddExplosionForce(explosionForce, transform.position, explosionRadius, explosionUpwardModifier, ForceMode.Impulse);
        }
    }

    private void DestroySelf()
    {
        SpawnDebris();
        StopAllCoroutines();
        Destroy(gameObject);
    }
}