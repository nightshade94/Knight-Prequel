using System.Collections;
using UnityEngine;

public class WinEffects : MonoBehaviour
{
    [Header("Particle Effects")]
    [SerializeField] private ParticleSystem[] winParticles;
    [SerializeField] private float particleDuration = 3f;

    [Header("Screen Effects")]
    [SerializeField] private bool enableScreenFlash = true;
    [SerializeField] private Color flashColor = Color.white;
    [SerializeField] private float flashDuration = 0.3f;
    [SerializeField] private GameObject screenFlashOverlay;

    [Header("Camera Effects")]
    [SerializeField] private bool enableCameraShake = true;
    [SerializeField] private float shakeDuration = 0.5f;
    [SerializeField] private float shakeIntensity = 0.3f;

    [Header("UI Effects")]
    [SerializeField] private bool enableConfetti = true;
    [SerializeField] private GameObject confettiPrefab;
    [SerializeField] private int confettiCount = 20;
    [SerializeField] private Vector2 confettiSpawnArea = new Vector2(10f, 2f);

    private Camera mainCamera;
    private Vector3 originalCameraPosition;
    private CanvasGroup flashCanvasGroup;

    private void Start()
    {
        mainCamera = Camera.main;
        if (mainCamera != null)
            originalCameraPosition = mainCamera.transform.position;

        // Setup screen flash overlay
        if (screenFlashOverlay != null)
        {
            flashCanvasGroup = screenFlashOverlay.GetComponent<CanvasGroup>();
            if (flashCanvasGroup == null)
                flashCanvasGroup = screenFlashOverlay.AddComponent<CanvasGroup>();
            flashCanvasGroup.alpha = 0f;
        }
    }

    public void PlayWinEffects()
    {
        StartCoroutine(PlayAllEffects());
    }

    private IEnumerator PlayAllEffects()
    {
        // Start all effects simultaneously
        if (enableScreenFlash)
            StartCoroutine(ScreenFlash());

        if (enableCameraShake && mainCamera != null)
            StartCoroutine(CameraShake());

        if (enableConfetti)
            StartCoroutine(SpawnConfetti());

        PlayParticleEffects();

        yield return null;
    }

    private void PlayParticleEffects()
    {
        foreach (var particle in winParticles)
        {
            if (particle != null)
            {
                particle.Play();

                // Auto-stop particles after duration
                StartCoroutine(StopParticleAfterDuration(particle, particleDuration));
            }
        }
    }

    private IEnumerator StopParticleAfterDuration(ParticleSystem particle, float duration)
    {
        yield return new WaitForSeconds(duration);
        if (particle != null)
            particle.Stop();
    }

    private IEnumerator ScreenFlash()
    {
        if (flashCanvasGroup == null) yield break;

        screenFlashOverlay.SetActive(true);

        // Flash in
        float elapsedTime = 0f;
        while (elapsedTime < flashDuration * 0.3f)
        {
            elapsedTime += Time.unscaledDeltaTime;
            float alpha = Mathf.Lerp(0f, 0.8f, elapsedTime / (flashDuration * 0.3f));
            flashCanvasGroup.alpha = alpha;
            yield return null;
        }

        // Flash out
        elapsedTime = 0f;
        while (elapsedTime < flashDuration * 0.7f)
        {
            elapsedTime += Time.unscaledDeltaTime;
            float alpha = Mathf.Lerp(0.8f, 0f, elapsedTime / (flashDuration * 0.7f));
            flashCanvasGroup.alpha = alpha;
            yield return null;
        }

        flashCanvasGroup.alpha = 0f;
        screenFlashOverlay.SetActive(false);
    }

    private IEnumerator CameraShake()
    {
        float elapsedTime = 0f;

        while (elapsedTime < shakeDuration)
        {
            elapsedTime += Time.unscaledDeltaTime;

            float intensity = Mathf.Lerp(shakeIntensity, 0f, elapsedTime / shakeDuration);
            Vector3 randomOffset = Random.insideUnitCircle * intensity;

            mainCamera.transform.position = originalCameraPosition + randomOffset;

            yield return null;
        }

        // Reset camera position
        mainCamera.transform.position = originalCameraPosition;
    }

    private IEnumerator SpawnConfetti()
    {
        if (confettiPrefab == null) yield break;

        for (int i = 0; i < confettiCount; i++)
        {
            Vector3 spawnPosition = new Vector3(
                Random.Range(-confettiSpawnArea.x * 0.5f, confettiSpawnArea.x * 0.5f),
                confettiSpawnArea.y,
                0f
            );

            // Spawn relative to camera if possible
            if (mainCamera != null)
            {
                spawnPosition += mainCamera.transform.position;
            }

            GameObject confetti = Instantiate(confettiPrefab, spawnPosition, Random.rotation);

            // Add random force to confetti
            Rigidbody2D rb = confetti.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 force = new Vector2(
                    Random.Range(-5f, 5f),
                    Random.Range(-2f, -8f)
                );
                rb.AddForce(force, ForceMode2D.Impulse);
            }

            // Destroy confetti after some time
            Destroy(confetti, 5f);

            // Small delay between spawns
            yield return new WaitForSecondsRealtime(0.1f);
        }
    }

    // Public methods to play individual effects
    public void PlayParticles()
    {
        PlayParticleEffects();
    }

    public void PlayFlash()
    {
        if (enableScreenFlash)
            StartCoroutine(ScreenFlash());
    }

    public void PlayShake()
    {
        if (enableCameraShake && mainCamera != null)
            StartCoroutine(CameraShake());
    }

    public void PlayConfettiEffect()
    {
        if (enableConfetti)
            StartCoroutine(SpawnConfetti());
    }
}
