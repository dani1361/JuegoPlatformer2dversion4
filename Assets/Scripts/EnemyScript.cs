using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    public float hp = 5f;
    public float moveSpeed;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private int direction = -1;
    private bool isFacingRight = false;
    float timer= 0f;
    public float changeDirectionTime=3f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        if(sr != null)
        {
            sr.flipX = !isFacingRight;
        }
        timer=changeDirectionTime/2;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer > changeDirectionTime)
        {
            isFacingRight= !isFacingRight;
            timer=0;
        }
        direction = isFacingRight ? 1 : -1;
        if (sr != null)
        {
            sr.flipX = !isFacingRight;
        }
    }

    void FixedUpdate()
    {
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
        }        
    }
}