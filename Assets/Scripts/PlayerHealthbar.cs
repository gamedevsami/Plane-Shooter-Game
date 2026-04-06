using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthbar : MonoBehaviour
{
    //GameDev Sami
    //Declear variables here.
    [Header("Health Settings")]
    public float maxHealth = 100f;
    private float currentHealth;

    [Header("UI")]
    public Slider healthSlider;
    public Image fillImage;

    [Header("Health Colors")]
    public Color healthyColor = Color.green;
    public Color mediumColor = Color.yellow;
    public Color lowColor = Color.red;

    void Start()
    {
        currentHealth = maxHealth;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
            UpdateHealthBarColor();
        }
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        Debug.Log("Player => Damage Taken: " + amount + ", Current Health: " + currentHealth);

        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
            UpdateHealthBarColor();
}

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
            UpdateHealthBarColor();
        }
    }

    void Die()
    {
        Debug.Log("Player Died");
        gameObject.SetActive(false);
    }

    void UpdateHealthBarColor()
    {
        if (currentHealth / maxHealth > 0.5f)
            fillImage.color = healthyColor;
        else if (currentHealth / maxHealth > 0.2f)
            fillImage.color = mediumColor;
        else
            fillImage.color = lowColor;
    }

    public float GetHealth()
    {
        return currentHealth;
    }
}
