// Propósito: mover o avião do jogador para a esquerda e para a direita com as teclas A e D, sem sair da tela.
// Consumido por: prefab Player, na cena Gameplay.
// Camada: jogabilidade, jogador.


using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 12f;
    
    private Rigidbody2D playerRigidbody;
    private SpriteRenderer playerSpriteRenderer;
    private Camera mainCamera;
    private float horizontalDirection;


    private void Awake()
    {
        playerRigidbody = GetComponent<Rigidbody2D>();
        playerSpriteRenderer = GetComponent<SpriteRenderer>();
        mainCamera = Camera.main;
    }

    private void Update()
    {
        horizontalDirection = ReadHorizontalDirection();
    }

    private void FixedUpdate()
    {
        float nextPositionX = playerRigidbody.position.x + horizontalDirection * moveSpeed * Time.fixedDeltaTime;
        float horizontalLimit = CalculateHorizontalLimit();

        nextPositionX = Mathf.Clamp(nextPositionX, -horizontalLimit, horizontalLimit);
        playerRigidbody.MovePosition(new Vector2(nextPositionX, playerRigidbody.position.y));
    }


    private float ReadHorizontalDirection()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
        {
            return 0f;
        }

        float direction = 0f;
        if (keyboard.aKey.isPressed)
        {
            direction = direction - 1f;
        }

        if (keyboard.dKey.isPressed)
        {
            direction = direction + 1f;
        }
        return direction;
        
    }

    private float CalculateHorizontalLimit()
    {
        float cameraHalfWidth = mainCamera.orthographicSize * mainCamera.aspect;
        float spriteHalfWidth = playerSpriteRenderer.bounds.extents.x;
        return cameraHalfWidth - spriteHalfWidth;
    }

}