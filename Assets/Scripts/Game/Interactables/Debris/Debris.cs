using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(BeamComponent))]
[RequireComponent(typeof(CollectComponent))]
public class Debris : MonoBehaviour, IExplodable
{
    [SerializeField] private float lifetime = 30f;
    private BeamComponent beam;
    private CollectComponent collect;
    private Coroutine despawnCoroutine;

    private void Awake()
    {
        beam = GetComponent<BeamComponent>();
        collect = GetComponent<CollectComponent>();
        despawnCoroutine = null;
    }

    private void Start()
    {
        despawnCoroutine = StartCoroutine(Despawn());
    }

    private void OnEnable()
    {
        beam.Beamed += OnBeamed;
        beam.Unbeamed += OnUnbeamed;
    }

    private void OnDisable()
    {
        beam.Beamed -= OnBeamed;
        beam.Unbeamed -= OnUnbeamed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Chute"))
        {
            Die();
        }
    }

    private void Die()
    {
        collect.Collect();
        Destroy(gameObject);
    }

    private IEnumerator Despawn()
    {
        yield return new WaitForSeconds(lifetime);
        Destroy(gameObject);
    }
    
    public void OnBeamed()
    {
        if (despawnCoroutine != null)
        {
            StopCoroutine(despawnCoroutine);
        }
        despawnCoroutine = null;
    }

    public void OnUnbeamed()
    {
        if (despawnCoroutine != null)
        {
            StopCoroutine(despawnCoroutine);
            despawnCoroutine = null;
        }
        despawnCoroutine = StartCoroutine(Despawn());
    }
}
