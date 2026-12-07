using UnityEngine;
using UnityEngine.Pool;

public class BossEnemyScript : MonoBehaviour
{
    [Header("Boss Health")]
    public int maxHealth = 5;
    private int currentHealth;

    [Header("Player")]
    [SerializeField] private Transform player;

    [Header("Projectile Attack")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireInterval = 2f;
    [SerializeField] private float projectileSpeed = 8f;

    private float fireTimer = 0f;
    private SpriteRenderer sr;

    private void Start()
    {
        if (player == null)//Buscar al jugador si no fue asignado
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
                player = playerObject.transform;
        }
        if (player == null)
            Debug.LogError("BOSS: No se encontro al jugador");
        if (projectilePrefab == null)
            Debug.LogError("BOSS: Falta Projectile Prefab");
        if (firePoint == null)
            Debug.LogError("BOSS: Falta Fire Point");
        Debug.Log("BOSS: Sistema de ataque iniciado");
    }

    private void Update()
    {
        if (player == null ||
            projectilePrefab == null ||
            firePoint == null)
            return;       
        // Orientar al jefe hacia el jugador
        if (sr != null)
        {
            sr.flipX = player.position.x > transform.position.x;//cambiar > a < si error visual en jefe
        }
        fireTimer += Time.deltaTime;
        if (fireTimer >= fireInterval)
        {
            ShootProjectile();
            fireTimer = 0f;
        }
    }

    private void ShootProjectile()
    {
        Vector2 direction =
            ((Vector2)player.position -
             (Vector2)firePoint.position).normalized;

        GameObject projectile = Instantiate(
            projectilePrefab,
            firePoint.position,
            Quaternion.identity
        );

        BossProjectileScript projectileScript =
            projectile.GetComponent<BossProjectileScript>();

        if (projectileScript != null)
        {
            projectileScript.Initialize(
                direction,
                projectileSpeed,
                transform
            );
            Debug.Log("BOSS: Proyectil disparado correctamente.");
        }
        else
        {
            Debug.LogError("BOSS: El prefab no tiene BossProjectileScript.");
            Destroy(projectile);
        }
    }
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log("BOSS HP: " + currentHealth);//muestra en codigo la salud del jefe
        if (currentHealth <= 0)
        {
            DefeatBoss();
        }
    }
    void DefeatBoss()
    {
        PlatformerPlayerScript playerScript = player.GetComponent<PlatformerPlayerScript>();
        if (playerScript != null)
            playerScript.AddScore(100);
        Debug.Log("BOSS DERROTADO!");
        Destroy(gameObject);
    }    
}
