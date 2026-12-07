using UnityEngine;
using UnityEngine.SceneManagement;

public class PlatformerPlayerScript : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float horizontalInput;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    public bool isGrounded;
    public bool canJump;

    [Header("Score")]
    public int coins = 0;

    private Rigidbody2D rb;
    private bool jumpRequested;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (rb == null) //sweet Debug
        {
            Debug.LogError("Falta Rigidbody2D en el Player.");
        }
        if (groundCheck == null)
        {
            Debug.LogError("GroundCheck no esta asignado.");
        }
    }

    void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space))
        {
            jumpRequested = true;
        }
        if (transform.position.y < -7f)
        {
            RestartScene();
        }
    }

    void FixedUpdate()
    {
        if (rb == null || groundCheck == null)
            return;

        // Detectar suelo
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        ) && rb.linearVelocity.y <= 0.1f;

        canJump = isGrounded;

        //Debug.Log(//colision suelo error - aviso
        // "Grounded: " + isGrounded +
        //  " | CanJump: " + canJump +
        //  " | YVel: " + rb.linearVelocity.y
        //);
        
        // Movimiento horizontal
        rb.linearVelocity = new Vector2(
            horizontalInput * moveSpeed,
            rb.linearVelocity.y
        );

        // Salto
        if (jumpRequested && canJump)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );
            isGrounded = false;
            canJump = false;
        }

        jumpRequested = false;
    }

    public void AddScore(int addedScore)
    {
        coins += addedScore;
        Debug.Log("SCORE: " + coins);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Hazard") ||
            collision.gameObject.CompareTag("Enemy"))
        {
            RestartScene();
        }

        if (collision.gameObject.CompareTag("Spring"))
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce * 2f
            );
        }

        if (collision.gameObject.CompareTag("EnemyHitPoint"))
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce * 1.5f
            );
            BossEnemyScript boss = collision.gameObject.GetComponentInParent<BossEnemyScript>();            
            if (boss != null)
            {
                boss.TakeDamage(1);
            }
            else
            {
                AddScore(10);
                if (collision.transform.parent != null)
                Destroy(collision.transform.parent.gameObject);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Spring"))
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce * 2f
            );
        }
        if (collision.gameObject.CompareTag("EnemyHitPoint"))
        {
            AddScore(10);
            Destroy(collision.transform.parent.gameObject);
        }
        if (collision.CompareTag("BossProjectile"))
        {
            RestartScene();
            return;
        }
    }

    private void RestartScene()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    private void OnDrawGizmosSelected() 
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(
                groundCheck.position,
                groundCheckRadius
            );
        }
    }
}