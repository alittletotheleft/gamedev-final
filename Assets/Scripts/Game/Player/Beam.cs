using System.Collections;
using UnityEngine;

public class Beam : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private VoidEvent ev_BeamDamage;
    
    private void OnTriggerStay(Collider other)
    {
        IDamageable damageable = other.GetComponent<IDamageable>();
        if (other.GetComponent<IDamageable>() != null)
        {
            if (playerStats.IsBeamOnCooldown) return;
            Debug.Log($"[Beam]: Dealing damage to {other.gameObject.name}.");
            damageable.Damage(playerStats.BeamDamage);
            ev_BeamDamage.Invoke();
        }
    }
}
