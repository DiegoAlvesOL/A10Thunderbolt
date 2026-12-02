// Propósito: move o disco inimigo em linha reta para baixo e o devolve ao topo da tela quando ele sai pela parte de baixo.
// Consumido por: prefab EnemyDisc.
// Camada: gameplay, inimigos.

using UnityEngine;


[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class EnemyStraightMovement : MonoBehaviour
{

    public float descentSpeed = 5f;
    
    private Rigidbody2D enemyRigidbody;
    private SpriteRenderer enemySpriteRenderer;
    private Camera mainCamera;

    private void Awake()
    {
        enemyRigidbody = GetComponent<Rigidbody2D>();
        enemySpriteRenderer = GetComponent<SpriteRenderer>();
        mainCamera = Camera.main;
    }


    private void FixedUpdate()
    {
        Vector2 nextPosition = enemyRigidbody.position + Vector2.down * descentSpeed * Time.fixedDeltaTime;

        if (nextPosition.y < CalculateBottomLimitY())
        {
            enemyRigidbody.position = new Vector2(nextPosition.x, CalculateTopRespawnY());
            return;
        }
        enemyRigidbody.MovePosition(nextPosition);
    }
    

    /// <summary>
    /// Calcula o Y abaixo do qual o disco já saiu inteiro pela parte de baixo da tela.
    /// </summary>
    /// <returns>Posição Y do limite inferior, em unidades do mundo.</returns>
    private float CalculateBottomLimitY()
    {
        float halfSpriteHeight = enemySpriteRenderer.bounds.extents.y;
        return mainCamera.transform.position.y - mainCamera.orthographicSize - halfSpriteHeight;
    }
    
    /// <summary>
    /// Calcula o Y logo acima da tela, onde o disco reaparece sem ficar visível no topo.
    /// </summary>
    /// <returns>Posição Y de reaparecimento, em unidades do mundo.</returns>
    private float CalculateTopRespawnY()
    {
        float halfSpriteHeight = enemySpriteRenderer.bounds.extents.y;
        return mainCamera.transform.position.y + mainCamera.orthographicSize + halfSpriteHeight;
    }

}
