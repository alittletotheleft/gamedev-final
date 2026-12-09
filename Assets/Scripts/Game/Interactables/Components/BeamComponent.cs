using System;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody))]
public class BeamComponent : MonoBehaviour, IBeamable
{
    [SerializeField] private PlayerStats playerStats;
    // [SerializeField] private UnityEvent beamed;
    // [SerializeField] private UnityEvent unbeamed;
    private Rigidbody rigidbody;
    private Transform target;
    private Vector3 targetPreviousPosition;
    private bool isBeamed;
    public bool IsBeamed { get => isBeamed; }
    public event Action Beamed;
    public event Action Unbeamed;

    private void Awake()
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

        rigidbody.AddForce(movement, ForceMode.Acceleration);
    }

    public void StartBeam(Transform point)
    {
        target = point;
        isBeamed = true;
        rigidbody.useGravity = false;
        Beamed?.Invoke();
    }

    public void StopBeam()
    {
        isBeamed = false;
        rigidbody.useGravity = true;
        Unbeamed?.Invoke();
    }
}