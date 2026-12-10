using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class VolumeSlider : MonoBehaviour
{
    private Slider slider;
    [SerializeField] private VolumeSetting volumeSetting;

    private void Awake()
    {
        slider = GetComponent<Slider>();
    }

    private void OnEnable()
    {
        slider.minValue = volumeSetting.MinValue;
        slider.maxValue = volumeSetting.MaxValue;
        slider.value = volumeSetting.Value;
        slider.onValueChanged.AddListener(OnValueChanged);
    }

    private void OnDisable()
    {
        slider.onValueChanged.RemoveListener(OnValueChanged);
        PlayerPrefs.Save();
    }

    public void OnValueChanged(float value)
    {
        volumeSetting.Value = value;
    }
}