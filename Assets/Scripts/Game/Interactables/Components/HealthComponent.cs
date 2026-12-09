using UnityEditor.Rendering.Universal.ShaderGUI;
using UnityEngine;
using UnityEngine.Events;

public class HealthComponent : MonoBehaviour
{
    [SerializeField] private int startingHealth;
    [SerializeField] private int maxHealth;
    [SerializeField] private HealthBarEvent ev_HealthChanged;
    [SerializeField] private UnityEvent deathResponse;
    private int health;
    public int Health
    {
        get => health;
        set
        {
            health = Mathf.Clamp(value, 0, maxHealth);
            if (health == 0)
            {
                deathResponse.Invoke();
                return;
            }
        }
    }

    private void Start()
    {
        Health = startingHealth;
    }

    public void Heal(int value)
    {
        Health += Mathf.Abs(value);
    }

    public void Damage(int value)
    {
        Health -= Mathf.Abs(value);
        ev_HealthChanged.Invoke(new HealthBarEventOption {
            obj = transform,
            value = health,
            maxValue = maxHealth
        });
    }
}
