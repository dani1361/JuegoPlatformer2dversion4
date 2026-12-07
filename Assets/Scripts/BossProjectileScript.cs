using UnityEngine;

public class BossProjectileScript : MonoBehaviour
{
    [Header("Projectile")]
    [SerializeField] private float lifeTime = 6f;

    private Rigidbody2D rb;
    private Collider2D projectileCollider;
    private Transform owner;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        projectileCollider = GetComponent<Collider2D>();

        if (rb == null)
            Debug.LogError("PROJECTILE: Falta Rigidbody2D.");

        if (projectileCollider == null)
            Debug.LogError("PROJECTILE: Falta Collider2D.");
    }

    public void Initialize(
        Vector2 direction,
        float speed,
        Transform projectileOwner)
    {
        owner = projectileOwner;
        // Evitar colisiones con todos los colliders del jefe.
        if (owner != null && projectileCollider != null)
        {
            Collider2D[] ownerColliders = owner.GetComponentsInChildren<Collider2D>();
            foreach (Collider2D ownerCollider in ownerColliders)
            {
                if (ownerCollider != projectileCollider)
                {
                    Physics2D.IgnoreCollision(
                        projectileCollider,
                        ownerCollider
                    );
                }
            }
        }
        if (rb != null)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = direction.normalized * speed;
        }
        Destroy(gameObject, lifeTime);
        Debug.Log("PROJECTILE: Inicializado y en movimiento.");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Ignorar al jefe.
        if (owner != null &&
            (collision.transform == owner ||
             collision.transform.IsChildOf(owner)))
        {
            return;
        }

        // Impacto contra el jugador.
        if (collision.CompareTag("Player"))
        {
            Debug.Log("PROJECTILE: Impacto contra el jugador.");
            Destroy(gameObject);
            return;
        }
        // Ignorar otros triggers que no sean el jugador.
        if (collision.isTrigger)
            return;

        // Destruir al impactar contra una superficie sólida.
        Debug.Log(
            "PROJECTILE: Impacto contra " + collision.gameObject.name
        );
        Destroy(gameObject);
    }
}