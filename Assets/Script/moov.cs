using UnityEngine;
using UnityEngine.InputSystem; // Nécessite le package Input System


public class moov : MonoBehaviour
{
    public float speed = 10f;
    public float edgePercentage = 0.1f; // 0.1 correspond à 10%

    void Update()
    {
        Vector3 move = Vector3.zero;
        float screenWidth = Screen.width;
        float screenHeight = Screen.height;

        // Récupérer la position de la souris
        Vector2 mousePos = Mouse.current.position.ReadValue();

        // Détection Haut (Y > 90% de la hauteur)
        if (mousePos.y > screenHeight * (1 - edgePercentage))
        {
            move += Vector3.up;
        }
        // Détection Bas (Y < 10% de la hauteur)
        else if (mousePos.y < screenHeight * edgePercentage)
        {
            move -= Vector3.up;
        }

        // Détection Droite (X > 90% de la largeur)
        if (mousePos.x > screenWidth * (1 - edgePercentage))
        {
            move += Vector3.right;
        }
        // Détection Gauche (X < 10% de la largeur)
        else if (mousePos.x < screenWidth * edgePercentage)
        {
            move -= Vector3.right;
        }

        // Appliquer le mouvement
        transform.Translate(move * speed * Time.deltaTime, Space.World);
    }
}