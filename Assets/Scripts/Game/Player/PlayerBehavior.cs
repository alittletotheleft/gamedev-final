using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBehavior : MonoBehaviour
{
    [SerializeField] private GameObject beam;
    // private bool isBeaming;

    private void Start()
    {
        // isBeaming = false;
        beam.SetActive(false);
    }
    
    public void Beam(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            // isBeaming = true;
            beam.SetActive(true);
        }
        else if (context.canceled)
        {
            // isBeaming = false;
            beam.SetActive(false);
        }
    }

    public void Primary(InputAction.CallbackContext context)
    {
        
    }

    public void Secondary(InputAction.CallbackContext context)
    {
        
    }
}
