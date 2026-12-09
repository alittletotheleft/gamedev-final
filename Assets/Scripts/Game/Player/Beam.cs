using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Beam : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private VoidEvent ev_BeamDamage;
    [SerializeField] private Transform beamPoint;
    private HashSet<IBeamable> beamed;

    private void Start()
    {
        beamed = new();
    }

    private void OnTriggerStay(Collider other)
    {
        if (GameManager.IsPaused) return;
        IDamageable damageable = other.GetComponent<IDamageable>();
        if (damageable != null)
        {
            if (playerStats.IsBeamDamageOnCooldown) return;
            // Debug.Log($"[Beam]: Dealing damage to {other.gameObject.name}.");
            damageable.Damage(playerStats.BeamDamage);
            ev_BeamDamage.Invoke();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (GameManager.IsPaused) return;
        Rigidbody rb = other.attachedRigidbody;
        if (rb == null) return;

        if (rb.gameObject.TryGetComponent(out IBeamable beamable))
        {
            beamed.Add(beamable);
            beamable.StartBeam(beamPoint);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (GameManager.IsPaused) return;
        Rigidbody rb = other.attachedRigidbody;
        if (rb == null) return;
        
        if (rb.gameObject.TryGetComponent(out IBeamable beamable))
        {
            beamed.Remove(beamable);
            beamable.StopBeam();
        }
    }

    // PhysX does not activate OnTriggerExit if the Beam is disabled via SetActive()
    // Box2D did, so I thought I could just copy my old code
    // Welp
    private void OnDisable()
    {
        if (GameManager.IsPaused) return;
        if (beamed == null || beamed.Count == 0) return;
        beamed.RemoveWhere(beamable => (beamable as Object) == null);
        foreach (IBeamable beamable in beamed)
        {
            beamable?.StopBeam();
        }
        beamed.Clear();
    }
}
