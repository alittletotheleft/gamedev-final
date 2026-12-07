using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "Player Stats", menuName = "ScriptableObjects/Data/Player Stats")]
public class PlayerStats : ScriptableObject
{
    [Header("Movement")]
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

    [Header("Gameplay")]
    [SerializeField] private int maxDebris = 15;
    public int MaxDebris { get => maxDebris; }
    private int debris;
    public int Debris { get => debris; set { debris = Mathf.Clamp(value, 0, maxDebris); } }
    [SerializeField] private int beamDamage = 1;
    public int BeamDamage { get => beamDamage; }
    [SerializeField] private float beamCooldown = 0.25f;
    public float BeamCooldown { get => beamCooldown; }
    private bool isBeamOnCooldown;
    public bool IsBeamOnCooldown { get => isBeamOnCooldown; set { isBeamOnCooldown = value; } }
    [SerializeField] private float beamSpeed = 10f;
    public float BeamSpeed { get => beamSpeed; }
    [SerializeField] private bool useBeamPullForce = false;
    public bool UseBeamPullForce { get => useBeamPullForce; }
    [SerializeField] private float beamPullForce = 50f;
    public float BeamPullForce { get => beamPullForce; }
}
