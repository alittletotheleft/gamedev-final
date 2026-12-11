using UnityEngine;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(HealthComponent))]
[RequireComponent(typeof(DebrisComponent))]
[RequireComponent(typeof(ShakeComponent))]
[RequireComponent(typeof(ScoreComponent))]
public class PlasmaTurret : MonoBehaviour, IDamageable
{
    private Collider mainCollider;
    private HealthComponent health;
    private DebrisComponent debris;
    private ShakeComponent shake;
    private ScoreComponent score;

    [SerializeField] private SoundEffectEvent ev_SoundEffectPlay;
    [SerializeField] private SoundEffectData sfx_ShortDestroy;
    [SerializeField] private SoundEffectData sfx_Destroy;

    private void Awake()
    {
        mainCollider = GetComponent<Collider>();
        health = GetComponent<HealthComponent>();
        debris = GetComponent<DebrisComponent>();
        shake = GetComponent<ShakeComponent>();
        score = GetComponent<ScoreComponent>();
    }

    public void Damage(int value)
    {
        health.Damage(value);
        shake.Shake();
        ev_SoundEffectPlay.Invoke(new SoundEffectEventOption {
            data = sfx_ShortDestroy,
            position = transform.position,
            followTarget = transform
        });
    }

    public void Die()
    {
        debris.SpawnDebris(mainCollider.bounds);
        score.Increment();
        ev_SoundEffectPlay.Invoke(new SoundEffectEventOption {
            data = sfx_Destroy,
            position = transform.position,
            followTarget = transform
        });
        Destroy(gameObject);
    }
}
