using UnityEngine;
using System.Collections.Generic;

public class Brick : MonoBehaviour
{
    [SerializeField] public int   damage                   = 1;
    [SerializeField] public float speed                    = 15f;
    [SerializeField] public float maxTravelDistanceSquared = 500f;
    [SerializeField] public float knockbackForce           = 15f;
    [SerializeField] public float splashRadius             = 2f;

    private Rigidbody2D  rb2d;
    private Collider2D   projectileCollider;
    private Vector2      moveDirection;
    private Vector2      spawnPosition;

    // Para perforación: lista de enemigos ya golpeados (no golpear dos veces al mismo)
    private List<GameObject> hitEnemies = new List<GameObject>();

    void Awake()
    {
        rb2d               = GetComponent<Rigidbody2D>();
        projectileCollider = GetComponent<Collider2D>();
    }

    public void Initialize(Vector2 direction)
    {
        // Sumar bonificaciones encima de los stats base del prefab
        if (WeaponStats.Instance != null)
        {
            damage                   += WeaponStats.Instance.damageBonus;
            speed                    += WeaponStats.Instance.speedBonus;
            maxTravelDistanceSquared += WeaponStats.Instance.rangeBonus;
            knockbackForce           += WeaponStats.Instance.knockbackBonus;
            splashRadius             += WeaponStats.Instance.splashBonus;
        }

        spawnPosition = rb2d != null ? rb2d.position : (Vector2)transform.position;
        moveDirection = direction.normalized;
        if (moveDirection == Vector2.zero) moveDirection = Vector2.right;

        float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    void FixedUpdate()
    {
        rb2d.linearVelocity = moveDirection * speed;

        Vector2 currentPosition = rb2d != null ? rb2d.position : (Vector2)transform.position;
        if ((currentPosition - spawnPosition).sqrMagnitude >= maxTravelDistanceSquared)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Enemy")) return;

        // No golpear al mismo enemigo dos veces (importante en modo perforación)
        if (hitEnemies.Contains(collision.gameObject)) return;
        hitEnemies.Add(collision.gameObject);

        bool isPiercing     = WeaponStats.Instance != null && WeaponStats.Instance.piercing;
        bool hasSplashDmg   = WeaponStats.Instance != null && WeaponStats.Instance.splashDamage;

        // Daño al enemigo golpeado
        HealthComponent health = collision.GetComponent<HealthComponent>();
        if (health != null) health.RemoveHealth(damage);

        // Knockback al enemigo golpeado
        EnemyMovement enemyMovement = collision.GetComponent<EnemyMovement>();
        if (enemyMovement != null)
            enemyMovement.EnterPoolBallState(moveDirection * knockbackForce);

        // Splash: knockback (y daño si aplica) a enemigos cercanos
        Vector2 hitPoint = collision.ClosestPoint(transform.position);
        Collider2D[] nearby = Physics2D.OverlapCircleAll(hitPoint, splashRadius);

        foreach (Collider2D col in nearby)
        {
            if (col == collision) continue;
            if (!col.CompareTag("Enemy")) continue;

            Vector2 dir = ((Vector2)col.transform.position - hitPoint).normalized;
            if (dir == Vector2.zero) dir = Random.insideUnitCircle.normalized;

            EnemyMovement other = col.GetComponent<EnemyMovement>();
            if (other != null) other.EnterPoolBallState(dir * knockbackForce);

            if (hasSplashDmg)
            {
                HealthComponent otherHealth = col.GetComponent<HealthComponent>();
                if (otherHealth != null) otherHealth.RemoveHealth(damage);
            }
        }

        // Sin perforación: detener y destruir el proyectil
        if (!isPiercing)
        {
            if (projectileCollider != null) projectileCollider.enabled = false;
            if (rb2d != null) rb2d.linearVelocity = Vector2.zero;
            Destroy(gameObject);
        }
    }
}
