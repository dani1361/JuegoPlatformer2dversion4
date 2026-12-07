using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorScript : MonoBehaviour
{
    [Header("Door Sprites")]
    public Sprite closedDoorSpriteAsset;
    public Sprite openedDoorSpriteAsset;

    [Header("Level Transition")]
    [SerializeField] private string nextSceneName = "Level2";

    private SpriteRenderer sr;
    private bool isOpened = false;
    private bool isTransitioning = false; //agregado en Victoryscene no me acuerdo ver

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) //evita error
        {
            sr.sprite = closedDoorSpriteAsset;
        }
        isOpened = false;
        isTransitioning = false;
    }
    public void OpenDoor()
    {
        if (isOpened) return;
        isOpened = true; //desde false;
        if (sr != null)
        {
            sr.sprite = openedDoorSpriteAsset;
            Debug.Log("PUERTA ABIERTA");
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlatformerPlayerScript player = collision.GetComponentInParent<PlatformerPlayerScript>();
        if (player == null || !isOpened || isTransitioning) return;
        isTransitioning = true;
        if (isOpened)
        {
            Debug.Log("ENTRANDO EN LA PUERTA"); //hmm esto o "¡CARGANDO ESCENA: " + nextSceneName
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.Log("LA PUERTA ESTA CERRADA. RECOGE LA LLAVE.");
        }
    }
}