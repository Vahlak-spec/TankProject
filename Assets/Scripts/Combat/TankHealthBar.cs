using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TankHealthBar : MonoBehaviour
{
    [SerializeField] private HealthModule health;
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text healthText;

    private void OnEnable()
    {
        if (health == null)
            return;

        health.OnHealthChanged += UpdateView;
        UpdateView(health.CurrentHealth, health.MaxHealth);
    }

    private void OnDisable()
    {
        if (health != null)
            health.OnHealthChanged -= UpdateView;
    }

    private void UpdateView(int currentHealth, int maxHealth)
    {
        if (slider != null)
        {
            slider.maxValue = maxHealth;
            slider.minValue = 0;
            slider.value = currentHealth;
        }

        if (healthText != null)
        {
            healthText.text =
                currentHealth + " / " + maxHealth;
        }
    }
}
