using System.Collections;
using UnityEngine;

public class PlayerPositionTracker : MonoBehaviour
{
    [Header("Tracking Settings")]
    [SerializeField] private bool enableTracking = true;
    [SerializeField] private float trackingInterval = 1f; // Track position every second
    [SerializeField] private float significantMovementThreshold = 1f; // Only save if moved this distance

    [Header("Auto Save Settings")]
    [SerializeField] private bool autoSaveOnSignificantMovement = true;
    [SerializeField] private bool autoSaveOnIdle = false;
    [SerializeField] private float idleTime = 5f; // Consider idle after 5 seconds

    [Header("Debug")]
    [SerializeField] private bool showDebugLogs = false;
    [SerializeField] private bool showMovementGizmos = false;

    private Transform playerTransform;
    private Vector3 lastTrackedPosition;
    private Vector3 lastSavedPosition;
    private float lastMovementTime;
    private bool isInitialized = false;
    private Coroutine trackingCoroutine;

    private void Start()
    {
        InitializeTracker();
    }

    private void InitializeTracker()
    {
        // Find player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
            lastTrackedPosition = playerTransform.position;
            lastSavedPosition = playerTransform.position;
            lastMovementTime = Time.time;
            isInitialized = true;

            if (enableTracking)
            {
                StartTracking();
            }

            if (showDebugLogs)
                Debug.Log("PlayerPositionTracker initialized");
        }
        else
        {
            Debug.LogWarning("PlayerPositionTracker: Player not found! Make sure player has 'Player' tag");
            // Try again in a moment
            StartCoroutine(RetryInitialization());
        }
    }

    private IEnumerator RetryInitialization()
    {
        yield return new WaitForSeconds(1f);
        if (!isInitialized)
        {
            InitializeTracker();
        }
    }

    public void StartTracking()
    {
        if (!isInitialized || !enableTracking) return;

        if (trackingCoroutine != null)
        {
            StopCoroutine(trackingCoroutine);
        }

        trackingCoroutine = StartCoroutine(TrackingLoop());

        if (showDebugLogs)
            Debug.Log("Position tracking started");
    }

    public void StopTracking()
    {
        if (trackingCoroutine != null)
        {
            StopCoroutine(trackingCoroutine);
            trackingCoroutine = null;
        }

        if (showDebugLogs)
            Debug.Log("Position tracking stopped");
    }

    private IEnumerator TrackingLoop()
    {
        while (isInitialized && enableTracking && playerTransform != null)
        {
            yield return new WaitForSeconds(trackingInterval);
            TrackPlayerPosition();
        }
    }

    private void TrackPlayerPosition()
    {
        if (!isInitialized || playerTransform == null) return;

        Vector3 currentPosition = playerTransform.position;
        float distanceMoved = Vector3.Distance(lastTrackedPosition, currentPosition);

        // Check if player has moved significantly
        if (distanceMoved > 0.1f) // Small threshold to detect any movement
        {
            lastMovementTime = Time.time;

            // Check if movement is significant enough to save
            if (autoSaveOnSignificantMovement && distanceMoved >= significantMovementThreshold)
            {
                float distanceFromLastSave = Vector3.Distance(lastSavedPosition, currentPosition);
                if (distanceFromLastSave >= significantMovementThreshold)
                {
                    SaveCurrentPosition();
                    lastSavedPosition = currentPosition;
                }
            }

            if (showDebugLogs && distanceMoved > significantMovementThreshold)
                Debug.Log($"Significant movement detected: {distanceMoved:F2} units");
        }
        else if (autoSaveOnIdle)
        {
            // Check if player has been idle
            float timeSinceLastMovement = Time.time - lastMovementTime;
            if (timeSinceLastMovement >= idleTime)
            {
                float distanceFromLastSave = Vector3.Distance(lastSavedPosition, currentPosition);
                if (distanceFromLastSave >= significantMovementThreshold)
                {
                    SaveCurrentPosition();
                    lastSavedPosition = currentPosition;

                    if (showDebugLogs)
                        Debug.Log("Position saved due to idle state");
                }
            }
        }

        lastTrackedPosition = currentPosition;
    }

    private void SaveCurrentPosition()
    {
        if (MapPositionManager.Instance != null)
        {
            MapPositionManager.Instance.SaveCurrentPlayerPosition();

            if (showDebugLogs)
                Debug.Log($"Position saved: {playerTransform.position}");
        }
        else
        {
            if (showDebugLogs)
                Debug.LogWarning("MapPositionManager not found!");
        }
    }

    // Manual save methods
    public void SavePositionNow()
    {
        if (isInitialized)
        {
            SaveCurrentPosition();
            lastSavedPosition = playerTransform.position;
        }
    }

    public void SavePositionForce()
    {
        if (isInitialized && playerTransform != null)
        {
            SaveCurrentPosition();
            lastSavedPosition = playerTransform.position;

            if (showDebugLogs)
                Debug.Log("Position force saved");
        }
    }

    // Configuration methods
    public void SetTrackingInterval(float interval)
    {
        trackingInterval = Mathf.Max(0.1f, interval);

        if (enableTracking && isInitialized)
        {
            StopTracking();
            StartTracking();
        }
    }

    public void SetMovementThreshold(float threshold)
    {
        significantMovementThreshold = Mathf.Max(0.1f, threshold);
    }

    public void EnableAutoSaveOnMovement(bool enable)
    {
        autoSaveOnSignificantMovement = enable;
    }

    public void EnableAutoSaveOnIdle(bool enable)
    {
        autoSaveOnIdle = enable;
    }

    public void EnableTracking(bool enable)
    {
        enableTracking = enable;

        if (enable && isInitialized)
        {
            StartTracking();
        }
        else
        {
            StopTracking();
        }
    }

    // Status methods
    public bool IsTracking()
    {
        return enableTracking && trackingCoroutine != null;
    }

    public Vector3 GetCurrentPosition()
    {
        if (playerTransform != null)
        {
            return playerTransform.position;
        }
        return Vector3.zero;
    }

    public Vector3 GetLastSavedPosition()
    {
        return lastSavedPosition;
    }

    public float GetDistanceFromLastSave()
    {
        if (playerTransform != null)
        {
            return Vector3.Distance(lastSavedPosition, playerTransform.position);
        }
        return 0f;
    }

    public float GetTimeSinceLastMovement()
    {
        return Time.time - lastMovementTime;
    }

    // Event handlers for important game events
    public void OnPlayerDied()
    {
        // Save position when player dies (for respawn purposes)
        SavePositionNow();

        if (showDebugLogs)
            Debug.Log("Position saved on player death");
    }

    public void OnPlayerRespawned()
    {
        // Update tracking after respawn
        if (playerTransform != null)
        {
            lastTrackedPosition = playerTransform.position;
            lastSavedPosition = playerTransform.position;
            lastMovementTime = Time.time;
        }

        if (showDebugLogs)
            Debug.Log("Position tracking reset after respawn");
    }

    public void OnSceneTransition()
    {
        // Save position before scene transition
        SavePositionForce();

        if (showDebugLogs)
            Debug.Log("Position saved before scene transition");
    }

    public void OnGamePaused()
    {
        // Save position when game is paused
        SavePositionNow();
    }

    public void OnCheckpointReached()
    {
        // Force save when reaching checkpoints
        SavePositionForce();

        if (showDebugLogs)
            Debug.Log("Position saved at checkpoint");
    }

    // Debug visualization
    private void OnDrawGizmos()
    {
        if (!showMovementGizmos || !isInitialized) return;

        // Draw current position
        if (playerTransform != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(playerTransform.position, 0.5f);
        }

        // Draw last saved position
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(lastSavedPosition, 0.3f);

        // Draw line between current and last saved
        if (playerTransform != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(playerTransform.position, lastSavedPosition);
        }

        // Draw significant movement threshold circle
        if (playerTransform != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(lastSavedPosition, significantMovementThreshold);
        }
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            SavePositionNow();
        }
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            SavePositionNow();
        }
    }

    private void OnDestroy()
    {
        StopTracking();
        SavePositionNow();
    }

    private void OnDisable()
    {
        StopTracking();
    }

    private void OnEnable()
    {
        if (isInitialized && enableTracking)
        {
            StartTracking();
        }
    }
}
