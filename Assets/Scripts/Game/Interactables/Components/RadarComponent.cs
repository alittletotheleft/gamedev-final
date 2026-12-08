using UnityEngine;
using UnityEngine.Events;

public class RadarComponent : MonoBehaviour
{
    [SerializeField] private LayerMask radarMask;
    [SerializeField] private UnityEvent<Collider> enterResponse;
    [SerializeField] private UnityEvent<Collider> exitResponse;

    private void OnTriggerEnter(Collider other)
    {
        if ((radarMask & (1 << other.gameObject.layer)) != 0)
        {
            enterResponse.Invoke(other);    
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if ((radarMask & (1 << other.gameObject.layer)) != 0)
        {
            exitResponse.Invoke(other);    
        }
    }
}
