using UnityEngine;
using UnityEngine.Audio;

// Idk what im fucking doing LOL help

[CreateAssetMenu(fileName = "New Volume Setting", menuName = "ScriptableObjects/Data/Volume Setting")]
public class VolumeSetting : GameSetting<float>
{
    [SerializeField] protected float minValue = 0.0001f;
    public float MinValue => minValue;
    [SerializeField] protected float maxValue = 1f;
    public float MaxValue => maxValue;
    [SerializeField] protected AudioMixerGroup mixerGroup;

    public override void Initialize()
    {
        mixerGroup.audioMixer.SetFloat(key, Mathf.Log10(Value) * 20f);
    }

    protected override float OnValueGet()
    {
        if (isLoaded)
            return value;
        value = PlayerPrefs.GetFloat(key, defaultValue);
        isLoaded = true;
        return value;
    }

    protected override void OnValueSet(float value)
    {
        this.value = Mathf.Clamp(value, minValue, maxValue);
        mixerGroup.audioMixer.SetFloat(key, Mathf.Log10(this.value) * 20f);
        isLoaded = true;
        PlayerPrefs.SetFloat(key, this.value);
    }
}