// Propósito: guardar as definições das waves e informar a duração total.
// Consumido por: objeto WaveManager, na cena Gameplay.
// Camada: gameplay, waves.

using UnityEngine;


/// <summary>
/// Guarda as 5 waves do jogo, e posso editar no Inspector do Unity.
/// </summary>
public class WaveManager : MonoBehaviour
{

    public WaveDefinition[] waves = new WaveDefinition[]
    {
        new WaveDefinition
        {
            durationInSeconds = 60f,
            straightEnemyCount = 8,
            zigzagEnemyCount = 0,
            spawnIntervalInSeconds = 6f,
            enemySpeed = 4f,
            enemyFireIntervalInSeconds = 2f,
            fuelPickupHorizontalPositions = new float[] { -12f }
        },
        new WaveDefinition
        {
            durationInSeconds = 60f,
            straightEnemyCount = 8,
            zigzagEnemyCount = 4,
            spawnIntervalInSeconds = 4.5f,
            enemySpeed = 4.5f,
            enemyFireIntervalInSeconds = 1.8f,
            fuelPickupHorizontalPositions = new float[] { 12f, -12f }
        },
        new WaveDefinition
        {
            durationInSeconds = 60f,
            straightEnemyCount = 8,
            zigzagEnemyCount = 7,
            spawnIntervalInSeconds = 3.6f,
            enemySpeed = 5f,
            enemyFireIntervalInSeconds = 1.6f,
            fuelPickupHorizontalPositions = new float[] { -12f, 12f }
        },
        new WaveDefinition
        {
            durationInSeconds = 60f,
            straightEnemyCount = 9,
            zigzagEnemyCount = 9,
            spawnIntervalInSeconds = 3f,
            enemySpeed = 5.5f,
            enemyFireIntervalInSeconds = 1.4f,
            fuelPickupHorizontalPositions = new float[] { 12f, -12f, 12f }
        },
        new WaveDefinition
        {
            durationInSeconds = 60f,
            straightEnemyCount = 11,
            zigzagEnemyCount = 11,
            spawnIntervalInSeconds = 2.5f,
            enemySpeed = 6f,
            enemyFireIntervalInSeconds = 1.2f,
            fuelPickupHorizontalPositions = new float[] { -12f, 12f, -12f }
        }
    };
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        LogTotalDuration();
    }

    private void LogTotalDuration()
    {
        float totalDuration = 0f;

        foreach (WaveDefinition waveDefinition in waves)
        {
            totalDuration = totalDuration + waveDefinition.durationInSeconds;
        }
        Debug.Log($"Total duration of {waves.Length} waves: {totalDuration} seconds");
    }

}
