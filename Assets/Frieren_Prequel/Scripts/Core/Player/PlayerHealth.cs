using TMPro;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] Animator healthTextAnim;
    [SerializeField] TMP_Text healthText;

    void Start()
    {
        healthText.text = "HP: " + StatsManager.Instance.currentHealth + " / " + StatsManager.Instance.maxHealth;
    }

    public void ChangeHealth(int damageAmount)
    {
        StatsManager.Instance.currentHealth += damageAmount;
        healthTextAnim.Play("TextUpdate");
        healthText.text = "HP: " + StatsManager.Instance.currentHealth + " / " + StatsManager.Instance.maxHealth;
        Debug.Log($"Player took {-damageAmount} damage. Current health: {StatsManager.Instance.currentHealth}");

        if (StatsManager.Instance.currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Player died!");
        // Add logic for player death: disable movement, trigger animation, respawn, etc.
        gameObject.SetActive(false);
    }

    public void Heal(int healAmount)
    {
        StatsManager.Instance.currentHealth += healAmount;
        if (StatsManager.Instance.currentHealth > StatsManager.Instance.maxHealth)
            StatsManager.Instance.currentHealth = StatsManager.Instance.maxHealth;

        Debug.Log($"Player healed {healAmount}. Current health: {StatsManager.Instance.currentHealth}");
    }

    public int GetCurrentHealth()
    {
        return StatsManager.Instance.currentHealth;
    }

    public int GetMaxHealth()
    {
        return StatsManager.Instance.maxHealth;
    }
}
