using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyKnockback : MonoBehaviour
{
    private Rigidbody2D rb;
    private EnemyMovement enemyMovement;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyMovement = GetComponent<EnemyMovement>();
    }
    public void Knockback(Transform playerTransform, float knockbackValue, float knockbackTime, float stunDuration)
    {
        enemyMovement.ChangeState(EnemyState.Knockback);
        StartCoroutine(StunTimer(knockbackTime, stunDuration));
        Vector2 direction = (transform.position - playerTransform.position).normalized;
        rb.velocity = direction * knockbackValue;
        Debug.Log("Enemy: Knockback applied!");
    }
    IEnumerator StunTimer(float knockbackTime, float stunDuration)
    {
        Debug.Log("Stunning start!");
        yield return new WaitForSeconds(knockbackTime);
        rb.velocity = Vector2.zero;
        yield return new WaitForSeconds(stunDuration);

        // Reset attack cooldown để quái có thể tấn công ngay lập tức
        enemyMovement.ResetAttackCooldown();
        enemyMovement.ChangeState(EnemyState.Idle);

        // Force check for player ngay sau khi recovery
        enemyMovement.ForceCheckForPlayer();
        Debug.Log("Stunning finished!");
    }
}
