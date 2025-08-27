using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    [Header("Shared Stats")]
    [SerializeField] int damage = 1;
    public Transform attackPoint;
    [SerializeField] float weaponRange;
    [SerializeField] float knockbackForce;
    [SerializeField] float stunTime;
    public LayerMask playerLayer;

    [Header("Ranged Attack Stats")]
    [SerializeField] private GameObject dynamitePrefab;
    [SerializeField] private Transform throwPoint;

    [Header("Explosion Stats")]
    [SerializeField] private GameObject explosionEffectPrefab;


    public void Attack()
    {
        Debug.Log("Enemy Melee Attack!");
        Collider2D[] hitPlayers = Physics2D.OverlapCircleAll(attackPoint.position, weaponRange, playerLayer);
        foreach (Collider2D player in hitPlayers)
        {
            player.GetComponent<PlayerHealth>().ChangeHealth(-damage);
            player.GetComponent<PlayerMovement>().Knockback(transform, knockbackForce, stunTime);
        }
    }

    public void Explode()
    {
        Debug.Log("Bắt đầu nổ quái Explosion!");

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
        Collider2D[] hitPlayers = Physics2D.OverlapCircleAll(transform.position, weaponRange, playerLayer);

        foreach (Collider2D player in hitPlayers)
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

        Debug.Log("Hủy quái Explosion object!");

        // Hủy object
        if (gameObject != null)
        {
            Destroy(gameObject);
        }
    }

    public void ThrowAttack()
    {
        if (dynamitePrefab == null || throwPoint == null)
        {
            Debug.LogError("Dynamite Prefab or Throw Point missing on " + gameObject.name);
            return;
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        GameObject dynamiteInstance = Instantiate(dynamitePrefab, throwPoint.position, Quaternion.identity);

        dynamiteInstance.GetComponent<Dynamite>().Launch(player.transform);
    }
}
