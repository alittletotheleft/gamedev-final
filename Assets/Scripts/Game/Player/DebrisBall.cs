using UnityEngine;

public class DebrisBall : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private LayerMask explosionMask = new();
    [SerializeField] private SoundEffectEvent ev_SoundEffectPlay;
    [SerializeField] private SoundEffectData sfx_Explode;
    private float powerLevel;

    public void Initialize(float level)
    {
        powerLevel = level;
    }

    private void Update()
    {
        transform.Translate(Physics.gravity * Time.deltaTime);
    }

    private void Explode()
    {
        float actualExplosionForce = Mathf.Lerp(playerStats.BallExplosionForceRange.x, playerStats.BallExplosionForceRange.y, powerLevel);
        float actualExplosionUpwardsModifier = Mathf.Lerp(playerStats.BallExplosionUpwardsModifierRange.x, playerStats.BallExplosionUpwardsModifierRange.y, powerLevel);
        float actualExplosionRadius = Mathf.Lerp(playerStats.BallExplosionRadiusRange.x, playerStats.BallExplosionRadiusRange.y, powerLevel);
        int actualExplosionDamage = Mathf.FloorToInt(Mathf.Lerp(playerStats.MaxBallExplosionDamageRange.x, playerStats.MaxBallExplosionDamageRange.y, powerLevel));

        // if (Physics.OverlapSphereNonAlloc(transform.position, playerStats.BallExplosionRadius, cols, explosionMask) > 0)
        Collider[] cols = Physics.OverlapSphere(transform.position, actualExplosionRadius, explosionMask);
        if (cols.Length > 0)
        {
            foreach (Collider col in cols)
            {
                // Try damaging them
                if (col.TryGetComponent(out IDamageable damageable))
                {
                    damageable.Damage(actualExplosionDamage);
                }

                // Try blowing em back
                Rigidbody rigidbody = col.attachedRigidbody;
                if (rigidbody != null)
                {
                    if (!rigidbody.TryGetComponent(out IExplodable explodable)) continue;
                    rigidbody.AddExplosionForce(
                        actualExplosionForce,
                        transform.position,
                        actualExplosionRadius,
                        actualExplosionUpwardsModifier,
                        ForceMode.Impulse
                    );
                }
            }
        }

        ev_SoundEffectPlay.Invoke(new SoundEffectEventOption {
            data = sfx_Explode,
            position = transform.position,
            followTarget = transform
        });
        Destroy(gameObject);
    }

    public void OnTriggerEnter(Collider other)
    {
        // Debug.Log($"[{gameObject.name}]: Trigger enter ({other.gameObject.name})");
        if ((explosionMask & (1 << other.gameObject.layer)) != 0)
        {
            if (other.CompareTag("Debris")) return;
            // Debug.Log($"[{gameObject.name}]: GONNA EXPLODE");
            Explode();
        }
    }

    public void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(transform.position, playerStats.BallExplosionRadiusRange.y);
    }
}
