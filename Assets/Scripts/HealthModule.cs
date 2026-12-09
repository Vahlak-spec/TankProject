using System;
using UnityEngine;

public class HealthModule : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;

    private int currentHealth;

    public Action onTakeDamage;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        onTakeDamage?.Invoke();

        currentHealth -= damage;

        Debug.Log(
            $"{name} отримав {damage} шкоди. " +
            $"Залишилося HP: {currentHealth}"
        );

        if (currentHealth <= 0)
            Destroy(gameObject);
    }
}
