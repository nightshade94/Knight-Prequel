using System.Collections;
using UnityEngine;
using TMPro;

public class WinZone : MonoBehaviour
{
    [Header("Win Zone Settings")]
    [SerializeField] private string winMessage = "Congratulations! You Win!";
    [SerializeField] private float displayDuration = 5f;
    [SerializeField] private bool oneTimeUse = true;

    [Header("UI References")]
    [SerializeField] private GameObject winCanvas;
    [SerializeField] private TMP_Text winText;
    [SerializeField] private GameObject winPanel;

    [Header("Effects")]
    [SerializeField] private AudioClip winSound;
    [SerializeField] private GameObject winEffect;
    [SerializeField] private bool pauseGameOnWin = true;
    [SerializeField] private bool showRestartButton = true;

    [Header("Actions")]
    [SerializeField] private bool loadNextLevel = false;
    [SerializeField] private string nextLevelName = "";
    [SerializeField] private float delayBeforeNextLevel = 3f;

    private bool hasTriggered = false;
    private AudioSource audioSource;

    private void Start()
    {
        // Initialize components
        audioSource = GetComponent<AudioSource>();

        // Ensure win UI is hidden at start
        if (winCanvas != null)
            winCanvas.SetActive(false);
        if (winPanel != null)
            winPanel.SetActive(false);

        // Validate trigger setup
        Collider2D col = GetComponent<Collider2D>();
        if (col == null)
        {
            Debug.LogError($"WinZone on {gameObject.name} needs a Collider2D component!");
        }
        else if (!col.isTrigger)
        {
            Debug.LogWarning($"WinZone on {gameObject.name}: Collider should be set as Trigger!");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if player entered and hasn't triggered yet
        if (other.CompareTag("Player") && (!oneTimeUse || !hasTriggered))
        {
            TriggerWin();
        }
    }

    public void TriggerWin()
    {
        if (hasTriggered && oneTimeUse) return;

        hasTriggered = true;

        Debug.Log("Player reached win zone!");

        // Play win sound
        if (winSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(winSound);
        }

        // Create win effect
        if (winEffect != null)
        {
            GameObject effect = Instantiate(winEffect, transform.position, Quaternion.identity);
            Destroy(effect, 5f); // Clean up effect after 5 seconds
        }

        // Show win UI
        StartCoroutine(ShowWinUI());

        // Pause game if specified
        if (pauseGameOnWin)
        {
            Time.timeScale = 0f;
        }

        // Load next level if specified
        if (loadNextLevel && !string.IsNullOrEmpty(nextLevelName))
        {
            StartCoroutine(LoadNextLevelAfterDelay());
        }
    }

    private IEnumerator ShowWinUI()
    {
        // Show win canvas
        if (winCanvas != null)
        {
            winCanvas.SetActive(true);
        }

        // Show win panel
        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }

        // Set win message
        if (winText != null)
        {
            winText.text = winMessage;
        }

        // If not showing restart button, hide UI after duration
        if (!showRestartButton && displayDuration > 0)
        {
            yield return new WaitForSecondsRealtime(displayDuration);
            HideWinUI();
        }
    }

    private IEnumerator LoadNextLevelAfterDelay()
    {
        yield return new WaitForSecondsRealtime(delayBeforeNextLevel);

        // Reset time scale before loading new level
        Time.timeScale = 1f;

        // Load next level
        UnityEngine.SceneManagement.SceneManager.LoadScene(nextLevelName);
    }

    public void HideWinUI()
    {
        if (winCanvas != null)
            winCanvas.SetActive(false);
        if (winPanel != null)
            winPanel.SetActive(false);

        // Resume game
        Time.timeScale = 1f;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    public void LoadNextLevel()
    {
        if (!string.IsNullOrEmpty(nextLevelName))
        {
            Time.timeScale = 1f;
            UnityEngine.SceneManagement.SceneManager.LoadScene(nextLevelName);
        }
        else
        {
            Debug.LogWarning("Next level name not specified!");
        }
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // Public method to trigger win externally
    public void ForceWin()
    {
        TriggerWin();
    }

    private void OnDrawGizmos()
    {
        // Draw win zone area in Scene view
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position, transform.localScale);

        Gizmos.color = Color.yellow * 0.3f;
        Gizmos.DrawCube(transform.position, transform.localScale);
    }
}
