// Propósito: calcula os limites da tela, em unidades do mundo, para os movimentos do disco inimigo.
// Consumido por: EnemyStraightMovement e EnemyZigzagMovement.
// Camada: gameplay, inimigos.

using UnityEngine;

/// <summary>
/// Calcula, a partir da câmera principal e do tamanho do sprite, os limites da tela
/// que o disco inimigo precisa respeitar.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class EnemyScreenBounds : MonoBehaviour
{
    private SpriteRenderer enemySpriteRenderer;
    private Camera mainCamera;

    public float BottomLimitY
    {
        get
        {
            return mainCamera.transform.position.y - mainCamera.orthographicSize - enemySpriteRenderer.bounds.extents.y;
            
        }
    }

    public float TopRespawnY
    {
        get
        {
            return mainCamera.transform.position.y + mainCamera.orthographicSize + enemySpriteRenderer.bounds.extents.y;
        }
    }

    public float LeftLimitX
    {
        get
        {
            float halfCameraWidth = mainCamera.orthographicSize * mainCamera.aspect;
            return mainCamera.transform.position.x - halfCameraWidth + enemySpriteRenderer.bounds.extents.x;
        }
    }

    public float RightLimitX
    {
        get
        {
            float halfCameraWidth = mainCamera.orthographicSize * mainCamera.aspect;
            return mainCamera.transform.position.x + halfCameraWidth - enemySpriteRenderer.bounds.extents.x;
        }
    }

    private void Awake()
    {
        enemySpriteRenderer = GetComponent<SpriteRenderer>();
        mainCamera = Camera.main;
    }
}








