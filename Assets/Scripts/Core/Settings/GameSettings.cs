using UnityEngine;

// I was tryin somethin ok
// public struct Setting<T>
// {
//     public string key;
//     private T value;
//     public T Value
//     {
//         get => value;
//         set
//         {
//             this.value = value;
//             PlayerPrefs.SetFloat()
//         }
//     }
// }

// [CreateAssetMenu(fileName = "Game Settings", menuName = "ScriptableObjects/Data/Game Settings")]
public class GameSettings : ScriptableObject
{
    // [SerializeField] private VolumeSetting volumeSettings;
    // private const string MASTER_VOLUME = "MasterVolume";
    // private const string MUSIC_VOLUME = "MusicVolume";
    // private const string SFX_VOLUME = "SoundEffectsVolume";
    
    // private float masterBusVolume;
    // public float MasterBusVolume
    // {
    //     get => masterBusVolume;
    //     set
    //     {
    //         masterBusVolume = value;
    //         SetData(MASTER_VOLUME, value);
    //     }
    // }
    // private float musicBusVolume;
    // public float MusicBusVolume
    // {
    //     get => musicBusVolume;
    //     set
    //     {
    //         musicBusVolume = value;
    //         SetData(MUSIC_VOLUME, value);
    //     }
    // }
    // private float soundEffectsBusVolume;
    // public float SoundEffectsBusVolume
    // {
    //     get => soundEffectsBusVolume;
    //     set
    //     {
    //         soundEffectsBusVolume = value;
    //         SetData(SFX_VOLUME, value);
    //     }
    // }

    // public void Initialize()
    // {
    //     TryGetData(MASTER_VOLUME, out masterBusVolume);
    //     TryGetData(MUSIC_VOLUME, out musicBusVolume);
    //     TryGetData(SFX_VOLUME, out soundEffectsBusVolume);
    // }

    // public void Reset()
    // {
    //     PlayerPrefs.DeleteAll();
    //     PlayerPrefs.Save();
    // }

    // private void TryGetData(string key, out float value)
    // {
    //     if (PlayerPrefs.HasKey(key))
    //     {
    //         value = PlayerPrefs.GetFloat(key);
    //         return;
    //     }

    //     value = 0f;
    //     PlayerPrefs.SetFloat(key, value);
    //     PlayerPrefs.Save();
    // }

    // private void SetData(string key, float value)
    // {
    //     PlayerPrefs.SetFloat(key, value);
    //     PlayerPrefs.Save();
    // }
}