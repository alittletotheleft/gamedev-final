using UnityEngine;

public class CollectComponent : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    // [SerializeField] private DebrisEvent ev_DebrisCollect;
    [SerializeField] private int value;
    
    // private void OnTriggerEnter(Collider other)
    // {
    //     if (other.CompareTag("Chute"))
    //     {
    //         Collect();
    //     }
    // }

    public void Collect()
    {
        playerStats.Debris += value;
        // ev_DebrisCollect.Invoke();
    }

    public void Collect(int customValue)
    {
        playerStats.Debris += customValue;
        // ev_DebrisCollect.Invoke();
    }
}