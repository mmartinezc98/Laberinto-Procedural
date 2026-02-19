using UnityEngine;

public class ExitDoor : MonoBehaviour
{
    public GameObject doorVisual;
    private bool isOpen = false;

    public void TryExit(bool hasKey)
    {
        if (hasKey)
        {
            OpenDoor();
        }
        else
        {
            Debug.Log("Necesitas la llave para salir");
        }
    }

    private void OpenDoor()
    {
        if (!isOpen)
        {
            isOpen = true;
            doorVisual.SetActive(false);
            Debug.Log("¡Salida abierta!");
        }
    }
}

