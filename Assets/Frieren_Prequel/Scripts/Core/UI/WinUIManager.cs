using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WinUIManager : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private TMP_Text winTitleText;
    [SerializeField] private TMP_Text winMessageText;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button nextLevelButton;
    [SerializeField] private Button quitButton;

    [Header("Animation Settings")]
    [SerializeField] private bool animateEntry = true;
    [SerializeField] private float animationDuration = 1f;
    [SerializeField] private AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Default Messages")]
    [SerializeField] private string defaultWinTitle = "VICTORY!";
    [SerializeField] private string defaultWinMessage = "Congratulations! You have completed the level!";

    private CanvasGroup canvasGroup;
    private RectTransform panelTransform;
    private Vector3 originalScale;

    private void Awake()
    {
        // Get components
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        if (winPanel != null)
        {
            panelTransform = winPanel.GetComponent<RectTransform>();
            originalScale = panelTransform.localScale;
        }

        // Setup button listeners with validation
        SetupButtonListeners();
    }

    private void SetupButtonListeners()
    {
        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners(); // Clear any existing listeners
            restartButton.onClick.AddListener(RestartLevel);
            Debug.Log("Restart button listener setup complete");
        }
        else
        {
            Debug.LogWarning("Restart button is not assigned in WinUIManager");
        }

        if (nextLevelButton != null)
        {
            nextLevelButton.onClick.RemoveAllListeners();
            nextLevelButton.onClick.AddListener(LoadNextLevel);
            Debug.Log("Next level button listener setup complete");
        }
        else
        {
            Debug.LogWarning("Next level button is not assigned in WinUIManager");
        }

        if (quitButton != null)
        {
            quitButton.onClick.RemoveAllListeners();
            quitButton.onClick.AddListener(QuitGame);
            Debug.Log("Quit button listener setup complete - button should be clickable");
        }
        else
        {
            Debug.LogError("Quit button is not assigned in WinUIManager! Please assign it in the Inspector.");
        }
    }

    private void Start()
    {
        // Hide UI at start
        gameObject.SetActive(false);
    }

    public void ShowWinUI()
    {
        ShowWinUI(defaultWinTitle, defaultWinMessage);
    }

    public void ShowWinUI(string title, string message)
    {
        gameObject.SetActive(true);

        // Ensure CanvasGroup is properly configured for interaction
        if (canvasGroup != null)
        {
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        }

        // Set texts
        if (winTitleText != null)
            winTitleText.text = title;
        if (winMessageText != null)
            winMessageText.text = message;

        // Ensure buttons are enabled and interactable
        EnableAllButtons();

        if (animateEntry)
        {
            StartCoroutine(AnimateWinUI());
        }
        else
        {
            // Show immediately
            canvasGroup.alpha = 1f;
            if (panelTransform != null)
                panelTransform.localScale = originalScale;
        }
    }

    private IEnumerator AnimateWinUI()
    {
        // Start with hidden state
        canvasGroup.alpha = 0f;
        if (panelTransform != null)
            panelTransform.localScale = Vector3.zero;

        float elapsedTime = 0f;

        while (elapsedTime < animationDuration)
        {
            elapsedTime += Time.unscaledDeltaTime; // Use unscaled time in case game is paused
            float progress = elapsedTime / animationDuration;

            // Animate alpha
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, progress);

            // Animate scale
            if (panelTransform != null)
            {
                float scaleProgress = scaleCurve.Evaluate(progress);
                panelTransform.localScale = Vector3.Lerp(Vector3.zero, originalScale, scaleProgress);
            }

            yield return null;
        }

        // Ensure final values
        canvasGroup.alpha = 1f;
        if (panelTransform != null)
            panelTransform.localScale = originalScale;

        // Ensure buttons are interactable after animation
        EnableAllButtons();
    }

    private void EnableAllButtons()
    {
        // Ensure all buttons are enabled and interactable
        if (restartButton != null)
        {
            restartButton.gameObject.SetActive(true);
            restartButton.interactable = true;
            Debug.Log("Restart button enabled");
        }
        if (nextLevelButton != null)
        {
            nextLevelButton.gameObject.SetActive(true);
            nextLevelButton.interactable = true;
            Debug.Log("Next level button enabled");
        }
        if (quitButton != null)
        {
            quitButton.gameObject.SetActive(true);
            quitButton.interactable = true;
            Debug.Log("Quit button enabled and should be clickable");
        }

        // Ensure CanvasGroup allows interaction
        if (canvasGroup != null)
        {
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
            Debug.Log($"CanvasGroup settings - interactable: {canvasGroup.interactable}, blocksRaycasts: {canvasGroup.blocksRaycasts}");
        }
    }

    public void HideWinUI()
    {
        gameObject.SetActive(false);
        Time.timeScale = 1f; // Resume game
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    public void LoadNextLevel()
    {
        // This should be called by WinZone with proper level name
        // Or you can implement a level progression system here
        Debug.Log("Load next level requested");
    }

    public void QuitGame()
    {
        Debug.Log("QuitGame button clicked!");

        // Reset time scale first
        Time.timeScale = 1f;

#if UNITY_EDITOR
        Debug.Log("Quitting in Editor mode");
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Debug.Log("Quitting application");
        Application.Quit();
#endif
    }    // Method to enable/disable specific buttons
    public void SetButtonStates(bool showRestart = true, bool showNextLevel = true, bool showQuit = true)
    {
        if (restartButton != null)
            restartButton.gameObject.SetActive(showRestart);
        if (nextLevelButton != null)
            nextLevelButton.gameObject.SetActive(showNextLevel);
        if (quitButton != null)
            quitButton.gameObject.SetActive(showQuit);
    }

    // Debug method to test button functionality
    public void TestQuitButton()
    {
        Debug.Log("TestQuitButton called manually");
        QuitGame();
    }

    // Method to force button setup - call this if buttons aren't working
    public void ForceSetupButtons()
    {
        Debug.Log("Force setting up button listeners");

        // Remove existing listeners
        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(RestartLevel);
            Debug.Log("Restart button listener added");
        }

        if (nextLevelButton != null)
        {
            nextLevelButton.onClick.RemoveAllListeners();
            nextLevelButton.onClick.AddListener(LoadNextLevel);
            Debug.Log("Next level button listener added");
        }

        if (quitButton != null)
        {
            quitButton.onClick.RemoveAllListeners();
            quitButton.onClick.AddListener(QuitGame);
            Debug.Log("Quit button listener added - should work now");
        }

        EnableAllButtons();
    }
}
