using UnityEngine;

public class TeleportGracePeriod : MonoBehaviour
{
    public static TeleportGracePeriod Instance;

    [Header("Grace Period Settings")]
    [SerializeField] private float gracePeriodDuration = 3f; // 3 seconds after teleport
    [SerializeField] private bool showDebugLogs = true;
    [SerializeField] private bool showGracePeriodUI = true;

    [Header("Visual Feedback")]
    [SerializeField] private Color gracePeriodColor = Color.yellow;
    [SerializeField] private float flashInterval = 0.5f;

    private bool isInGracePeriod = false;
    private float gracePeriodEndTime = 0f;
    private SpriteRenderer playerRenderer;
    private Color originalPlayerColor;
    private bool isFlashing = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        FindPlayerRenderer();
    }

    private void Update()
    {
        if (isInGracePeriod)
        {
            if (Time.time >= gracePeriodEndTime)
            {
                EndGracePeriod();
            }
            else if (showGracePeriodUI && playerRenderer != null)
            {
                HandleVisualFeedback();
            }
        }
    }

    private void FindPlayerRenderer()
    {
        try
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerRenderer = player.GetComponent<SpriteRenderer>();
                if (playerRenderer != null)
                {
                    originalPlayerColor = playerRenderer.color;
                    if (showDebugLogs)
                        Debug.Log("TeleportGracePeriod: Found player SpriteRenderer");
                }
                else
                {
                    if (showDebugLogs)
                        Debug.LogWarning("TeleportGracePeriod: Player found but no SpriteRenderer component");
                }
            }
            else
            {
                if (showDebugLogs)
                    Debug.LogWarning("TeleportGracePeriod: Player not found for visual effects");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"TeleportGracePeriod: Error finding player renderer: {e.Message}");
        }
    }

    public void StartGracePeriod()
    {
        if (gracePeriodDuration <= 0)
        {
            Debug.LogWarning("TeleportGracePeriod: Grace period duration is 0 or negative, skipping");
            return;
        }

        isInGracePeriod = true;
        gracePeriodEndTime = Time.time + gracePeriodDuration;

        if (showDebugLogs)
            Debug.Log($"🛡️ Teleport grace period started for {gracePeriodDuration} seconds");

        // Find player renderer in new scene
        FindPlayerRenderer();

        // Notify all SceneChangers about grace period
        try
        {
            NotifySceneChangers(true);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error notifying SceneChangers about grace period start: {e.Message}");
        }
    }

    public void EndGracePeriod()
    {
        isInGracePeriod = false;

        if (showDebugLogs)
            Debug.Log("✅ Teleport grace period ended");

        // Stop visual effects
        if (playerRenderer != null)
        {
            playerRenderer.color = originalPlayerColor;
            isFlashing = false;
        }

        // Notify all SceneChangers that grace period ended
        NotifySceneChangers(false);
    }

    private void NotifySceneChangers(bool gracePeriodActive)
    {
        try
        {
            // Find SceneChanger components using reflection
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

            if (sceneChangerComponents.Count == 0)
            {
                if (showDebugLogs)
                    Debug.LogWarning("No SceneChangers found to notify about grace period");
                return;
            }

            int notifiedCount = 0;
            foreach (var sceneChanger in sceneChangerComponents)
            {
                if (sceneChanger != null)
                {
                    // SceneChangers now have direct reference to TeleportGracePeriod
                    // so they can check grace period status directly via Instance
                    notifiedCount++;
                }
            }

            if (showDebugLogs)
                Debug.Log($"Grace period status ({gracePeriodActive}) available to {notifiedCount} SceneChangers");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error notifying SceneChangers: {e.Message}");
        }
    }

    private void HandleVisualFeedback()
    {
        if (playerRenderer == null) return;

        // Flash player color during grace period
        if (Time.time % (flashInterval * 2) < flashInterval)
        {
            if (!isFlashing)
            {
                playerRenderer.color = gracePeriodColor;
                isFlashing = true;
            }
        }
        else
        {
            if (isFlashing)
            {
                playerRenderer.color = originalPlayerColor;
                isFlashing = false;
            }
        }
    }

    public bool IsInGracePeriod()
    {
        return isInGracePeriod;
    }

    public float GetRemainingGracePeriod()
    {
        if (!isInGracePeriod) return 0f;
        return Mathf.Max(0f, gracePeriodEndTime - Time.time);
    }

    public void SetGracePeriodDuration(float duration)
    {
        if (duration < 0.1f)
        {
            Debug.LogWarning("Grace period duration cannot be less than 0.1 seconds");
            gracePeriodDuration = 0.1f;
        }
        else if (duration > 30f)
        {
            Debug.LogWarning("Grace period duration cannot be more than 30 seconds");
            gracePeriodDuration = 30f;
        }
        else
        {
            gracePeriodDuration = duration;
        }

        if (showDebugLogs)
            Debug.Log($"Grace period duration set to {gracePeriodDuration} seconds");
    }

    public void ForceEndGracePeriod()
    {
        if (isInGracePeriod)
        {
            EndGracePeriod();
            if (showDebugLogs)
                Debug.Log("⚡ Grace period force ended");
        }
    }

    // Called when scene changes
    public void OnSceneChanged()
    {
        // Find player renderer in new scene
        StartCoroutine(DelayedPlayerFind());
    }

    private System.Collections.IEnumerator DelayedPlayerFind()
    {
        yield return new WaitForSeconds(0.1f);
        FindPlayerRenderer();
    }

    private void OnGUI()
    {
        if (!showGracePeriodUI || !isInGracePeriod) return;

        float remainingTime = GetRemainingGracePeriod();

        // Show countdown in top-right corner
        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = 16;
        style.normal.textColor = Color.white;
        style.normal.background = MakeTexture(2, 2, new Color(0, 0, 0, 0.7f));

        string countdownText = $"Teleport Protection: {remainingTime:F1}s";
        Vector2 textSize = style.CalcSize(new GUIContent(countdownText));

        Rect boxRect = new Rect(Screen.width - textSize.x - 20, 20, textSize.x + 10, textSize.y + 10);
        GUI.Box(boxRect, countdownText, style);
    }

    private Texture2D MakeTexture(int width, int height, Color color)
    {
        Color[] pix = new Color[width * height];
        for (int i = 0; i < pix.Length; i++)
            pix[i] = color;

        Texture2D result = new Texture2D(width, height);
        result.SetPixels(pix);
        result.Apply();
        return result;
    }
}
