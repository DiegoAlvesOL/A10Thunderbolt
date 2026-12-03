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
    private EnemyScreenBounds enemyScreenBounds;
    

    private void Awake()
    {
        enemyRigidbody = GetComponent<Rigidbody2D>();
        enemyScreenBounds = GetComponent<EnemyScreenBounds>();

    }


    private void FixedUpdate()
    {
        Vector2 nextPosition = enemyRigidbody.position + Vector2.down * descentSpeed * Time.fixedDeltaTime;

        if (nextPosition.y < enemyScreenBounds.BottomLimitY)
        {
            enemyRigidbody.position = new Vector2(nextPosition.x, enemyScreenBounds.TopRespawnY);
            return;
        }
        enemyRigidbody.MovePosition(nextPosition);
    }
}
