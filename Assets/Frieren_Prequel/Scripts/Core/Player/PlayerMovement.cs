using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] int facingDirection = 1;

    public Rigidbody2D rb;
    public Animator anim;
    private bool isKnockedback;
    public PlayerCombat playerCombat;

    private void Start()
    {
        // Initialize and validate components
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();
        if (anim == null)
            anim = GetComponent<Animator>();
        if (playerCombat == null)
            playerCombat = GetComponent<PlayerCombat>();

        // Validate required components
        if (rb == null)
            Debug.LogError("PlayerMovement: Rigidbody2D component missing on " + gameObject.name);
        if (anim == null)
            Debug.LogError("PlayerMovement: Animator component missing on " + gameObject.name);
        if (playerCombat == null)
            Debug.LogError("PlayerMovement: PlayerCombat component missing on " + gameObject.name);

        // Validate StatsManager
        if (StatsManager.Instance == null)
            Debug.LogError("PlayerMovement: StatsManager.Instance is null! Make sure StatsManager exists in scene.");
    }

    private void Update()
    {
        if (Input.GetButtonDown("Slash") && playerCombat != null && playerCombat.enabled == true)
        {
            playerCombat.Attack();
        }
    }
    // Fixed Update is called 50x frame
    void FixedUpdate()
    {
        if (isKnockedback == false)
        {
            // Safety checks before processing movement
            if (rb == null)
            {
                Debug.LogError("PlayerMovement: Rigidbody2D is null in FixedUpdate!");
                return;
            }

            if (StatsManager.Instance == null)
            {
                Debug.LogError("PlayerMovement: StatsManager.Instance is null in FixedUpdate!");
                return;
            }

            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");

            if (horizontal > 0 && transform.localScale.x < 0 || horizontal < 0 && transform.localScale.x > 0)
            {
                Flip();
            }

            // Safe animation parameter setting
            if (anim != null)
            {
                anim.SetFloat("horizontal", Mathf.Abs(horizontal));
                anim.SetFloat("vertical", Mathf.Abs(vertical));
            }

            // Safe velocity setting
            rb.velocity = new Vector2(horizontal, vertical) * StatsManager.Instance.speed;
        }
    }

    void Flip()
    {
        facingDirection *= -1;
        transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
    }

    public void Knockback(Transform enemy, float force, float stunTime)
    {
        if (enemy == null)
        {
            Debug.LogWarning("PlayerMovement: Knockback called with null enemy transform!");
            return;
        }

        if (rb == null)
        {
            Debug.LogError("PlayerMovement: Cannot apply knockback - Rigidbody2D is null!");
            return;
        }

        isKnockedback = true;
        Vector2 direction = (transform.position - enemy.position).normalized;
        rb.velocity = direction * force;
        StartCoroutine(KnockbackCounter(stunTime));
    }

    IEnumerator KnockbackCounter(float stunTime)
    {
        yield return new WaitForSeconds(stunTime);

        if (rb != null)
        {
            rb.velocity = Vector2.zero; // Reset velocity after knockback
        }

        isKnockedback = false;
    }
}
