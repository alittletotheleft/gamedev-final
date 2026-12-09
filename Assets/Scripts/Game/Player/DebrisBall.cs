using UnityEngine;

public class DebrisBall : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private LayerMask explosionMask = new();
    private float powerLevel;
    private float tes;

    public void Initialize(float level)
    {
        powerLevel = level;
        tes = Mathf.Lerp(playerStats.BallExplosionRadiusRange.x, playerStats.BallExplosionRadiusRange.y, powerLevel);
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
        // float actualExplosionRadius = playerStats.BallExplosionRadius;
        int actualExplosionDamage = Mathf.FloorToInt(Mathf.Lerp(playerStats.MaxBallExplosionDamageRange.x, playerStats.MaxBallExplosionDamageRange.y, powerLevel));

        // Collider[] cols = new Collider[32];
        // if (Physics.OverlapSphereNonAlloc(transform.position, playerStats.BallExplosionRadius, cols, explosionMask) > 0)
        Collider[] cols = Physics.OverlapSphere(transform.position, actualExplosionRadius, explosionMask);
        if (cols.Length > 0)
        {
            foreach (Collider col in cols)
            {
                // Debug.Log($"[{gameObject.name}]: Collider {col.gameObject.name}");

                // Try damaging them
                if (col.TryGetComponent(out IDamageable damageable))
                {
                    damageable.Damage(actualExplosionDamage);
                }

                // Try blowing em back
                Rigidbody rigidbody = col.attachedRigidbody;
                if (rigidbody != null)
                {
                    // Debug.Log($"> {col.gameObject.name}'s rigidbody: {rigidbody.gameObject.name}");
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
        // else
        // {
        //     // Debug.Log($"[{gameObject.name}]: No nearby colliders :(");
        // }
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
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(transform.position, tes);
    }
}
