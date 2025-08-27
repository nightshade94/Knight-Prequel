using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EnemyState
{
    Idle,
    Chasing,
    Attacking,
    PreExplosion,
    Knockback,
}

public class EnemyMovement : MonoBehaviour
{
    [Header("Enemy Type")]
    [SerializeField] private EnemyType enemyType;
    [SerializeField] float speed;
    [SerializeField] float attackRange = 2f;
    [SerializeField] float attackCooldown = 2f; // Time between attacks
    [SerializeField] float playerDetectRange = 5f; // Range to detect the player
    [SerializeField] float minimumRange = 2f; // Minimum distance to maintain from the player

    public Transform detectionPoint; // Point to check for player detection
    public LayerMask playerLayer; // Layer to detect the player

    private float attackCooldownTimer; // Timer for attack cooldown
    private int facingDirection = 1; // -1 for left, 1 for right
    private EnemyState enemyState, newState;


    private Rigidbody2D rb;
    private Transform player;
    private Animator anim;
    private EnemyCombat enemyCombat;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        enemyCombat = GetComponent<EnemyCombat>();

        // Validate required components
        if (rb == null)
            Debug.LogError("Rigidbody2D component missing on " + gameObject.name);

        if (anim == null)
            Debug.LogError("Animator component missing on " + gameObject.name);
        else if (anim.runtimeAnimatorController == null)
            Debug.LogError($"Animator on {gameObject.name} has no AnimatorController assigned! Please assign an AnimatorController in the Inspector.");

        if (detectionPoint == null)
            Debug.LogError("Detection Point not assigned on " + gameObject.name);

        ChangeState(EnemyState.Idle);
    }

    void Update()
    {
        if (enemyState == EnemyState.Knockback || enemyState == EnemyState.PreExplosion)
        {
            // If the enemy is in Knockback or PreExplosion state, do not update movement or chasing logic
            return;
        }

        CheckForPlayer();

        if (attackCooldownTimer > 0)
        {
            attackCooldownTimer -= Time.deltaTime; // Decrease cooldown timer
        }
    }

    void FixedUpdate()
    {
        // Handle physics-based movement in FixedUpdate for smoother motion
        if (enemyState == EnemyState.Knockback || enemyState == EnemyState.PreExplosion)
        {
            return;
        }

        if (enemyState == EnemyState.Chasing)
        {
            ExecuteMovement();
        }
        else if (enemyState == EnemyState.Attacking)
        {
            rb.velocity = Vector2.zero; // Stop movement while attacking
        }
    }

    void Chase()
    {
        if (player == null) return; // Safety check

        if (player.position.x > transform.position.x && facingDirection == -1 ||
                       player.position.x < transform.position.x && facingDirection == 1)
        {
            Flip(); // Flip the enemy to face the player
        }

        Vector2 direction = (player.position - transform.position).normalized;
        rb.velocity = direction * speed;
    }

    void ExecuteMovement()
    {
        // Unified movement method called from FixedUpdate
        if (player == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (enemyType == EnemyType.Ranged && distanceToPlayer <= minimumRange)
        {
            // Ranged enemy backing away from player
            Vector2 direction = (transform.position - player.position).normalized;
            rb.velocity = direction * speed;
        }
        else
        {
            // Normal chase behavior
            Chase();
        }
    }

    void Flip()
    {
        facingDirection *= -1;
        transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
    }

    private void CheckForPlayer()
    {
        if (detectionPoint == null) return; // Safety check

        Collider2D[] hits = Physics2D.OverlapCircleAll(detectionPoint.position, playerDetectRange, playerLayer);

        if (hits.Length > 0)
        {
            player = hits[0].transform;

            switch (enemyType)
            {
                case EnemyType.Melee:
                    HandleMeleeAI();
                    break;
                case EnemyType.Explosive:
                    HandleExplosiveAI();
                    break;
                case EnemyType.Ranged: // <-- LOGIC MỚI
                    HandleRangedAI();
                    break;
            }
        }
        else
        {
            rb.velocity = Vector2.zero;
            attackCooldownTimer = 0f; // Reset attack cooldown khi mất target
            ChangeState(EnemyState.Idle);
        }
    }

    private void HandleMeleeAI()
    {
        if (player == null) return; // Safety check

        if (Vector2.Distance(transform.position, player.position) <= attackRange && attackCooldownTimer <= 0)
        {
            attackCooldownTimer = attackCooldown;
            ChangeState(EnemyState.Attacking);
        }
        else if (Vector2.Distance(transform.position, player.position) > attackRange)
        {
            ChangeState(EnemyState.Chasing);
            // Movement will be handled in FixedUpdate
        }
    }

    private void HandleExplosiveAI()
    {
        // Barrel doesn't chase. It just checks if the player is in range to start the explosion sequence.
        if (enemyState != EnemyState.PreExplosion)
        {
            rb.velocity = Vector2.zero; // Make sure it doesn't move
            ChangeState(EnemyState.PreExplosion);
        }
    }

    private void HandleRangedAI()
    {
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer > attackRange)
        {
            // Ngoài tầm tấn công - đuổi theo player
            ChangeState(EnemyState.Chasing);
            // Movement will be handled in FixedUpdate
        }
        else if (distanceToPlayer <= attackRange && distanceToPlayer > minimumRange && attackCooldownTimer <= 0)
        {
            // Trong tầm tấn công và không quá gần - tấn công
            attackCooldownTimer = attackCooldown;
            ChangeState(EnemyState.Attacking);
        }
        else if (distanceToPlayer <= minimumRange)
        {
            // Quá gần player - lùi lại
            ChangeState(EnemyState.Chasing);
            // Movement (backing away) will be handled in FixedUpdate
        }
    }

    public void ChangeState(EnemyState newState)
    {
        // Enhanced safety checks
        if (anim == null)
        {
            Debug.LogWarning($"Animator is null on {gameObject.name}");
            enemyState = newState; // Still update state even without animations
            return;
        }

        if (anim.runtimeAnimatorController == null)
        {
            Debug.LogWarning($"Animator on {gameObject.name} has no AnimatorController assigned!");
            enemyState = newState; // Still update state even without animations
            return;
        }

        // Exit current state using safe method
        if (enemyState == EnemyState.Idle)
            SafeSetAnimBool("isIdle", false);
        else if (enemyState == EnemyState.Chasing)
            SafeSetAnimBool("isChasing", false);
        else if (enemyState == EnemyState.Attacking)
            SafeSetAnimBool("isAttacking", false);
        else if (enemyState == EnemyState.PreExplosion)
            SafeSetAnimBool("isPreExplosion", false);

        // Update our current state
        enemyState = newState;

        // Update the new animation parameters using safe method
        if (enemyState == EnemyState.Idle)
            SafeSetAnimBool("isIdle", true);
        else if (enemyState == EnemyState.Chasing)
            SafeSetAnimBool("isChasing", true);
        else if (enemyState == EnemyState.Attacking)
            SafeSetAnimBool("isAttacking", true);
        else if (enemyState == EnemyState.PreExplosion)
            SafeSetAnimBool("isPreExplosion", true);
    }

    public void ResetAttackCooldown()
    {
        attackCooldownTimer = 0f;
    }

    public void ForceCheckForPlayer()
    {
        // Force immediate check for player when recovering from knockback
        CheckForPlayer();
    }

    // Safe animation control method
    private void SafeSetAnimBool(string parameterName, bool value)
    {
        if (anim == null)
        {
            Debug.LogWarning($"Cannot set animation parameter '{parameterName}' - Animator is null on {gameObject.name}");
            return;
        }

        if (anim.runtimeAnimatorController == null)
        {
            Debug.LogWarning($"Cannot set animation parameter '{parameterName}' - No AnimatorController assigned on {gameObject.name}");
            return;
        }

        // Check if parameter exists
        foreach (var param in anim.parameters)
        {
            if (param.name == parameterName && param.type == AnimatorControllerParameterType.Bool)
            {
                anim.SetBool(parameterName, value);
                return;
            }
        }

        Debug.LogWarning($"Animation parameter '{parameterName}' not found in AnimatorController on {gameObject.name}");
    }

    private void OnDrawGizmosSelected()
    {
        if (detectionPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(detectionPoint.position, playerDetectRange);
        }
    }
}