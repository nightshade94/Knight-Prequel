using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TeleportManager : MonoBehaviour
{
    public static TeleportManager Instance;

    [Header("Teleport Settings")]
    [SerializeField] private bool usePositionSaving = true;
    [SerializeField] private float teleportDelay = 1f;
    [SerializeField] private bool showTeleportEffect = true;
    [SerializeField] private string teleportEffectName = "TeleportEffect";

    [Header("Default Spawn Points")]
    [SerializeField] private Vector3 defaultSpawnPoint = new Vector3(0, 0, 0);
    [SerializeField] private bool useSpawnPointGameObject = true;
    [SerializeField] private string spawnPointTag = "SpawnPoint";

    [Header("Debug")]
    [SerializeField] private bool showDebugLogs = true;

    private bool isTeleporting = false;
    private Transform playerTransform;
    private float lastPlayerSearchTime = 0f;
    private const float PLAYER_SEARCH_INTERVAL = 1f; // Don't search for player more than once per second

    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        FindPlayer();
    }

    private void FindPlayer()
    {
        // Don't search too frequently for performance
        if (Time.time - lastPlayerSearchTime < PLAYER_SEARCH_INTERVAL && playerTransform != null)
        {
            return;
        }

        lastPlayerSearchTime = Time.time;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
            if (showDebugLogs)
                Debug.Log("TeleportManager found player");
        }
        else
        {
            if (showDebugLogs)
                Debug.LogWarning("TeleportManager: Player not found! Searching for alternatives...");

            // Try to find player by name as fallback
            player = GameObject.Find("Player");
            if (player != null)
            {
                playerTransform = player.transform;
                Debug.LogWarning("Found player by name instead of tag. Consider adding 'Player' tag.");
            }
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (showDebugLogs)
            Debug.Log($"Scene loaded: {scene.name}");

        // Notify MapPositionManager about scene change
        if (MapPositionManager.Instance != null)
        {
            MapPositionManager.Instance.OnSceneChanged(scene.name);
        }

        // Start grace period to prevent immediate re-teleport
        if (TeleportGracePeriod.Instance != null)
        {
            TeleportGracePeriod.Instance.StartGracePeriod();
            TeleportGracePeriod.Instance.OnSceneChanged();
        }
        else
        {
            if (showDebugLogs)
                Debug.LogWarning("TeleportGracePeriod.Instance not found after scene load");
        }

        // Find player in new scene
        StartCoroutine(DelayedPlayerFind());
    }

    private IEnumerator DelayedPlayerFind()
    {
        yield return new WaitForSeconds(0.1f);
        FindPlayer();

        // Load saved position if available
        if (usePositionSaving && MapPositionManager.Instance != null)
        {
            yield return new WaitForSeconds(0.2f); // Wait for MapPositionManager to initialize
            LoadPlayerPositionForCurrentScene();
        }
        else
        {
            // Use default spawn point
            SetPlayerToDefaultSpawn();
        }
    }

    public void TeleportToScene(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("TeleportManager: Cannot teleport to empty scene name!");
            return;
        }

        if (isTeleporting)
        {
            if (showDebugLogs)
                Debug.Log("Already teleporting, ignoring request");
            return;
        }

        StartCoroutine(TeleportCoroutine(sceneName));
    }

    public void TeleportToScene(string sceneName, Vector3 targetPosition)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("TeleportManager: Cannot teleport to empty scene name!");
            return;
        }

        if (isTeleporting)
        {
            if (showDebugLogs)
                Debug.Log("Already teleporting, ignoring request");
            return;
        }

        StartCoroutine(TeleportCoroutine(sceneName, targetPosition));
    }

    private IEnumerator TeleportCoroutine(string sceneName, Vector3? targetPosition = null)
    {
        isTeleporting = true;

        if (showDebugLogs)
            Debug.Log($"Starting teleport to {sceneName}");

        // Save current position before teleporting
        if (usePositionSaving && MapPositionManager.Instance != null && playerTransform != null)
        {
            try
            {
                MapPositionManager.Instance.SaveCurrentPlayerPosition();
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Failed to save current position before teleport: {e.Message}");
            }
        }

        // Show teleport effect
        if (showTeleportEffect)
        {
            try
            {
                PlayTeleportEffect();
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"Failed to play teleport effect: {e.Message}");
            }
        }

        // Wait for teleport delay
        yield return new WaitForSeconds(teleportDelay);

        // Store target position for after scene load
        if (targetPosition.HasValue)
        {
            try
            {
                // Save the target position temporarily
                PlayerPrefs.SetFloat("TempTeleportX", targetPosition.Value.x);
                PlayerPrefs.SetFloat("TempTeleportY", targetPosition.Value.y);
                PlayerPrefs.SetFloat("TempTeleportZ", targetPosition.Value.z);
                PlayerPrefs.SetInt("HasTempTeleportPos", 1);
                PlayerPrefs.Save();
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Failed to save temporary teleport position: {e.Message}");
            }
        }
        else
        {
            PlayerPrefs.SetInt("HasTempTeleportPos", 0);
        }

        try
        {
            // Load the scene
            SceneManager.LoadScene(sceneName);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to load scene '{sceneName}': {e.Message}");
            isTeleporting = false;
            yield break;
        }

        isTeleporting = false;
    }

    private void LoadPlayerPositionForCurrentScene()
    {
        if (playerTransform == null || MapPositionManager.Instance == null)
        {
            SetPlayerToDefaultSpawn();
            return;
        }

        string currentSceneName = SceneManager.GetActiveScene().name;

        // Check if we have a temporary teleport position
        if (PlayerPrefs.GetInt("HasTempTeleportPos", 0) == 1)
        {
            Vector3 tempPosition = new Vector3(
                PlayerPrefs.GetFloat("TempTeleportX", 0),
                PlayerPrefs.GetFloat("TempTeleportY", 0),
                PlayerPrefs.GetFloat("TempTeleportZ", 0)
            );

            playerTransform.position = tempPosition;

            // Clear temporary position
            PlayerPrefs.DeleteKey("TempTeleportX");
            PlayerPrefs.DeleteKey("TempTeleportY");
            PlayerPrefs.DeleteKey("TempTeleportZ");
            PlayerPrefs.DeleteKey("HasTempTeleportPos");

            if (showDebugLogs)
                Debug.Log($"Teleported to specific position: {tempPosition}");

            return;
        }

        // Check for saved position
        if (MapPositionManager.Instance.HasSavedPosition(currentSceneName))
        {
            MapPositionManager.Instance.LoadPlayerPositionForCurrentMap();

            if (showDebugLogs)
                Debug.Log($"Loaded saved position for {currentSceneName}");
        }
        else
        {
            // No saved position, use default spawn
            SetPlayerToDefaultSpawn();

            if (showDebugLogs)
                Debug.Log($"No saved position for {currentSceneName}, using default spawn");
        }
    }

    private void SetPlayerToDefaultSpawn()
    {
        if (playerTransform == null) return;

        Vector3 spawnPosition = defaultSpawnPoint;

        // Try to find spawn point GameObject
        if (useSpawnPointGameObject)
        {
            GameObject spawnPoint = GameObject.FindGameObjectWithTag(spawnPointTag);
            if (spawnPoint != null)
            {
                spawnPosition = spawnPoint.transform.position;
                if (showDebugLogs)
                    Debug.Log($"Using spawn point: {spawnPosition}");
            }
            else
            {
                if (showDebugLogs)
                    Debug.Log($"Spawn point with tag '{spawnPointTag}' not found, using default position");
            }
        }

        playerTransform.position = spawnPosition;
    }

    private void PlayTeleportEffect()
    {
        if (playerTransform == null) return;

        // Try to find teleport effect
        GameObject effectPrefab = Resources.Load<GameObject>(teleportEffectName);
        if (effectPrefab != null)
        {
            GameObject effect = Instantiate(effectPrefab, playerTransform.position, Quaternion.identity);
            Destroy(effect, 3f); // Clean up after 3 seconds
        }
        else
        {
            if (showDebugLogs)
                Debug.Log($"Teleport effect '{teleportEffectName}' not found in Resources folder");
        }
    }

    // Public methods for external use
    public void SetDefaultSpawnPoint(Vector3 newSpawnPoint)
    {
        defaultSpawnPoint = newSpawnPoint;
    }

    public void SetTeleportDelay(float delay)
    {
        teleportDelay = Mathf.Max(0f, delay);
    }

    public void EnablePositionSaving(bool enable)
    {
        usePositionSaving = enable;
    }

    public void EnableTeleportEffect(bool enable)
    {
        showTeleportEffect = enable;
    }

    public bool IsTeleporting()
    {
        return isTeleporting;
    }

    public Vector3 GetCurrentPlayerPosition()
    {
        if (playerTransform != null)
        {
            return playerTransform.position;
        }
        return Vector3.zero;
    }

    // Quick teleport methods for common scenarios
    public void TeleportToMainMenu()
    {
        TeleportToScene("MainMenu");
    }

    public void TeleportToLevel(int levelNumber)
    {
        string sceneName = "Level" + levelNumber;
        TeleportToScene(sceneName);
    }

    public void TeleportHome()
    {
        // Assuming "Village" or "Home" is the home scene
        TeleportToScene("Village");
    }

    // Emergency teleport (instantly, no effects)
    public void EmergencyTeleport(string sceneName)
    {
        if (usePositionSaving && MapPositionManager.Instance != null)
        {
            MapPositionManager.Instance.SaveCurrentPlayerPosition();
        }

        SceneManager.LoadScene(sceneName);
    }

    public void EmergencyTeleport(string sceneName, Vector3 position)
    {
        if (usePositionSaving && MapPositionManager.Instance != null)
        {
            MapPositionManager.Instance.SaveCurrentPlayerPosition();
        }

        // Save emergency position
        PlayerPrefs.SetFloat("TempTeleportX", position.x);
        PlayerPrefs.SetFloat("TempTeleportY", position.y);
        PlayerPrefs.SetFloat("TempTeleportZ", position.z);
        PlayerPrefs.SetInt("HasTempTeleportPos", 1);

        SceneManager.LoadScene(sceneName);
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
