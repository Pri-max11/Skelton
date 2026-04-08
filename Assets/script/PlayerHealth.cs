using UnityEngine;
using UnityEngine.UI;  // for Slider
using System.Collections;  // 👈 Needed for IEnumerator and Coroutines

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public Slider healthSlider;

    void Start()
    {
        currentHealth = maxHealth;
        healthSlider.maxValue = maxHealth;
        healthSlider.value = currentHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth); // keep within range
        healthSlider.value = currentHealth;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public playerMovement movementScript;  // drag the playerMovement script in Inspector

void Die()
{
    Debug.Log("Player Died!");
    if (movementScript != null)
    {
        movementScript.Die();  // tells movement script to play death animation & stop movement
    }
}
    public void Heal(int amount)
{
    currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
    healthSlider.value = currentHealth;
}


}
