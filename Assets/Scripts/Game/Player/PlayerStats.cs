using UnityEngine;

[CreateAssetMenu(fileName = "Player Stats", menuName = "ScriptableObjects/Data/Player Stats")]
public class PlayerStats : ScriptableObject
{
    [Header("Movement")]
    [SerializeField] private float slideSpeed = 100f;
    [SerializeField] private float flySpeed = 100f;
    [Min(0f)] 
    [SerializeField] private float moveSmoothness = 0.25f;
    [SerializeField] private Vector2 heightClamps = new(0f, 10f);
    public float SlideSpeed { get => slideSpeed; }
    public float FlySpeed { get => flySpeed; }
    public float MoveSmoothness { get => moveSmoothness; }
    public Vector2 HeightClamps { get => heightClamps; }

    [Header("Gameplay")]
    [SerializeField] private int maxDebris = 10;
    private int debris;
    public int MaxDebris { get => maxDebris; }
    public int Debris
    {
        get => debris;
        set
        {
            debris = Mathf.Clamp(value, 0, maxDebris);
        }
    }
}
