using UnityEngine;

[CreateAssetMenu(fileName = "Level Data", menuName = "ScriptableObjects/Data/Level Data")]
public class LevelData : ScriptableObject
{
    [SerializeField] private SceneReference scene;
    public SceneReference Scene { get => scene; }
    [Tooltip("Length of level in seconds")]
    [SerializeField] private float levelTime = 120f;
    public float LevelTime { get => levelTime; }
    [Tooltip("Percentages of buildings in level that should be destroyed")]
    [SerializeField] private float[] buildingCountThresholds = new float[] { 0.6f, 0.8f, 1.0f };
    public float[] BuildingCountThresholds { get => buildingCountThresholds; }
}
