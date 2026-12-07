using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private CinemachineCamera playerCamera;
    [SerializeField] private CinemachineCameraOffset playerCameraOffset;
    private Rigidbody rigidbody;
    private Vector2 inputSlide;
    private Vector2 inputFly;
    private Vector3 velocity;

    private void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
        velocity = Vector3.zero;
    }

    private void FixedUpdate()
    {
        float fly = inputFly.y * playerStats.FlySpeed;
        Vector3 movement = new(
            inputSlide.x * playerStats.SlideSpeed, fly, inputSlide.y * playerStats.SlideSpeed
        );

        rigidbody.linearVelocity = Vector3.SmoothDamp(
            rigidbody.linearVelocity, movement, ref velocity, playerStats.MoveSmoothness
        );
        
        Vector3 clamped = rigidbody.position;
        clamped.y = Mathf.Clamp(clamped.y, playerStats.HeightClamps.x, playerStats.HeightClamps.y);
        rigidbody.position = clamped;
    }

    private void LateUpdate()
    {
        float value = (rigidbody.position.y-playerStats.HeightClamps.x)/(playerStats.HeightClamps.y-playerStats.HeightClamps.x);
        playerCamera.Lens.OrthographicSize = Mathf.Lerp(playerStats.MaxFovs.x, playerStats.MaxFovs.y, playerStats.CameraSmoothnessCurve.Evaluate(value));
        playerCameraOffset.Offset.y = Mathf.Lerp(playerStats.MaxViewOffsets.x, playerStats.MaxViewOffsets.y, playerStats.CameraSmoothnessCurve.Evaluate(value));;
    }

    public void Slide(InputAction.CallbackContext context)
    {
        inputSlide = context.ReadValue<Vector2>();
    }

    public void Fly(InputAction.CallbackContext context)
    {
        inputFly = context.ReadValue<Vector2>();
    }
}
