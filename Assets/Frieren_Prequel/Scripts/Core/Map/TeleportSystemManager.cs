using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Central hub for managing teleportation system
/// Provides easy access to all teleport-related functionality
/// </summary>
public class TeleportSystemManager : MonoBehaviour
{
    public static TeleportSystemManager Instance;

    [Header("System Status")]
    [SerializeField] private bool systemEnabled = true;
    [SerializeField] private bool showSystemLogs = true;

    [Header("Emergency Settings")]
    [SerializeField] private string emergencyScene = "MainMenu";
    [SerializeField] private Vector3 emergencyPosition = Vector3.zero;

    private Dictionary<string, string> sceneAliases = new Dictionary<string, string>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeSystem();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeSystem()
    {
        // Setup scene aliases for easier teleportation
        SetupDefaultSceneAliases();

        // Validate system components
        ValidateSystemComponents();

        if (showSystemLogs)
            Debug.Log("TeleportSystemManager initialized successfully");
    }

    private void SetupDefaultSceneAliases()
    {
        // Add common scene aliases - you can modify these based on your game's scenes
        sceneAliases.Clear();
        sceneAliases.Add("home", "Village");
        sceneAliases.Add("village", "Village");
        sceneAliases.Add("forest", "Forest");
        sceneAliases.Add("cave", "Cave");
        sceneAliases.Add("menu", "MainMenu");
        sceneAliases.Add("main", "MainMenu");
        sceneAliases.Add("level1", "Level1");
        sceneAliases.Add("level2", "Level2");
    }

    private void ValidateSystemComponents()
    {
        List<string> missingComponents = new List<string>();

        if (TeleportManager.Instance == null)
            missingComponents.Add("TeleportManager");

        if (MapPositionManager.Instance == null)
            missingComponents.Add("MapPositionManager");

        if (TeleportGracePeriod.Instance == null)
            missingComponents.Add("TeleportGracePeriod");

        if (missingComponents.Count > 0)
        {
            Debug.LogWarning($"TeleportSystemManager: Missing components: {string.Join(", ", missingComponents)}");
            Debug.LogWarning("Some teleport features may not work properly. Make sure all required components are in the scene.");
        }
        else
        {
            if (showSystemLogs)
                Debug.Log("All teleport system components found and ready");
        }
    }

    /// <summary>
    /// Teleport to a scene by name or alias
    /// </summary>
    public void TeleportTo(string sceneNameOrAlias)
    {
        if (!systemEnabled)
        {
            Debug.LogWarning("Teleport system is disabled");
            return;
        }

        string actualSceneName = ResolveSceneName(sceneNameOrAlias);

        if (string.IsNullOrEmpty(actualSceneName))
        {
            Debug.LogError($"Could not resolve scene name for: {sceneNameOrAlias}");
            return;
        }

        if (TeleportManager.Instance != null)
        {
            TeleportManager.Instance.TeleportToScene(actualSceneName);
        }
        else
        {
            Debug.LogError("TeleportManager not available for teleportation");
        }
    }

    /// <summary>
    /// Teleport to a specific position in a scene
    /// </summary>
    public void TeleportTo(string sceneNameOrAlias, Vector3 position)
    {
        if (!systemEnabled)
        {
            Debug.LogWarning("Teleport system is disabled");
            return;
        }

        string actualSceneName = ResolveSceneName(sceneNameOrAlias);

        if (string.IsNullOrEmpty(actualSceneName))
        {
            Debug.LogError($"Could not resolve scene name for: {sceneNameOrAlias}");
            return;
        }

        if (TeleportManager.Instance != null)
        {
            TeleportManager.Instance.TeleportToScene(actualSceneName, position);
        }
        else
        {
            Debug.LogError("TeleportManager not available for teleportation");
        }
    }

    /// <summary>
    /// Emergency teleport when something goes wrong
    /// </summary>
    public void EmergencyTeleport()
    {
        Debug.LogWarning("Emergency teleport activated!");

        if (TeleportManager.Instance != null)
        {
            TeleportManager.Instance.EmergencyTeleport(emergencyScene, emergencyPosition);
        }
        else
        {
            // Fallback if TeleportManager is not available
            UnityEngine.SceneManagement.SceneManager.LoadScene(emergencyScene);
        }
    }

    /// <summary>
    /// Check if teleport system is ready
    /// </summary>
    public bool IsSystemReady()
    {
        return systemEnabled &&
               TeleportManager.Instance != null &&
               MapPositionManager.Instance != null &&
               TeleportGracePeriod.Instance != null;
    }

    /// <summary>
    /// Get current teleport status
    /// </summary>
    public bool IsTeleporting()
    {
        if (TeleportManager.Instance != null)
        {
            return TeleportManager.Instance.IsTeleporting();
        }
        return false;
    }

    /// <summary>
    /// Check if in grace period
    /// </summary>
    public bool IsInGracePeriod()
    {
        if (TeleportGracePeriod.Instance != null)
        {
            return TeleportGracePeriod.Instance.IsInGracePeriod();
        }
        return false;
    }

    /// <summary>
    /// Add a scene alias for easier teleportation
    /// </summary>
    public void AddSceneAlias(string alias, string sceneName)
    {
        if (string.IsNullOrEmpty(alias) || string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("Cannot add scene alias: alias or scene name is empty");
            return;
        }

        sceneAliases[alias.ToLower()] = sceneName;
        if (showSystemLogs)
            Debug.Log($"Added scene alias: '{alias}' -> '{sceneName}'");
    }

    /// <summary>
    /// Remove a scene alias
    /// </summary>
    public void RemoveSceneAlias(string alias)
    {
        if (sceneAliases.ContainsKey(alias.ToLower()))
        {
            sceneAliases.Remove(alias.ToLower());
            if (showSystemLogs)
                Debug.Log($"Removed scene alias: '{alias}'");
        }
    }

    /// <summary>
    /// Resolve scene name from alias or return the name as-is
    /// </summary>
    private string ResolveSceneName(string sceneNameOrAlias)
    {
        if (string.IsNullOrEmpty(sceneNameOrAlias))
            return null;

        string lowerInput = sceneNameOrAlias.ToLower();

        if (sceneAliases.ContainsKey(lowerInput))
        {
            return sceneAliases[lowerInput];
        }

        // Return original name if no alias found
        return sceneNameOrAlias;
    }

    /// <summary>
    /// Enable or disable the teleport system
    /// </summary>
    public void SetSystemEnabled(bool enabled)
    {
        systemEnabled = enabled;
        if (showSystemLogs)
            Debug.Log($"Teleport system {(enabled ? "enabled" : "disabled")}");
    }

    /// <summary>
    /// Set emergency teleport destination
    /// </summary>
    public void SetEmergencyDestination(string sceneName, Vector3 position)
    {
        emergencyScene = sceneName;
        emergencyPosition = position;
        if (showSystemLogs)
            Debug.Log($"Emergency destination set to: {sceneName} at {position}");
    }

    /// <summary>
    /// Debug method to print system status
    /// </summary>
    [ContextMenu("Print System Status")]
    public void PrintSystemStatus()
    {
        Debug.Log("=== Teleport System Status ===");
        Debug.Log($"System Enabled: {systemEnabled}");
        Debug.Log($"System Ready: {IsSystemReady()}");
        Debug.Log($"Currently Teleporting: {IsTeleporting()}");
        Debug.Log($"In Grace Period: {IsInGracePeriod()}");
        Debug.Log($"TeleportManager: {(TeleportManager.Instance != null ? "✓" : "✗")}");
        Debug.Log($"MapPositionManager: {(MapPositionManager.Instance != null ? "✓" : "✗")}");
        Debug.Log($"TeleportGracePeriod: {(TeleportGracePeriod.Instance != null ? "✓" : "✗")}");
        Debug.Log($"Scene Aliases: {sceneAliases.Count}");

        foreach (var alias in sceneAliases)
        {
            Debug.Log($"  '{alias.Key}' -> '{alias.Value}'");
        }
    }

    /// <summary>
    /// Force refresh of all system components
    /// </summary>
    [ContextMenu("Refresh System")]
    public void RefreshSystem()
    {
        ValidateSystemComponents();
        if (MapPositionManager.Instance != null)
        {
            MapPositionManager.Instance.InvalidateSceneChangerCache();
        }
        Debug.Log("Teleport system refreshed");
    }
}
