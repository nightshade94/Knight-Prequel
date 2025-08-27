using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class MapPositionData
{
    public string mapName;
    public Vector3 lastPosition;
    public float lastRotation;
    public string lastSaveTime;

    public MapPositionData(string mapName, Vector3 position, float rotation)
    {
        this.mapName = mapName;
        this.lastPosition = position;
        this.lastRotation = rotation;
        this.lastSaveTime = System.DateTime.Now.ToString();
    }
}

public class MapPositionManager : MonoBehaviour
{
    public static MapPositionManager Instance;

    [Header("Position Settings")]
    [SerializeField] private bool enablePositionSaving = true;
    [SerializeField] private float saveInterval = 2f; // Save position every 2 seconds
    [SerializeField] private bool saveOnSceneChange = true;
    [SerializeField] private bool loadOnSceneStart = true;

    [Header("Safe Distance Settings")]
    [SerializeField] private bool useSafeDistance = true;
    [SerializeField] private float safeDistanceFromTriggers = 3f; // Distance to stay away from teleport triggers
    [SerializeField] private bool showSafeDistanceGizmos = true;

    [Header("Debug")]
    [SerializeField] private bool showDebugLogs = true;
    [SerializeField] private List<MapPositionData> savedPositions = new List<MapPositionData>();

    private Dictionary<string, MapPositionData> mapPositions = new Dictionary<string, MapPositionData>();
    private Transform playerTransform;
    private string currentMapName;
    private bool isInitialized = false;

    // Cache for performance optimization
    private Component[] cachedSceneChangers;
    private float lastSceneChangerCacheTime = 0f;
    private const float SCENE_CHANGER_CACHE_DURATION = 2f; // Cache for 2 seconds

    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeManager();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeManager()
    {
        currentMapName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        LoadPositionsFromPlayerPrefs();

        if (showDebugLogs)
            Debug.Log($"MapPositionManager initialized for scene: {currentMapName}");
    }

    private void Start()
    {
        StartCoroutine(FindPlayerAndSetup());
    }

    private IEnumerator FindPlayerAndSetup()
    {
        // Wait for player to be spawned with timeout
        float timeoutTime = 5f; // 5 second timeout
        float elapsedTime = 0f;

        GameObject player = null;

        while (player == null && elapsedTime < timeoutTime)
        {
            player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                yield return new WaitForSeconds(0.1f);
                elapsedTime += 0.1f;
            }
        }

        if (player != null)
        {
            playerTransform = player.transform;
            isInitialized = true;

            if (loadOnSceneStart)
            {
                LoadPlayerPositionForCurrentMap();
            }

            // Start periodic position saving
            if (enablePositionSaving)
            {
                StartCoroutine(PeriodicPositionSave());
            }

            if (showDebugLogs)
                Debug.Log($"Player found and position tracking started after {elapsedTime:F1}s");
        }
        else
        {
            Debug.LogError($"Player not found after {timeoutTime}s timeout! Make sure player has 'Player' tag and is spawned properly.");

            // Try to find alternative objects
            GameObject[] possiblePlayers = GameObject.FindObjectsOfType<GameObject>();
            List<string> candidates = new List<string>();

            foreach (var obj in possiblePlayers)
            {
                if (obj.name.ToLower().Contains("player"))
                {
                    candidates.Add(obj.name);
                }
            }

            if (candidates.Count > 0)
            {
                Debug.Log($"Possible player objects found: {string.Join(", ", candidates)}");
            }
        }
    }

    private IEnumerator PeriodicPositionSave()
    {
        while (isInitialized && playerTransform != null)
        {
            yield return new WaitForSeconds(saveInterval);
            SaveCurrentPlayerPosition();
        }
    }

    public void SaveCurrentPlayerPosition()
    {
        if (!isInitialized || playerTransform == null || !enablePositionSaving)
            return;

        Vector3 currentPosition = playerTransform.position;
        float currentRotation = playerTransform.eulerAngles.y;

        SavePlayerPosition(currentMapName, currentPosition, currentRotation);
    }

    public void SavePlayerPosition(string mapName, Vector3 position, float rotation)
    {
        if (string.IsNullOrEmpty(mapName))
        {
            Debug.LogWarning("Cannot save position: mapName is null or empty");
            return;
        }

        try
        {
            MapPositionData positionData = new MapPositionData(mapName, position, rotation);

            // Update dictionary
            if (mapPositions.ContainsKey(mapName))
            {
                mapPositions[mapName] = positionData;
            }
            else
            {
                mapPositions.Add(mapName, positionData);
            }

            // Update serialized list for inspector debugging
            UpdateSerializedList();

            // Save to PlayerPrefs with error handling
            try
            {
                SavePositionsToPlayerPrefs();
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Failed to save positions to PlayerPrefs: {e.Message}");
            }

            if (showDebugLogs)
                Debug.Log($"Saved position for {mapName}: {position} (Rotation: {rotation:F1}°)");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error saving player position for {mapName}: {e.Message}");
        }
    }

    public Vector3 GetSavedPosition(string mapName)
    {
        if (mapPositions.ContainsKey(mapName))
        {
            return mapPositions[mapName].lastPosition;
        }

        return Vector3.zero; // Return zero if no saved position
    }

    public bool HasSavedPosition(string mapName)
    {
        return mapPositions.ContainsKey(mapName);
    }

    public void LoadPlayerPositionForCurrentMap()
    {
        LoadPlayerPositionForMap(currentMapName);
    }

    public void LoadPlayerPositionForMap(string mapName)
    {
        if (!isInitialized || playerTransform == null) return;

        if (HasSavedPosition(mapName))
        {
            MapPositionData positionData = mapPositions[mapName];
            Vector3 targetPosition = positionData.lastPosition;

            // Apply safe distance if enabled
            if (useSafeDistance)
            {
                targetPosition = GetSafePosition(targetPosition, mapName);
            }

            // Set player position
            playerTransform.position = targetPosition;

            // Set player rotation
            Vector3 rotation = playerTransform.eulerAngles;
            rotation.y = positionData.lastRotation;
            playerTransform.eulerAngles = rotation;

            if (showDebugLogs)
                Debug.Log($"Loaded position for {mapName}: {targetPosition} (Original: {positionData.lastPosition})");
        }
        else
        {
            if (showDebugLogs)
                Debug.Log($"No saved position found for {mapName}");
        }
    }

    public void OnSceneChanged(string newSceneName)
    {
        // Save current position before changing scene
        if (saveOnSceneChange && isInitialized)
        {
            SaveCurrentPlayerPosition();
        }

        // Update current map name
        currentMapName = newSceneName;

        // Invalidate SceneChanger cache since we're in a new scene
        InvalidateSceneChangerCache();

        // Find new player in new scene
        StartCoroutine(FindPlayerAndSetup());

        if (showDebugLogs)
            Debug.Log($"Scene changed to: {newSceneName}");
    }

    private void SavePositionsToPlayerPrefs()
    {
        // Build registry of saved map names
        List<string> savedMapNames = new List<string>();

        foreach (var kvp in mapPositions)
        {
            string key = "MapPosition_" + kvp.Key;
            string jsonData = JsonUtility.ToJson(kvp.Value);
            PlayerPrefs.SetString(key, jsonData);

            savedMapNames.Add(kvp.Key);
        }

        // Save registry of map names for loading later
        string savedMapsJson = string.Join(",", savedMapNames.ToArray());
        PlayerPrefs.SetString("SavedMapNames", savedMapsJson);

        PlayerPrefs.Save();

        if (showDebugLogs)
            Debug.Log($"Saved {mapPositions.Count} positions to PlayerPrefs with registry");
    }

    private void LoadPositionsFromPlayerPrefs()
    {
        mapPositions.Clear();

        // Load all MapPosition_ keys from PlayerPrefs
        // Since Unity doesn't provide GetAllKeys(), we'll use a registry approach

        // First, check if we have a registry of saved map names
        string savedMapsKey = "SavedMapNames";
        if (PlayerPrefs.HasKey(savedMapsKey))
        {
            string savedMapsJson = PlayerPrefs.GetString(savedMapsKey);
            try
            {
                string[] savedMapNames = savedMapsJson.Split(',');
                foreach (string mapName in savedMapNames)
                {
                    if (!string.IsNullOrEmpty(mapName.Trim()))
                    {
                        LoadMapPosition(mapName.Trim());
                    }
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"Failed to parse saved map names: {e.Message}");
            }
        }

        // Also try to load common map names as fallback
        string[] commonMapNames = { "MainMenu", "Level1", "Level2", "TestMap", "Village", "Forest", "Cave", "SampleScene", "Scene1", "Scene2" };

        foreach (string mapName in commonMapNames)
        {
            LoadMapPosition(mapName);
        }

        UpdateSerializedList();

        if (showDebugLogs)
            Debug.Log($"Loaded {mapPositions.Count} saved positions from PlayerPrefs");
    }

    private void LoadMapPosition(string mapName)
    {
        string key = "MapPosition_" + mapName;
        if (PlayerPrefs.HasKey(key))
        {
            string jsonData = PlayerPrefs.GetString(key);
            try
            {
                MapPositionData positionData = JsonUtility.FromJson<MapPositionData>(jsonData);
                if (!mapPositions.ContainsKey(mapName))
                {
                    mapPositions[mapName] = positionData;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"Failed to load position data for {mapName}: {e.Message}");
            }
        }
    }

    private void UpdateSerializedList()
    {
        savedPositions.Clear();
        foreach (var kvp in mapPositions)
        {
            savedPositions.Add(kvp.Value);
        }
    }

    private Vector3 GetSafePosition(Vector3 originalPosition, string mapName)
    {
        if (!useSafeDistance) return originalPosition;

        // Use cached SceneChangers or refresh cache if needed
        Component[] sceneChangers = GetCachedSceneChangers();

        if (sceneChangers.Length == 0)
        {
            if (showDebugLogs)
                Debug.Log("No SceneChangers found, using original position");
            return originalPosition;
        }

        Vector3 safePosition = originalPosition;
        bool positionAdjusted = false;

        foreach (Component sceneChanger in sceneChangers)
        {
            if (sceneChanger == null) continue;

            Collider2D triggerCollider = sceneChanger.GetComponent<Collider2D>();
            if (triggerCollider == null) continue;

            // Check if original position is too close to this trigger
            float distanceToTrigger = Vector3.Distance(originalPosition, sceneChanger.transform.position);

            if (distanceToTrigger < safeDistanceFromTriggers)
            {
                // Calculate direction away from trigger
                Vector3 awayDirection = (originalPosition - sceneChanger.transform.position).normalized;

                // If direction is zero (same position), use a default direction
                if (awayDirection.magnitude < 0.1f)
                {
                    awayDirection = Vector3.down; // Default move down
                }

                // Move to safe distance
                Vector3 adjustedPosition = sceneChanger.transform.position + awayDirection * safeDistanceFromTriggers;

                // Use the furthest adjusted position if multiple triggers
                if (!positionAdjusted || Vector3.Distance(originalPosition, adjustedPosition) > Vector3.Distance(originalPosition, safePosition))
                {
                    safePosition = adjustedPosition;
                    positionAdjusted = true;
                }

                if (showDebugLogs)
                    Debug.Log($"Position too close to trigger {sceneChanger.name} (Distance: {distanceToTrigger:F2}), adjusting to safe distance");
            }
        }
        if (positionAdjusted && showDebugLogs)
        {
            float adjustmentDistance = Vector3.Distance(originalPosition, safePosition);
            Debug.Log($"Position adjusted by {adjustmentDistance:F2} units for safety. Original: {originalPosition}, Safe: {safePosition}");
        }

        return safePosition;
    }

    private Component[] GetCachedSceneChangers()
    {
        // Check if cache is still valid
        if (cachedSceneChangers != null && Time.time - lastSceneChangerCacheTime < SCENE_CHANGER_CACHE_DURATION)
        {
            return cachedSceneChangers;
        }

        // Refresh cache using reflection to find SceneChanger components
        GameObject[] allGameObjects = FindObjectsOfType<GameObject>();
        System.Collections.Generic.List<Component> sceneChangerComponents = new System.Collections.Generic.List<Component>();

        foreach (GameObject go in allGameObjects)
        {
            Component sceneChanger = go.GetComponent("SceneChanger");
            if (sceneChanger != null)
            {
                sceneChangerComponents.Add(sceneChanger);
            }
        }

        cachedSceneChangers = sceneChangerComponents.ToArray();
        lastSceneChangerCacheTime = Time.time;

        if (showDebugLogs && cachedSceneChangers.Length > 0)
            Debug.Log($"Cached {cachedSceneChangers.Length} SceneChangers for safe distance calculations");

        return cachedSceneChangers;
    }

    public void InvalidateSceneChangerCache()
    {
        cachedSceneChangers = null;
        lastSceneChangerCacheTime = 0f;
    }

    public Vector3 GetSafePositionPreview(Vector3 position, string mapName)
    {
        return GetSafePosition(position, mapName);
    }

    // Public methods for external use
    public void ClearSavedPosition(string mapName)
    {
        if (mapPositions.ContainsKey(mapName))
        {
            mapPositions.Remove(mapName);
            PlayerPrefs.DeleteKey("MapPosition_" + mapName);
            UpdateSerializedList();

            if (showDebugLogs)
                Debug.Log($"Cleared saved position for {mapName}");
        }
    }

    public void ClearAllSavedPositions()
    {
        foreach (string mapName in mapPositions.Keys)
        {
            PlayerPrefs.DeleteKey("MapPosition_" + mapName);
        }

        mapPositions.Clear();
        savedPositions.Clear();
        PlayerPrefs.Save();

        if (showDebugLogs)
            Debug.Log("Cleared all saved positions");
    }

    public void SetSaveInterval(float newInterval)
    {
        saveInterval = Mathf.Max(0.5f, newInterval);
    }

    public void EnablePositionSaving(bool enable)
    {
        enablePositionSaving = enable;

        if (!enable && isInitialized)
        {
            StopAllCoroutines();
        }
        else if (enable && isInitialized)
        {
            StartCoroutine(PeriodicPositionSave());
        }
    }

    // Debug methods
    public void DebugPrintAllPositions()
    {
        Debug.Log("=== All Saved Positions ===");
        foreach (var kvp in mapPositions)
        {
            Debug.Log($"{kvp.Key}: {kvp.Value.lastPosition} (Saved: {kvp.Value.lastSaveTime})");
        }
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus && enablePositionSaving)
        {
            SaveCurrentPlayerPosition();
        }
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus && enablePositionSaving)
        {
            SaveCurrentPlayerPosition();
        }
    }

    private void OnDestroy()
    {
        if (enablePositionSaving)
        {
            SaveCurrentPlayerPosition();
        }
    }

    private void OnDrawGizmos()
    {
        if (showSafeDistanceGizmos && useSafeDistance)
        {
            // Draw safe distance zones around SceneChangers
            Component[] sceneChangers = GetCachedSceneChangers();

            Gizmos.color = Color.yellow;
            foreach (Component sceneChanger in sceneChangers)
            {
                if (sceneChanger != null)
                {
                    Gizmos.DrawWireSphere(sceneChanger.transform.position, safeDistanceFromTriggers);
                }
            }

            // Draw saved positions
            Gizmos.color = Color.green;
            foreach (var savedPos in savedPositions)
            {
                if (savedPos != null)
                {
                    Gizmos.DrawWireSphere(savedPos.lastPosition, 0.5f);

                    // Show if position would be adjusted
                    Vector3 safePos = GetSafePosition(savedPos.lastPosition, savedPos.mapName);
                    if (Vector3.Distance(savedPos.lastPosition, safePos) > 0.1f)
                    {
                        Gizmos.color = Color.red;
                        Gizmos.DrawLine(savedPos.lastPosition, safePos);
                        Gizmos.DrawWireSphere(safePos, 0.3f);
                        Gizmos.color = Color.green;
                    }
                }
            }
        }
    }
}
