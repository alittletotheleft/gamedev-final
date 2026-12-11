using System;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class PlayerMovement : MonoBehaviour, ISpeedModifiable
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private CinemachineCamera playerCamera;
    [SerializeField] private CinemachineCameraOffset playerCameraOffset;
    [SerializeField] private SoundEffectEvent ev_SoundEffectPlay;
    [SerializeField] private SoundEffectData sfx_Slowed;
    private Rigidbody rigidbody;
    private Vector2 inputSlide;
    private Vector2 inputFly;
    private Vector3 velocity;
    private float speedModifier;
    private Coroutine speedModifierCoroutine;
    private float degree;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody>();
    }

    public void Initialize()
    {
        rigidbody.position = playerStats.StartingPosition;
        velocity = Vector3.zero;
        speedModifier = 1f;
        degree = 0f;
    }

    private void FixedUpdate()
    {
        if (GameManager.IsPaused) return;
        
        float fly = inputFly.y * playerStats.FlySpeed * speedModifier;
        Vector3 movement = new(
            inputSlide.x * playerStats.SlideSpeed * speedModifier, fly, inputSlide.y * playerStats.SlideSpeed * speedModifier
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
        if (GameManager.IsPaused) return;
        
        float value = (rigidbody.position.y - playerStats.HeightClamps.x) / (playerStats.HeightClamps.y - playerStats.HeightClamps.x);
        playerCamera.Lens.OrthographicSize = Mathf.Lerp(playerStats.MaxFovs.x, playerStats.MaxFovs.y, playerStats.CameraSmoothnessCurve.Evaluate(value));
        playerCameraOffset.Offset.y = Mathf.Lerp(playerStats.MaxViewOffsets.x, playerStats.MaxViewOffsets.y, playerStats.CameraSmoothnessCurve.Evaluate(value)); ;
        
        float dutchValue = Mathf.Sin(degree * playerStats.CameraDutchFrequency * Mathf.Deg2Rad) * playerStats.CameraDutchIntensity;
        playerCamera.Lens.Dutch = Mathf.SmoothStep(dutchValue, 0f, speedModifier);
        degree += 1f * Time.deltaTime;
        if (degree > 360f)
        {
            degree = 0f;
        }
    }

    public void Slide(InputAction.CallbackContext context)
    {
        inputSlide = context.ReadValue<Vector2>();
    }

    public void Fly(InputAction.CallbackContext context)
    {
        inputFly = context.ReadValue<Vector2>();
    }

    public void ModifySpeed(float modifier, float duration)
    {
        if (speedModifierCoroutine != null)
        {
            StopCoroutine(speedModifierCoroutine);
            speedModifierCoroutine = null;
        }
        if (modifier < 1f)
        {
            ev_SoundEffectPlay.Invoke(new SoundEffectEventOption {
                data = sfx_Slowed
            });
        }
        speedModifierCoroutine = StartCoroutine(ModifySpeedCoroutine(modifier, 1f, duration));
    }

    private IEnumerator ModifySpeedCoroutine(float a, float b, float duration)
    {
        float time = 0f;
        speedModifier = a;
        while (time < duration)
        {
            speedModifier = Mathf.Lerp(a, b, time / duration);
            time += Time.deltaTime;
            yield return null;
        }
        speedModifier = b;
        speedModifierCoroutine = null;
    }

    public void OnGameStarted()
    {
        Initialize();
    }
}
