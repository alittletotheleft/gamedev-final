using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private LevelData level;
    public LevelData Level { get => level; }
    [SerializeField] private GameObject map;
    public GameObject Map { get => map; }
    
    private void Start()
    {
        map.transform.eulerAngles = new(0f, -45f, 0f);
    }
}
