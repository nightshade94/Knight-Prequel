using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class ExpManager : MonoBehaviour
{
    [SerializeField] int level;
    [SerializeField] int currentExp;
    [SerializeField] int expToLevel = 10;
    [SerializeField] float expGrowthMultiplier = 1.2f; // Add 20% more EXP each level

    public Slider expSlider;
    public TMP_Text currentLevelText;

    public static event Action<int> OnLevelUp;

    private void Start()
    {
        UpdateUI();
        Debug.Log($"Initial Level: {level}, Current EXP: {currentExp}, EXP to next level: {expToLevel}");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            GainExperience(2);
        }
    }

    private void OnEnable()
    {
        EnemyHealth.OnMonsterDefeated += GainExperience;
    }

    private void OnDisable()
    {
        EnemyHealth.OnMonsterDefeated -= GainExperience;
    }

    public void GainExperience(int amount)
    {
        currentExp += amount;
        Debug.Log($"Gained {amount} EXP. Current EXP: {currentExp}");

        while (currentExp >= expToLevel)
        {
            LevelUp();
        }

        UpdateUI();
    }

    private void LevelUp()
    {
        level++;
        currentExp -= expToLevel;
        expToLevel = Mathf.RoundToInt(expToLevel * expGrowthMultiplier);
        Debug.Log($"Leveled up! New level: {level}. EXP to next level: {expToLevel}");
        OnLevelUp?.Invoke(1);
        // Optionally, you can add logic here for what happens when the player levels up, like increasing stats.
    }

    public void UpdateUI()
    {
        expSlider.maxValue = expToLevel;
        expSlider.value = currentExp;
        currentLevelText.text = "Level: " + level;
    }
}
