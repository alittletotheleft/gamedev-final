using System.Collections.Generic;
using UnityEngine;

public class HealthBarManager : MonoBehaviour
{
    [SerializeField] private GameObject healthBarObject;
    private Dictionary<Transform, HealthBar> healthBarDict;

    private void Start()
    {
        healthBarDict = new();
    }

    private HealthBar CreateHealthBar(Transform obj)
    {
        GameObject go = Instantiate(healthBarObject, obj.position, Quaternion.identity);
        go.transform.SetParent(transform, false);
        HealthBar healthBar = go.GetComponent<HealthBar>();
        healthBar.Initialize(obj);
        return healthBar;
    }

    public void OnHealthChanged(HealthBarEventOption option)
    {
        HealthBar healthBar;
        if (!healthBarDict.ContainsKey(option.obj))
        {
            healthBar = CreateHealthBar(option.obj);
            healthBar.UpdateHealth(option.value, option.maxValue);
            healthBarDict.Add(option.obj, healthBar);
            // Debug.Log($"[{name}] Added new health bar for {option.obj.name}.");
        }
        else
        {
            healthBarDict.TryGetValue(option.obj, out healthBar);
            if (healthBar == null)
            {
                healthBar = CreateHealthBar(option.obj);
                healthBar.UpdateHealth(option.value, option.maxValue);
                healthBarDict[option.obj] = healthBar;
            }
            else
            {
                // Debug.Log($"[{name}] Retrieved already-initialized health bar for {option.obj.name}.");
            }
        }
        healthBar.UpdateHealth(option.value, option.maxValue);
    }
}
