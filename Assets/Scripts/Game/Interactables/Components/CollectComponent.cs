using UnityEngine;

public class CollectComponent : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    // [SerializeField] private DebrisEvent ev_DebrisCollect;
    [SerializeField] private int value;
    [SerializeField] private SoundEffectEvent ev_SoundEffectPlay;
    [SerializeField] private SoundEffectData sfx_Collect;
    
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
        ev_SoundEffectPlay.Invoke(new SoundEffectEventOption {
            data = sfx_Collect,
            position = transform.position,
            followTarget = transform
        });
    }

    public void Collect(int customValue)
    {
        playerStats.Debris += customValue;
        // ev_DebrisCollect.Invoke();
        ev_SoundEffectPlay.Invoke(new SoundEffectEventOption {
            data = sfx_Collect,
            position = transform.position,
            followTarget = transform
        });
    }
}