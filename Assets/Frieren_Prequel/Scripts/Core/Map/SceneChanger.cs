using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    [SerializeField] string sceneToLoad;
    [SerializeField] float fadeTime = .5f;
    [SerializeField] bool canTriggerMultipleTimes = true; // Allow multiple triggers
    [SerializeField] float cooldownTime = 1f; // Prevent spam triggering
    [SerializeField] bool respectGracePeriod = true; // Respect grace period after teleport

    public Animator fadeAnim;

    private bool isTeleporting = false;
    private float lastTriggerTime = 0f;
    private TeleportGracePeriod gracePeriodManager; // Direct reference instead of reflection

    private void Start()
    {
        // Cache reference to TeleportGracePeriod for better performance
        if (respectGracePeriod)
        {
            gracePeriodManager = TeleportGracePeriod.Instance;
            if (gracePeriodManager == null)
            {
                Debug.LogWarning($"TeleportGracePeriod.Instance not found for SceneChanger '{name}'. Grace period will be disabled.");
                respectGracePeriod = false;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
        {
            return;
        }

        // Check if we're already teleporting
        if (isTeleporting)
        {
            Debug.Log("Already teleporting, ignoring trigger");
            return;
        }

        // Check grace period to prevent immediate re-teleport
        if (respectGracePeriod && gracePeriodManager != null)
        {
            if (gracePeriodManager.IsInGracePeriod())
            {
                float remainingTime = gracePeriodManager.GetRemainingGracePeriod();
                Debug.Log($"Grace period active, ignoring trigger. Remaining: {remainingTime:F1}s");
                return;
            }
        }

        // Check cooldown to prevent spam
        if (Time.time - lastTriggerTime < cooldownTime)
        {
            Debug.Log("Trigger cooldown active, ignoring");
            return;
        }

        // Check if this trigger can be used multiple times
        if (!canTriggerMultipleTimes && lastTriggerTime > 0)
        {
            Debug.Log("Single-use trigger already used");
            return;
        }

        // Validate scene name
        if (string.IsNullOrEmpty(sceneToLoad))
        {
            Debug.LogError($"SceneChanger '{name}': sceneToLoad is empty!");
            return;
        }

        lastTriggerTime = Time.time;
        isTeleporting = true;

        if (fadeAnim != null)
        {
            fadeAnim.Play("FadeToWhite");
        }

        Debug.Log($"Changing scene to: {sceneToLoad}");
        StartCoroutine(DelayFade());
    }

    IEnumerator DelayFade()
    {
        yield return new WaitForSeconds(fadeTime); // Wait for the fade animation to complete

        // Start grace period before teleporting
        if (respectGracePeriod && gracePeriodManager != null)
        {
            gracePeriodManager.StartGracePeriod();
        }

        // Use TeleportManager instead of direct SceneManager to preserve position saving
        if (TeleportManager.Instance != null)
        {
            // TeleportManager will handle position saving automatically
            TeleportManager.Instance.TeleportToScene(sceneToLoad);
        }
        else
        {
            Debug.LogWarning("TeleportManager.Instance not found, using fallback method");

            // Fallback to manual position saving if TeleportManager not available
            if (MapPositionManager.Instance != null)
            {
                MapPositionManager.Instance.SaveCurrentPlayerPosition();
            }

            SceneManager.LoadScene(sceneToLoad);
        }

        // Reset teleporting flag (though this won't persist across scenes)
        isTeleporting = false;
    }

    // Reset methods for debugging
    public void ResetTrigger()
    {
        isTeleporting = false;
        lastTriggerTime = 0f;
        Debug.Log("SceneChanger trigger reset");
    }

    public void SetCanTriggerMultipleTimes(bool canTrigger)
    {
        canTriggerMultipleTimes = canTrigger;
    }

    public void SetSceneToLoad(string newScene)
    {
        if (!string.IsNullOrEmpty(newScene))
        {
            sceneToLoad = newScene;
            Debug.Log($"SceneChanger '{name}' scene updated to: {newScene}");
        }
        else
        {
            Debug.LogError("Cannot set empty scene name");
        }
    }

    public bool IsTeleporting()
    {
        return isTeleporting;
    }

    public string GetSceneToLoad()
    {
        return sceneToLoad;
    }

    // Debug info
    private void OnDrawGizmosSelected()
    {
        if (GetComponent<Collider2D>() != null)
        {
            // Color coding: Green = multiple trigger, Red = single use, Yellow = grace period active
            Color gizmoColor = canTriggerMultipleTimes ? Color.green : Color.red;

            // Check if grace period is active
            if (respectGracePeriod && gracePeriodManager != null && gracePeriodManager.IsInGracePeriod())
            {
                gizmoColor = Color.yellow;
            }

            Gizmos.color = gizmoColor;
            Gizmos.DrawWireCube(transform.position, GetComponent<Collider2D>().bounds.size);

            // Draw scene name label
#if UNITY_EDITOR
            UnityEditor.Handles.Label(transform.position + Vector3.up * 2,
                $"To: {(string.IsNullOrEmpty(sceneToLoad) ? "NONE!" : sceneToLoad)}");
#endif
        }
    }

    private void OnValidate()
    {
        // Validate settings in editor
        if (fadeTime < 0)
            fadeTime = 0;

        if (cooldownTime < 0)
            cooldownTime = 0;

        if (string.IsNullOrEmpty(sceneToLoad))
        {
            Debug.LogWarning($"SceneChanger '{name}': sceneToLoad is empty. Please set a target scene.");
        }
    }
}
