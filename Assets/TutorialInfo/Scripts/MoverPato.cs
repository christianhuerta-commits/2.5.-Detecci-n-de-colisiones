using UnityEngine;

public class MoverPato : MonoBehaviour 
{
    void OnMouseDrag()
    {
        // Convierte la posición del mouse al mundo del juego
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0; // Mantiene al pato en 2D
        transform.position = mousePos;
    }
}