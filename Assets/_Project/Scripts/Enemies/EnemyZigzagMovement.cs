// Propósito: move o disco inimigo para baixo balançando de um lado para o outro e o devolve ao topo ao sair pela parte de baixo.
// Consumido por: prefab EnemyDiscZigzag.
// Camada: gameplay, inimigos.

using UnityEngine;


/// <summary>
/// Faz o disco inimigo descer em zigue-zague. A descida tem velocidade constante e o balanço
/// horizontal segue uma onda senoidal em torno da posição horizontal em que o disco nasceu.
/// O disco nunca passa dos limites laterais da tela.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(EnemyScreenBounds))]
public class EnemyZigzagMovement : MonoBehaviour
{
    public float descentSpeed = 5f;
    public float frequency = 1.5f;

    /// <summary>
    /// Distância máxima do balanço para cada lado do centro, em unidades. Ajustável no Inspector.
    /// </summary>
    public float amplitude = 6f;

    private Rigidbody2D enemyRigidbody;
    private EnemyScreenBounds enemyScreenBounds;
    private float centerX;
    private float elapsedSeconds;

    private void Awake()
    {
        enemyRigidbody = GetComponent<Rigidbody2D>();
        enemyScreenBounds = GetComponent<EnemyScreenBounds>();
    }

    private void Start()
    {
        centerX = transform.position.x;
    }

    private void FixedUpdate()
    {
        elapsedSeconds += Time.fixedDeltaTime;

        float nextHorizontalPosition = CalculateHorizontalPosition();
        float nextVerticalPosition = enemyRigidbody.position.y - descentSpeed * Time.fixedDeltaTime;

        if (nextVerticalPosition < enemyScreenBounds.BottomLimitY)
        {
            enemyRigidbody.position = new Vector2(nextHorizontalPosition, enemyScreenBounds.TopRespawnY);
            return;
        }

        enemyRigidbody.MovePosition(new Vector2(nextHorizontalPosition, nextVerticalPosition));
    }

    /// <summary>
    /// Calcula a posição horizontal do disco: o centro mais o balanço da onda senoidal,
    /// limitada às bordas laterais da tela.
    /// </summary>
    /// <returns>Posição X do disco, em unidades do mundo.</returns>
    private float CalculateHorizontalPosition()
    {
        float swayOffset = Mathf.Sin(elapsedSeconds * frequency) * amplitude;
        float unclampedPosition = centerX + swayOffset;

        return Mathf.Clamp(unclampedPosition, enemyScreenBounds.LeftLimitX, enemyScreenBounds.RightLimitX);
    }
}
