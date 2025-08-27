// Dynamite.cs
using UnityEngine;
using System.Collections;

public class Dynamite : MonoBehaviour
{
    [SerializeField] private float speed = 25f; // Tăng tốc độ từ 10f lên 25f
    [SerializeField] private int damage = 2;
    [SerializeField] private float explosionRadius = 1.5f;
    [SerializeField] private float maxTravelTime = 3f; // Thời gian tối đa trước khi tự nổ
    [SerializeField] private float maxTravelDistance = 10f; // Khoảng cách tối đa trước khi tự nổ
    [SerializeField] float knockbackForce;
    [SerializeField] float stunTime;
    [SerializeField] private GameObject explosionEffectPrefab;

    [Header("Physics Settings")]
    [SerializeField] private float gravityScale = 0.5f; // Giảm gravity để bay xa hơn
    [SerializeField] private float linearDrag = 0f; // Không có air resistance
    [SerializeField] private float angularDrag = 0f; // Không có rotational drag

    private Rigidbody2D rb;
    private Vector2 launchDirection;
    private Vector3 startPosition;
    private bool hasExploded = false;
    private float travelTime = 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;

        // Cấu hình Rigidbody2D để tối ưu tốc độ
        if (rb != null)
        {
            rb.gravityScale = gravityScale;
            rb.drag = linearDrag;
            rb.angularDrag = angularDrag;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous; // Tránh miss collision ở tốc độ cao
        }
    }

    private void Update()
    {
        if (hasExploded) return;

        travelTime += Time.deltaTime;

        // Debug velocity để kiểm tra tốc độ thực tế
        if (rb != null && Time.frameCount % 30 == 0) // Log mỗi 30 frames
        {
            Debug.Log($"Dynamite velocity: {rb.velocity.magnitude:F2}, position: {transform.position}");
        }

        // Tự nổ sau một khoảng thời gian
        if (travelTime >= maxTravelTime)
        {
            Explode();
            return;
        }

        // Tự nổ sau khi di chuyển quá xa
        float distanceTraveled = Vector3.Distance(startPosition, transform.position);
        if (distanceTraveled >= maxTravelDistance)
        {
            Explode();
            return;
        }
    }
    public void Launch(Transform playerTransform)
    {
        launchDirection = (playerTransform.position - transform.position).normalized;

        // Sử dụng AddForce để tạo chuyển động mạnh mẽ hơn
        rb.velocity = Vector2.zero; // Reset velocity trước
        rb.AddForce(launchDirection * speed, ForceMode2D.Impulse);

        // Alternative: Sử dụng velocity trực tiếp nhưng với giá trị cao hơn
        // rb.velocity = launchDirection * speed;

        // Tùy chọn: Xoay nhưng giới hạn góc để không bị lật ngược
        float angle = Mathf.Atan2(launchDirection.y, launchDirection.x) * Mathf.Rad2Deg;

        // Giới hạn góc xoay từ -45 đến 45 độ để tránh lật ngược
        angle = Mathf.Clamp(angle, -45f, 45f);
        transform.rotation = Quaternion.Euler(0, 0, angle);

        startPosition = transform.position;
        travelTime = 0f;

        Debug.Log($"Dynamite launched with speed: {speed}, direction: {launchDirection}, initial velocity: {rb.velocity.magnitude}");
    }

    // Alternative launch method using direct velocity (for testing)
    public void LaunchWithVelocity(Transform playerTransform)
    {
        launchDirection = (playerTransform.position - transform.position).normalized;
        rb.velocity = launchDirection * speed * 2f; // Multiply by 2 for extra speed

        float angle = Mathf.Atan2(launchDirection.y, launchDirection.x) * Mathf.Rad2Deg;
        angle = Mathf.Clamp(angle, -45f, 45f);
        transform.rotation = Quaternion.Euler(0, 0, angle);

        startPosition = transform.position;
        travelTime = 0f;

        Debug.Log($"Dynamite launched with direct velocity: {rb.velocity.magnitude}");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("ĐÃ VA CHẠM VỚI: " + collision.gameObject.name + " | Layer: " + LayerMask.LayerToName(collision.gameObject.layer));

        if (hasExploded) return;

        // Nổ khi va chạm với bất kỳ object nào
        Explode();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Nổ khi chạm vào player (nếu dynamite có trigger collider)
        if (other.CompareTag("Player") && !hasExploded)
        {
            Explode();
        }
    }

    private void Explode()
    {
        if (hasExploded) return;
        hasExploded = true;

        Debug.Log("Bắt đầu nổ dynamite!");

        // Dừng chuyển động
        rb.velocity = Vector2.zero;
        rb.isKinematic = true;

        // Tắt visual và collider ngay lập tức
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
            spriteRenderer.enabled = false;

        Collider2D collider = GetComponent<Collider2D>();
        if (collider != null)
            collider.enabled = false;

        // Tạo hiệu ứng nổ
        if (explosionEffectPrefab != null)
        {
            GameObject explosionEffect = Instantiate(explosionEffectPrefab, transform.position, Quaternion.identity);
            // Tự hủy effect sau 2 giây
            Destroy(explosionEffect, 2f);
        }

        // Gây sát thương cho player trong vùng nổ
        Collider2D[] hitPlayers = Physics2D.OverlapCircleAll(transform.position, explosionRadius, LayerMask.GetMask("Player"));

        foreach (var player in hitPlayers)
        {
            PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
            PlayerMovement playerMovement = player.GetComponent<PlayerMovement>();

            if (playerHealth != null)
                playerHealth.ChangeHealth(-damage);

            if (playerMovement != null)
                playerMovement.Knockback(transform, knockbackForce, stunTime);
        }

        // Sử dụng Coroutine để đảm bảo object được hủy sau khi explosion effect được tạo
        StartCoroutine(DestroyAfterExplosion());
    }

    private IEnumerator DestroyAfterExplosion()
    {
        // Chờ 1 frame để đảm bảo explosion effect được tạo
        yield return null;

        Debug.Log("Hủy dynamite object!");

        // Hủy object
        if (gameObject != null)
        {
            Destroy(gameObject);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);

        // Hiển thị khoảng cách tối đa
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, maxTravelDistance);
    }
}