using UnityEngine;

public class Door : MonoBehaviour
{
    bool isOpen = false;

    public void OpenDoor()
    {
        if (isOpen) return;

        isOpen = true;
        gameObject.SetActive(false);
    }
}
