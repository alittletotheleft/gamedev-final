using UnityEngine;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(HealthComponent))]
[RequireComponent(typeof(DebrisComponent))]
[RequireComponent(typeof(ShakeComponent))]
public class PlasmaTurret : MonoBehaviour, IDamageable
{
    private Collider mainCollider;
    private HealthComponent health;
    private DebrisComponent debris;
    private ShakeComponent shake;

    private void Awake()
    {
        mainCollider = GetComponent<Collider>();
        health = GetComponent<HealthComponent>();
        debris = GetComponent<DebrisComponent>();
        shake = GetComponent<ShakeComponent>();
    }

    public void Damage(int value)
    {
        // health.Health -= Mathf.Abs(value);
        health.Damage(value);
        shake.Shake();
    }

    public void Die()
    {
        debris.SpawnDebris(mainCollider.bounds);
        Destroy(gameObject);
    }
}
