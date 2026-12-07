using UnityEngine;
//Debug.LogError es genial 
public class PlayerGraphicsScript : MonoBehaviour
{
    private SpriteRenderer sr;
    private PlatformerPlayerScript playerScript;

    [Header("Sprites")]
    public Sprite spriteIdleAsset;
    public Sprite spriteJumpAsset;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        playerScript = GetComponent<PlatformerPlayerScript>();

        if (sr == null)
            Debug.LogError("Falta SpriteRenderer en el Player.");

        if (playerScript == null)
            Debug.LogError("Falta PlatformerPlayerScript en el Player.");
    }

    void Update()
    {
        if (sr == null || playerScript == null)
            return;

        // Direccion del personaje
        if (playerScript.horizontalInput > 0)
        {
            sr.flipX = false;
        }
        else if (playerScript.horizontalInput < 0)
        {
            sr.flipX = true;
        }

        // Sprite segun estado del suelo
        if (playerScript.isGrounded)
        {
            sr.sprite = spriteIdleAsset;
        }
        else
        {
            sr.sprite = spriteJumpAsset;
        }
    }
}