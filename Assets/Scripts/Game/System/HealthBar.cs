using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(Slider))]
public class HealthBar : MonoBehaviour
{
    [SerializeField] private Vector3 offset = new(0f, -10f, 0f);
    [SerializeField] private float lifetime = 4f;
    private Transform target;
    private Slider slider;
    private Camera mainCamera;
    private RectTransform rectTransform;
    private float time;

    private void Awake()
    {
        slider = GetComponent<Slider>();
        slider.value = slider.maxValue;
        mainCamera = Camera.main;
        rectTransform = GetComponent<RectTransform>();
        time = 0f;
    }

    public void Initialize(Transform obj)
    {
        target = obj;
    }

    private void LateUpdate()
    {
        if (GameManager.IsPaused) return;
        
        time += Time.deltaTime;
        if (time > lifetime || target == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 position = mainCamera.WorldToScreenPoint(target.position + offset);
        rectTransform.position = new (position.x, position.y, 0f);
    }
    
    public void UpdateHealth(int value, int maxValue)
    {
        time = 0f;
        slider.value = value;
        slider.maxValue = maxValue;
    }
}