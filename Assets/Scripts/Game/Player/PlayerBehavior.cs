using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBehavior : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private GameObject beam;
    [SerializeField] private GameObject debrisBall;
    private bool isDebrisBallOnCooldown;

    public void Initialize()
    {
        playerInput.SwitchCurrentActionMap("Player");
        beam.SetActive(false);
        isDebrisBallOnCooldown = false;
    }

    public void Beam(InputAction.CallbackContext context)
    {
        if (GameManager.IsPaused) return;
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
        if (GameManager.IsPaused) return;
        if (context.started)
        {
            // Debug.Log("[Player]: Primary started");
            if (playerStats.Debris > 0 && !isDebrisBallOnCooldown)
            {
                SpawnDebrisBall();
                // Debug.Log("[Player]: Debris ball spawned");
            }
        }
    }

    public void Secondary(InputAction.CallbackContext context)
    {
        if (GameManager.IsPaused) return;
    }

    public void SpawnDebrisBall()
    {
        GameObject go = Instantiate(debrisBall, transform.position, Quaternion.identity);
        DebrisBall ball = go.GetComponent<DebrisBall>();
        ball.Initialize(((float)playerStats.Debris)/playerStats.MaxDebris);
        playerStats.Debris = 0;
        StartCoroutine(DebrisBallCooldown());
    }

    private IEnumerator DebrisBallCooldown()
    {
        if (isDebrisBallOnCooldown) yield break;
        isDebrisBallOnCooldown = true;
        yield return new WaitForSeconds(playerStats.BallCooldown);
        isDebrisBallOnCooldown = false;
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
        // Debug.Log($"[Player]: Collected {option.value} debris ({playerStats.Debris})");
    }

    public void OnGameStarted()
    {
        Initialize();
    }

    public void OnGamePaused()
    {
        playerInput.SwitchCurrentActionMap("Pause"); 
    }

    public void OnGameUnpaused()
    {
        playerInput.SwitchCurrentActionMap("Player"); 
        beam.SetActive(false);
    }

    public void OnGameEnded()
    {
        playerInput.SwitchCurrentActionMap("Game Over"); 
    }
}
