using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Debris : MonoBehaviour, IBeamable, IExplodable
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private DebrisEvent ev_DebrisCollect;
    [SerializeField] private int value;
    private Rigidbody rigidbody;
    private Transform target;
    private Vector3 targetPreviousPosition;
    private bool isBeamed;

    private void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
        rigidbody.useGravity = true;
        target = null;
        targetPreviousPosition = Vector3.zero;
        isBeamed = false;
    }

    private void FixedUpdate()
    {
        if (isBeamed)
            Beam();
        if (target != null)
            targetPreviousPosition = target.position;

    }

    private void Beam()
    {
        if (target == null) return;
        Vector3 targetPointDirection = target.position - transform.position;
        if (targetPreviousPosition == Vector3.zero)
            targetPreviousPosition = target.position;
        Vector3 targetMoveDirection = target.position - targetPreviousPosition;
        Vector3 movement;
        if (playerStats.UseBeamPullForce)
            movement = (targetPointDirection.normalized * playerStats.BeamForce) + (targetMoveDirection * playerStats.BeamPullForce);
        else
            movement = targetPointDirection.normalized * playerStats.BeamForce;
        // rigidbody.linearVelocity = movement;
        rigidbody.AddForce(movement, ForceMode.Acceleration);
        // Debug.Log($"[{gameObject.name}]: {targetPointDirection.normalized}, {targetMoveDirection.normalized}");
    }

    public void StartBeam(Transform point)
    {
        target = point;
        isBeamed = true;
        rigidbody.useGravity = false;
    }

    public void StopBeam()
    {
        isBeamed = false;
        rigidbody.useGravity = true;
        // rigidbody.linearVelocity = Vector3.zero;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Chute"))
        {
            Collect();
        }
    }

    public void Collect()
    {
        ev_DebrisCollect.Invoke(new DebrisEventOption { value = value });
        // Destroy self (sfx, particles)
        Destroy(gameObject);
    }
}
