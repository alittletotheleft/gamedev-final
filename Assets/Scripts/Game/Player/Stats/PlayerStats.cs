using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "Player Stats", menuName = "ScriptableObjects/Data/Player Stats")]
public class PlayerStats : ScriptableObject
{
    [Header("Events")]
    [SerializeField] private VoidEvent ev_DebrisChange;
    
    [Header("Movement")]
    [SerializeField] private Vector3 startingPosition;
    public Vector3 StartingPosition { get => startingPosition; }
    [SerializeField] private float slideSpeed = 100f;
    public float SlideSpeed { get => slideSpeed; }
    [SerializeField] private float flySpeed = 100f;
    public float FlySpeed { get => flySpeed; }
    [Min(0f)]
    [SerializeField] private float moveSmoothness = 0.25f;
    public float MoveSmoothness { get => moveSmoothness; }
    [SerializeField] private Vector2 heightClamps = new(0f, 10f);
    public Vector2 HeightClamps { get => heightClamps; }
    [SerializeField] private Vector2 maxFovs = new(15f, 40f);
    public Vector2 MaxFovs { get => maxFovs; }
    [SerializeField] private Vector2 maxViewOffsets = new(-3f, -7f);
    public Vector2 MaxViewOffsets { get => maxViewOffsets; }
    [SerializeField] private AnimationCurve cameraSmoothnessCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
    public AnimationCurve CameraSmoothnessCurve { get => cameraSmoothnessCurve; }
    [SerializeField] private float cameraDutchIntensity = 8f;
    public float CameraDutchIntensity { get => cameraDutchIntensity; }
    [SerializeField] private float cameraDutchFrequency = 4f;
    public float CameraDutchFrequency { get => cameraDutchFrequency; }

    [Header("Gameplay")]

    [Header("Debris")]
    [SerializeField] private int maxDebris = 15;
    public int MaxDebris { get => maxDebris; }
    private int debris;
    public int Debris
    {
        get => debris;
        set
        {
            debris = Mathf.Clamp(value, 0, maxDebris);
            ev_DebrisChange.Invoke();
        }
    }

    [Header("Debris Ball")]
    [SerializeField] private Vector2 ballExplosionForceRange = new(3f, 15f);
    public Vector2 BallExplosionForceRange { get => ballExplosionForceRange; }
    [SerializeField] private Vector2 ballExplosionUpwardsModifierRange = new(3f, 15f);
    public Vector2 BallExplosionUpwardsModifierRange { get => ballExplosionUpwardsModifierRange; }
    [SerializeField] private Vector2 ballExplosionRadiusRange = new(10f, 25f);
    public Vector2 BallExplosionRadiusRange { get => ballExplosionRadiusRange; }
    [SerializeField] private Vector2Int maxBallExplosionDamageRange = new(1, 10);
    public Vector2Int MaxBallExplosionDamageRange { get => maxBallExplosionDamageRange; }
    [SerializeField] private float ballCooldown = 1f;
    public float BallCooldown { get => ballCooldown; }

    [Header("Beam")]
    [SerializeField] private int beamDamage = 1;
    public int BeamDamage { get => beamDamage; }
    [SerializeField] private float beamDamageCooldown = 0.25f;
    public float BeamDamageCooldown { get => beamDamageCooldown; }
    private bool isBeamDamageOnCooldown;
    public bool IsBeamDamageOnCooldown { get => isBeamDamageOnCooldown; set { isBeamDamageOnCooldown = value; } }
    [Tooltip("For pulling objects upwards into the player's chute")]
    [SerializeField] private float beamForce = 10f;
    public float BeamForce { get => beamForce; }
    [Tooltip("For pulling objects along with the beam when the player moves")]
    [SerializeField] private bool useBeamPullForce = false;
    public bool UseBeamPullForce { get => useBeamPullForce; }
    [SerializeField] private float beamPullForce = 50f;
    public float BeamPullForce { get => beamPullForce; }

    public void Initialize()
    {
        Debris = 0;
        IsBeamDamageOnCooldown = false;
    }
}
