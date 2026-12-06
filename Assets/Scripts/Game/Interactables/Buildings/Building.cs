using UnityEngine;

public class Building : MonoBehaviour, IDamageable
{
    [SerializeField] private int baseHealth;
    private int health;

    private void Start()
    {
        health = baseHealth;
    }

    public void Damage(int damageValue)
    {
        health -= damageValue;
        if (health <= 0)
        {
            Debug.Log($"[{gameObject.name}]: I have died.");
            return;
        }
        Debug.Log($"[{gameObject.name}]: Health: {health}");
    }
}
