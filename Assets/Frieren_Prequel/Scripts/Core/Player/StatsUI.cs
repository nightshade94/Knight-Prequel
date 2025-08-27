using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class StatsUI : MonoBehaviour
{
    public GameObject[] statsSlots;
    public CanvasGroup statsCanvas;

    private bool statsOpen = false;

    // Helper method to safely update a stat slot
    private bool UpdateStatSlot(int slotIndex, string statName, string value)
    {
        if (statsSlots == null || statsSlots.Length <= slotIndex || statsSlots[slotIndex] == null)
        {
            Debug.LogError($"StatsUI: Cannot update {statName} - statsSlots[{slotIndex}] is not available!");
            return false;
        }

        var textComponent = statsSlots[slotIndex].GetComponentInChildren<TMP_Text>();
        if (textComponent == null)
        {
            Debug.LogError($"StatsUI: Cannot update {statName} - TMP_Text component not found in statsSlots[{slotIndex}]!");
            return false;
        }

        if (StatsManager.Instance == null)
        {
            Debug.LogError($"StatsUI: Cannot update {statName} - StatsManager.Instance is null!");
            return false;
        }

        textComponent.text = $"{statName}: {value}";
        return true;
    }

    private void Start()
    {
        // Kiểm tra và khởi tạo
        if (statsCanvas == null)
        {
            Debug.LogError("StatsUI: statsCanvas is not assigned!");
            return;
        }

        // Kiểm tra statsSlots array
        if (statsSlots == null || statsSlots.Length < 4)
        {
            Debug.LogError($"StatsUI: statsSlots array is not properly configured! Current length: {(statsSlots?.Length ?? 0)}, Required: 4");
            Debug.LogError("Please assign 4 UI GameObjects to the statsSlots array in the Inspector (Damage, Speed, Health, Cooldown)");
            return;
        }

        // Kiểm tra từng slot có null không
        for (int i = 0; i < statsSlots.Length; i++)
        {
            if (statsSlots[i] == null)
            {
                Debug.LogError($"StatsUI: statsSlots[{i}] is null! Please assign a GameObject in the Inspector.");
                return;
            }

            // Kiểm tra xem có TMP_Text component không
            if (statsSlots[i].GetComponentInChildren<TMP_Text>() == null)
            {
                Debug.LogError($"StatsUI: statsSlots[{i}] doesn't have a TMP_Text component in children! Please ensure each slot has a Text component.");
                return;
            }
        }

        // Đảm bảo stats canvas bị đóng khi bắt đầu
        statsCanvas.alpha = 0;
        statsCanvas.blocksRaycasts = false;
        statsOpen = false;

        UpdateAllStats();
        Debug.Log("StatsUI initialized successfully. Press ESC to toggle.");
    }

    private void Update()
    {
        // Sync state every few frames to catch mismatches
        if (Time.frameCount % 60 == 0) // Check every 60 frames
        {
            SyncStatsState();
        }

        // Debug: Kiểm tra input trực tiếp
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("Escape key pressed directly!");
            ToggleStatsMenu();
        }

        // Phương pháp Input Manager gốc
        if (Input.GetButtonDown("ToggleStats"))
        {
            Debug.Log("ToggleStats button pressed!");
            ToggleStatsMenu();
        }

        // Test alternative method with Tab key
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            Debug.Log("Tab key pressed - using SetActive method!");
            ToggleStatsWithSetActive();
        }

        // Debug key to check current state
        if (Input.GetKeyDown(KeyCode.F1))
        {
            DebugCurrentState();
        }
    }

    private void ToggleStatsMenu()
    {
        if (statsCanvas == null)
        {
            Debug.LogError("StatsUI: statsCanvas is null!");
            return;
        }

        Debug.Log($"Before toggle - statsOpen: {statsOpen}, alpha: {statsCanvas.alpha}, blocksRaycasts: {statsCanvas.blocksRaycasts}");

        if (statsOpen) // Close menu
        {
            Debug.Log("Closing stats menu");
            Time.timeScale = 1;

            // Use ONLY CanvasGroup properties, NOT SetActive
            statsCanvas.alpha = 0;
            statsCanvas.blocksRaycasts = false;
            statsCanvas.interactable = false;

            statsOpen = false;
        }
        else // Open menu
        {
            Debug.Log("Opening stats menu");
            Time.timeScale = 0;

            // Ensure GameObject is active first
            if (!statsCanvas.gameObject.activeSelf)
            {
                statsCanvas.gameObject.SetActive(true);
            }

            UpdateAllStats();

            // Use CanvasGroup properties for visibility
            statsCanvas.alpha = 1;
            statsCanvas.blocksRaycasts = true;
            statsCanvas.interactable = true;
            statsOpen = true;
        }

        Debug.Log($"After toggle - statsOpen: {statsOpen}, alpha: {statsCanvas.alpha}, blocksRaycasts: {statsCanvas.blocksRaycasts}");
    }
    public void UpdateDamage()
    {
        if (StatsManager.Instance != null)
        {
            UpdateStatSlot(0, "Damage", StatsManager.Instance.damage.ToString());
        }
    }

    public void UpdateSpeed()
    {
        if (StatsManager.Instance != null)
        {
            UpdateStatSlot(1, "Speed", StatsManager.Instance.speed.ToString());
        }
    }

    public void UpdateHealth()
    {
        if (StatsManager.Instance != null)
        {
            UpdateStatSlot(2, "Health", StatsManager.Instance.maxHealth.ToString());
        }
    }

    public void UpdateCooldown()
    {
        if (StatsManager.Instance != null)
        {
            UpdateStatSlot(3, "Cooldown", StatsManager.Instance.attackCooldown.ToString());
        }
    }

    public void UpdateAllStats()
    {
        if (statsSlots == null || statsSlots.Length < 4)
        {
            Debug.LogError("StatsUI: Cannot update all stats - statsSlots array is not properly configured!");
            return;
        }

        if (StatsManager.Instance == null)
        {
            Debug.LogError("StatsUI: Cannot update all stats - StatsManager.Instance is null!");
            return;
        }

        try
        {
            UpdateDamage();
            UpdateSpeed();
            UpdateHealth();
            UpdateCooldown();
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"StatsUI: Error updating stats: {ex.Message}");
        }
    }

    // Public method để có thể gọi từ external (button, other scripts)
    public void ForceToggleStats()
    {
        Debug.Log("Force toggle stats called!");
        ToggleStatsMenu();
    }

    // Alternative toggle method using SetActive instead of alpha
    public void ToggleStatsWithSetActive()
    {
        if (statsCanvas == null)
        {
            Debug.LogError("StatsUI: statsCanvas is null!");
            return;
        }

        Debug.Log($"ToggleStatsWithSetActive - Current active: {statsCanvas.gameObject.activeSelf}, statsOpen: {statsOpen}");

        if (statsOpen) // Close menu based on our state, not GameObject active
        {
            Debug.Log("Closing stats with SetActive(false)");
            Time.timeScale = 1;
            statsCanvas.gameObject.SetActive(false);
            statsOpen = false;
        }
        else
        {
            Debug.Log("Opening stats with SetActive(true)");
            Time.timeScale = 0;
            statsCanvas.gameObject.SetActive(true);
            UpdateAllStats();
            statsOpen = true;
        }
    }

    // Method để kiểm tra trạng thái
    public bool IsStatsOpen()
    {
        return statsOpen;
    }

    // Method để force close
    public void ForceCloseStats()
    {
        if (statsOpen)
        {
            Debug.Log("Force closing stats menu");
            Time.timeScale = 1;
            statsCanvas.alpha = 0;
            statsCanvas.blocksRaycasts = false;
            statsCanvas.interactable = false;
            statsOpen = false;
        }
    }

    // Method để sync state với actual GameObject state
    public void SyncStatsState()
    {
        if (statsCanvas == null) return;

        bool actuallyVisible = statsCanvas.gameObject.activeSelf && statsCanvas.alpha > 0.5f;

        if (statsOpen != actuallyVisible)
        {
            Debug.LogWarning($"StatsUI state mismatch! statsOpen: {statsOpen}, actually visible: {actuallyVisible}");
            Debug.LogWarning($"GameObject active: {statsCanvas.gameObject.activeSelf}, alpha: {statsCanvas.alpha}");

            // Force sync to actual state
            statsOpen = actuallyVisible;
        }
    }

    // Debug method để in ra state hiện tại
    public void DebugCurrentState()
    {
        if (statsCanvas == null)
        {
            Debug.Log("StatsUI Debug: statsCanvas is null");
            return;
        }

        Debug.Log($"StatsUI Debug State:");
        Debug.Log($"  statsOpen: {statsOpen}");
        Debug.Log($"  GameObject.activeSelf: {statsCanvas.gameObject.activeSelf}");
        Debug.Log($"  CanvasGroup.alpha: {statsCanvas.alpha}");
        Debug.Log($"  CanvasGroup.blocksRaycasts: {statsCanvas.blocksRaycasts}");
        Debug.Log($"  CanvasGroup.interactable: {statsCanvas.interactable}");
        Debug.Log($"  Time.timeScale: {Time.timeScale}");
    }
}
