using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBehavior : MonoBehaviour
{
    public void Primary(InputAction.CallbackContext context)
    {
        Debug.Log($"Player: Primary pressed");
    }

    public void Secondary(InputAction.CallbackContext context)
    {
        Debug.Log($"Player: Secondary pressed");
    }
}
