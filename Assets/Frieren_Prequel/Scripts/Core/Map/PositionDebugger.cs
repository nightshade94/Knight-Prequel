using UnityEngine;

public class PositionDebugger : MonoBehaviour
{
    [Header("Debug Controls")]
    [SerializeField] private bool enableDebugUI = true;
    // [SerializeField] private string targetSceneName = "Level1"; // Thay đổi thành tên scene của bạn

    void Start()
    {
        Debug.Log("=== POSITION DEBUGGER STARTED ===");
        Debug.Log("CONTROLS:");
        Debug.Log("P = Save position manually");
        Debug.Log("L = Check saved position");
        Debug.Log("I = Check PlayerPrefs data");
        Debug.Log("R = Reset all positions");
        Debug.Log("D = Debug system status");
        Debug.Log("=====================================");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            TestSavePosition();
        }

        if (Input.GetKeyDown(KeyCode.L))
        {
            TestLoadPosition();
        }

        if (Input.GetKeyDown(KeyCode.I))
        {
            TestPlayerPrefs();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetAllPositions();
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            DebugSystemStatus();
        }
    }

    private void TestSavePosition()
    {
        Debug.Log("=== TESTING SAVE POSITION ===");

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogError("❌ Player with tag 'Player' not found!");
            return;
        }

        Debug.Log($"✅ Player found at position: {player.transform.position}");

        if (MapPositionManager.Instance == null)
        {
            Debug.LogError("❌ MapPositionManager.Instance is NULL!");
            return;
        }

        Debug.Log("✅ MapPositionManager found");
        MapPositionManager.Instance.SaveCurrentPlayerPosition();
        Debug.Log("✅ Save position called");
    }

    private void TestLoadPosition()
    {
        Debug.Log("=== TESTING LOAD POSITION ===");

        string currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        Debug.Log($"Current scene: {currentScene}");

        if (MapPositionManager.Instance == null)
        {
            Debug.LogError("❌ MapPositionManager.Instance is NULL!");
            return;
        }

        bool hasPosition = MapPositionManager.Instance.HasSavedPosition(currentScene);
        Debug.Log($"Has saved position for {currentScene}: {hasPosition}");

        if (hasPosition)
        {
            Vector3 savedPos = MapPositionManager.Instance.GetSavedPosition(currentScene);
            Debug.Log($"✅ Saved position: {savedPos}");

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                Debug.Log($"Current player position: {player.transform.position}");
                float distance = Vector3.Distance(player.transform.position, savedPos);
                Debug.Log($"Distance from saved: {distance:F2}");
            }
        }
        else
        {
            Debug.Log("❌ No saved position found");
        }
    }

    private void TestPlayerPrefs()
    {
        Debug.Log("=== TESTING PLAYERPREFS ===");

        string currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        string key = "MapPosition_" + currentScene;

        Debug.Log($"Checking key: {key}");

        if (PlayerPrefs.HasKey(key))
        {
            string data = PlayerPrefs.GetString(key);
            Debug.Log($"✅ Found data: {data}");
        }
        else
        {
            Debug.Log($"❌ No data found for key: {key}");
        }

        // Check registry
        if (PlayerPrefs.HasKey("SavedMapNames"))
        {
            string registry = PlayerPrefs.GetString("SavedMapNames");
            Debug.Log($"✅ Map registry: {registry}");
        }
        else
        {
            Debug.Log("❌ No map registry found");
        }
    }

    private void ResetAllPositions()
    {
        Debug.Log("=== RESETTING ALL POSITIONS ===");

        if (MapPositionManager.Instance != null)
        {
            MapPositionManager.Instance.ClearAllSavedPositions();
            Debug.Log("✅ All positions cleared via MapPositionManager");
        }

        // Also clear registry
        PlayerPrefs.DeleteKey("SavedMapNames");
        PlayerPrefs.Save();
        Debug.Log("✅ Registry cleared");
    }

    private void DebugSystemStatus()
    {
        Debug.Log("=== SYSTEM STATUS ===");

        // Check managers
        Debug.Log($"MapPositionManager.Instance: {(MapPositionManager.Instance != null ? "✅ OK" : "❌ NULL")}");
        Debug.Log($"TeleportManager.Instance: {(TeleportManager.Instance != null ? "✅ OK" : "❌ NULL")}");

        // Check player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Debug.Log($"Player GameObject: {(player != null ? "✅ OK" : "❌ NULL")}");

        if (player != null)
        {
            Debug.Log($"Player position: {player.transform.position}");

            PlayerPositionTracker tracker = player.GetComponent<PlayerPositionTracker>();
            Debug.Log($"PlayerPositionTracker: {(tracker != null ? "✅ OK" : "❌ Missing")}");

            if (tracker != null)
            {
                Debug.Log($"Tracker is tracking: {tracker.IsTracking()}");
            }
        }

        // Check current scene
        string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        Debug.Log($"Current scene: {sceneName}");

        if (MapPositionManager.Instance != null)
        {
            bool hasPos = MapPositionManager.Instance.HasSavedPosition(sceneName);
            Debug.Log($"Scene has saved position: {hasPos}");

            if (hasPos)
            {
                Vector3 pos = MapPositionManager.Instance.GetSavedPosition(sceneName);
                Debug.Log($"Saved position: {pos}");
            }
        }
    }

    private void OnGUI()
    {
        if (!enableDebugUI) return;

        GUILayout.BeginArea(new Rect(10, 10, 400, 200));
        GUILayout.Box("Position System Debugger");

        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Save Position (P)"))
        {
            TestSavePosition();
        }
        if (GUILayout.Button("Load Position (L)"))
        {
            TestLoadPosition();
        }
        GUILayout.EndHorizontal();

        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Check PlayerPrefs (I)"))
        {
            TestPlayerPrefs();
        }
        if (GUILayout.Button("Reset All (R)"))
        {
            ResetAllPositions();
        }
        GUILayout.EndHorizontal();

        if (GUILayout.Button("Debug Status (D)"))
        {
            DebugSystemStatus();
        }

        GUILayout.Space(10);

        string currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        GUILayout.Label($"Current Scene: {currentScene}");

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            GUILayout.Label($"Player Position: {player.transform.position}");
        }

        if (MapPositionManager.Instance != null)
        {
            bool hasPos = MapPositionManager.Instance.HasSavedPosition(currentScene);
            GUILayout.Label($"Has Saved Position: {hasPos}");
        }

        GUILayout.EndArea();
    }
}
