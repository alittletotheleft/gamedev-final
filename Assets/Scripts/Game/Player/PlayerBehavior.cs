using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBehavior : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private GameObject beam;

    private void Start()
    {
        beam.SetActive(false);
        playerStats.IsBeamDamageOnCooldown = false;
        playerStats.Debris = 0;
    }
    
    public void Beam(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            beam.SetActive(true);
        }
        else if (context.canceled)
        {
            beam.SetActive(false);
        }
    }

    public void Primary(InputAction.CallbackContext context)
    {
        
    }

    public void Secondary(InputAction.CallbackContext context)
    {
        
    }

    public void OnBeamDamage()
    {
        if (playerStats.IsBeamDamageOnCooldown) return;
        StartCoroutine(BeamCooldown());
    }

    private IEnumerator BeamCooldown()
    {
        playerStats.IsBeamDamageOnCooldown = true;
        yield return new WaitForSeconds(playerStats.BeamDamageCooldown);
        playerStats.IsBeamDamageOnCooldown = false;
    }
    
    public void OnDebrisCollect(DebrisEventOption option)
    {
        playerStats.Debris += option.value;
        Debug.Log($"[Player]: Collected {option.value} debris ({playerStats.Debris})");
    }
}
