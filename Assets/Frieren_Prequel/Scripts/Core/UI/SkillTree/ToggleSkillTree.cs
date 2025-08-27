using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToggleSkillTree : MonoBehaviour
{
    [SerializeField] CanvasGroup statsCanvas;
    private bool skillTreeOpen = false;

    private void Start()
    {
        // Kiểm tra và khởi tạo
        if (statsCanvas == null)
        {
            Debug.LogError("ToggleSkillTree: statsCanvas is not assigned!");
            return;
        }

        // Đảm bảo skill tree bị đóng khi bắt đầu
        statsCanvas.alpha = 0;
        statsCanvas.blocksRaycasts = false;
        skillTreeOpen = true;

        Debug.Log("ToggleSkillTree initialized successfully. Press ` to toggle.");
    }

    // Update is called once per frame
    void Update()
    {
        // Debug: Kiểm tra input trực tiếp
        if (Input.GetKeyDown(KeyCode.BackQuote))
        {
            Debug.Log("Backtick key pressed directly!");
            ToggleMenu();
        }

        // Phương pháp Input Manager gốc
        if (Input.GetButtonDown("ToggleSkillTree"))
        {
            Debug.Log("ToggleSkillTree button pressed!");
            ToggleMenu();
        }
    }

    private void ToggleMenu()
    {
        if (statsCanvas == null)
        {
            Debug.LogError("ToggleSkillTree: statsCanvas is null!");
            return;
        }

        if (skillTreeOpen) // Close menu
        {
            Debug.Log("Closing skill tree menu");
            Time.timeScale = 1;
            statsCanvas.alpha = 0;
            statsCanvas.blocksRaycasts = false;
            skillTreeOpen = false;
        }
        else // Open menu
        {
            Debug.Log("Opening skill tree menu");
            Time.timeScale = 0;
            statsCanvas.alpha = 1;
            statsCanvas.blocksRaycasts = true;
            skillTreeOpen = true;
        }
    }

    // Public method để có thể gọi từ external (button, other scripts)
    public void ForceToggleSkillTree()
    {
        Debug.Log("Force toggle called!");
        ToggleMenu();
    }

    // Method để kiểm tra trạng thái
    public bool IsSkillTreeOpen()
    {
        return skillTreeOpen;
    }

    // Method để force close
    public void ForceCloseSkillTree()
    {
        if (skillTreeOpen)
        {
            Debug.Log("Force closing skill tree");
            Time.timeScale = 1;
            statsCanvas.alpha = 0;
            statsCanvas.blocksRaycasts = false;
            skillTreeOpen = false;
        }
    }
}
