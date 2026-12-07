using UnityEngine;

public class CoinScript : MonoBehaviour
{
    [Header("Coin")]
    public int coinValue = 15;
    public float rotationYSpeed = 100f;

    private void Update()
    {
        transform.Rotate(0f, rotationYSpeed*Time.deltaTime,0f); 
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlatformerPlayerScript player = collision.GetComponentInParent<PlatformerPlayerScript>();

        if (player == null)
            return;
        player.AddScore(coinValue);
        Destroy(gameObject);
    }
}
