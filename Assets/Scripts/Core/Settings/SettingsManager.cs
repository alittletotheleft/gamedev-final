using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    [SerializeField] private VolumeSetting[] volumeSettings;
    
    private void Awake()
    {
        foreach (VolumeSetting v in volumeSettings)
        {
            v.Initialize();
        }
    }
}
