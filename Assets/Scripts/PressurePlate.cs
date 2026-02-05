using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    public Door door;
    bool activated = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (activated) return;

        if (other.CompareTag("PushBlock"))
        {
            activated = true;
            GetComponent<SpriteRenderer>().color = Color.green;
            door.OpenDoor();
        }
    }
}