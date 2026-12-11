using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    [SerializeField] private VolumeSetting[] volumeSettings;
    
    private void Start()
    {
        foreach (VolumeSetting v in volumeSettings)
        {
            v.Initialize();
        }
    }
}
