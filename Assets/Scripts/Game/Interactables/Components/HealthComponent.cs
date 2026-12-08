using UnityEngine;
using UnityEngine.Events;

public class HealthComponent : MonoBehaviour
{
    [SerializeField] private int startingHealth;
    [SerializeField] private int maxHealth;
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
            }
        }
    }

    private void Start()
    {
        Health = startingHealth;
    }
}
