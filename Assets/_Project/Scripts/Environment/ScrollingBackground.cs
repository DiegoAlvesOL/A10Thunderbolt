// Propósito: rolar duas faixas de Tilemap para baixo, dando a sensação de voo sobre o mar.
// Consumido por: GameObject Sea, na cena Gameplay.
// Camada: apresentação, cenário.

using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{

    public float scrollSpeed = 4f;

    public float stripHeight = 50f;
    public Transform firstStrip;
    public Transform secondStrip;
    
    // Update is called once per frame
    private void Update()
    {
        float distanceThisFrame = scrollSpeed * Time.deltaTime;
        
        firstStrip.position = firstStrip.position + Vector3.down * distanceThisFrame;
        secondStrip.position = secondStrip.position + Vector3.down * distanceThisFrame;
        
        RepositionIfOffScreen(firstStrip, secondStrip);
        RepositionIfOffScreen(secondStrip, firstStrip);
        
    }

    private void RepositionIfOffScreen(Transform stripToCheck, Transform otherStrip)
    {
        if (stripToCheck.position.y <= -stripHeight)
        {
            Vector3 newPosition = stripToCheck.position;
            newPosition.y = otherStrip.position.y + stripHeight;
            stripToCheck.position = newPosition;
        }
    }

}
