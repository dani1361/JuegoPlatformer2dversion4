using UnityEngine;

public class KeyScript : MonoBehaviour
{
    [Header("Door Reference")]
    [SerializeField] private DoorScript doorObjectScript;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlatformerPlayerScript player = collision.GetComponentInParent<PlatformerPlayerScript>();
        {
        if (player == null)
            return;

        if (doorObjectScript == null)
        {
            Debug.LogError("KeyScript: No se ha asignado la puerta.");
            return;
        }
        doorObjectScript.OpenDoor();
        Destroy(gameObject);
        }
    }
}