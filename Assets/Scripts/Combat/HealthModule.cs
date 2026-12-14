using System;
using UnityEngine;

public class HealthModule : MonoBehaviour, IDamageable
{
    [Header("Health")]
    [SerializeField, Min(1)] private int maxHealth = 100;
    
    private int currentHealth;

    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    public bool IsDead { get; private set; }

    public event Action<int, int> OnHealthChanged;
    public event Action OnTakeDamage;
    public event Action OnDeath;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    private void Start()
    {
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void TakeDamage(int amount)
    {
        if (IsDead || amount <= 0)
            return;

        currentHealth = Mathf.Clamp(
            currentHealth - amount,
            0,
            maxHealth
        );

        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        OnTakeDamage?.Invoke();

        if (currentHealth == 0)
            Die();
    }

    public void RestoreHealth(int amount)
    {
        if (IsDead || amount <= 0)
            return;

        currentHealth = Mathf.Clamp(
            currentHealth + amount,
            0,
            maxHealth
        );

        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    private void Die()
    {
        if (IsDead)
            return;

        IsDead = true;
        OnDeath?.Invoke();
    }

    private void OnValidate()
    {
        maxHealth = Mathf.Max(1, maxHealth);

        if (!Application.isPlaying)
            currentHealth = maxHealth;
    }
}
