using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] int expReward = 3;

    public delegate void MonsterDefeated(int exp);
    public static event MonsterDefeated OnMonsterDefeated;

    [SerializeField] int currentHealth;
    [SerializeField] int maxHealth = 25;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void ChangeHealth(int amount)
    {
        Debug.Log($"Enemy took {amount} damage. Current health: {currentHealth}");
        currentHealth += amount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

        else if (currentHealth <= 0)
        {
            OnMonsterDefeated(expReward);
            Debug.Log($"Enemy defeated! Rewarding {expReward} EXP.");
            Destroy(gameObject);
        }
    }
}
