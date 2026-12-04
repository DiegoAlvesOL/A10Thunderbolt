// Propósito: disparar tiros do disco inimigo em intervalos regulares, somente enquanto ele está na tela.
// Consumido por: prefabs EnemyDisc e EnemyDiscZigzag.
// Camada: gameplay, combate.

using UnityEngine;

/// <summary>
/// Dispara um tiro a partir do ponto de disparo do disco a cada intervalo de tempo.
/// O cronômetro começa em um valor sorteado, para os discos não atirarem juntos,
/// e fica parado enquanto o disco está fora da tela.
/// </summary>
[RequireComponent(typeof(EnemyScreenBounds))]
public class EnemyShooter : MonoBehaviour
{
    
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireInterval = 1.5f;

    private EnemyScreenBounds enemyScreenBounds;
    private float fireTimer;

    private void Awake()
    {
        enemyScreenBounds = GetComponent<EnemyScreenBounds>();
    }

    private void Start()
    {
        fireTimer = Random.Range(0f, fireInterval);
    }

    private void Update()
    {
        if (!IsOnScreen())
        {
            return;
        }

        fireTimer = fireTimer + Time.deltaTime;

        if (fireTimer >= fireInterval)
        {
            fireTimer = 0f;
            Fire();
        }
    }

    
    private bool IsOnScreen()
    {
        float enemyHeight = transform.position.y;

        return enemyHeight < enemyScreenBounds.TopRespawnY && enemyHeight > enemyScreenBounds.BottomLimitY;
    }
    
    private void Fire()
    {
        Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
    }
}