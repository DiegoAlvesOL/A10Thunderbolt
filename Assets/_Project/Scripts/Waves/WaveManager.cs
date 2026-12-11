// Propósito: controlar a sequência das waves, fazer nascer os discos e os G e contar os discos vivos.
// Consumido por: objeto WaveManager, na cena Gameplay, e EnemyHealth.
// Camada: gameplay, waves.

using UnityEngine;

/// <summary>
/// Guarda as 5 waves do jogo, editáveis no Inspector, e as executa em sequência.
/// </summary>
public class WaveManager : MonoBehaviour
{
    
    public GameObject straightEnemyPrefab;
    public GameObject zigzagEnemyPrefab;
    public GameObject fuelPickupPrefab;
    public GameManager gameManager;

    /// <summary>
    /// Número da wave em que a partida começa. Serve para testes, na entrega deve ser 1.
    /// </summary>
    public int startingWaveNumber = 1;
    public float safeCenterWidth = 6f;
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

    private Camera mainCamera;
    private int currentWaveIndex;
    private float waveElapsedSeconds;
    private float nextEnemySpawnTime;
    private int remainingStraightEnemies;
    private int remainingZigzagEnemies;
    private int spawnedFuelPickupCount;
    private bool areAllWavesFinished;
    private int aliveEnemyCount;

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    private void Start()
    {
        LogTotalDuration();
        int validWaveNumber = Mathf.Clamp(startingWaveNumber, 1, waves.Length);
        StartWave(validWaveNumber - 1);
    }

    private void Update()
    {
        if (gameManager.CurrentState != GameState.Playing)
        {
            return;
        }

        if (areAllWavesFinished)
        {
            return;
        }

        WaveDefinition currentWave = waves[currentWaveIndex];
        waveElapsedSeconds = waveElapsedSeconds + Time.deltaTime;

        SpawnEnemyWhenDue(currentWave);
        SpawnFuelPickupWhenDue(currentWave);

        if (waveElapsedSeconds >= currentWave.durationInSeconds)
        {
            AdvanceToNextWave();
        }
    }

    /// <summary>
    /// Dá baixa em um disco destruído e verifica a vitória.
    /// </summary>
    public void RegisterEnemyDestroyed()
    {
        aliveEnemyCount = aliveEnemyCount - 1;
        gameManager.RegisterEnemyDestroyed();
        Debug.Log($"Discos vivos: {aliveEnemyCount}");

        gameManager.CheckVictory(areAllWavesFinished, aliveEnemyCount);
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

    private void StartWave(int waveIndex)
    {
        currentWaveIndex = waveIndex;
        waveElapsedSeconds = 0f;
        nextEnemySpawnTime = 0f;
        remainingStraightEnemies = waves[waveIndex].straightEnemyCount;
        remainingZigzagEnemies = waves[waveIndex].zigzagEnemyCount;
        spawnedFuelPickupCount = 0;

        Debug.Log($"Wave {waveIndex + 1} started");
    }

    private void AdvanceToNextWave()
    {
        int nextWaveIndex = currentWaveIndex + 1;

        if (nextWaveIndex >= waves.Length)
        {
            areAllWavesFinished = true;
            Debug.Log("All waves finished");
            gameManager.CheckVictory(areAllWavesFinished, aliveEnemyCount);
            return;
        }

        StartWave(nextWaveIndex);
    }

    private void SpawnEnemyWhenDue(WaveDefinition currentWave)
    {
        int remainingEnemies = remainingStraightEnemies + remainingZigzagEnemies;

        if (remainingEnemies == 0 || waveElapsedSeconds < nextEnemySpawnTime)
        {
            return;
        }

        int drawnNumber = Random.Range(0, remainingEnemies);

        if (drawnNumber < remainingStraightEnemies)
        {
            SpawnStraightEnemy(currentWave);
            remainingStraightEnemies = remainingStraightEnemies - 1;
        }
        else
        {
            SpawnZigzagEnemy(currentWave);
            remainingZigzagEnemies = remainingZigzagEnemies - 1;
        }

        nextEnemySpawnTime = nextEnemySpawnTime + currentWave.spawnIntervalInSeconds;
    }

    private void SpawnStraightEnemy(WaveDefinition currentWave)
    {
        float noSwayDistance = 0f;
        GameObject enemy = SpawnEnemy(straightEnemyPrefab, noSwayDistance, currentWave);

        enemy.GetComponent<EnemyStraightMovement>().descentSpeed = currentWave.enemySpeed;
    }

    private void SpawnZigzagEnemy(WaveDefinition currentWave)
    {
        float swayDistance = zigzagEnemyPrefab.GetComponent<EnemyZigzagMovement>().amplitude;
        GameObject enemy = SpawnEnemy(zigzagEnemyPrefab, swayDistance, currentWave);

        enemy.GetComponent<EnemyZigzagMovement>().descentSpeed = currentWave.enemySpeed;
    }

    private GameObject SpawnEnemy(GameObject enemyPrefab, float swayDistance, WaveDefinition currentWave)
    {
        Vector2 spawnPosition = new Vector2(
            DrawEnemyHorizontalPosition(enemyPrefab, swayDistance),
            CalculateSpawnHeight(enemyPrefab));

        GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        enemy.GetComponent<EnemyShooter>().fireInterval = currentWave.enemyFireIntervalInSeconds;
        enemy.GetComponent<EnemyHealth>().waveManager = this;
        aliveEnemyCount = aliveEnemyCount + 1;

        return enemy;
    }

    private float DrawEnemyHorizontalPosition(GameObject enemyPrefab, float swayDistance)
    {
        float enemyHalfWidth = enemyPrefab.GetComponent<SpriteRenderer>().sprite.bounds.extents.x;
        float halfCameraWidth = mainCamera.orthographicSize * mainCamera.aspect;

        float maximumDistance = halfCameraWidth - enemyHalfWidth;
        float minimumDistance = safeCenterWidth / 2f + enemyHalfWidth + swayDistance;
        minimumDistance = Mathf.Min(minimumDistance, maximumDistance);

        float distanceFromCenter = Random.Range(minimumDistance, maximumDistance);

        if (Random.value < 0.5f)
        {
            distanceFromCenter = -distanceFromCenter;
        }

        return mainCamera.transform.position.x + distanceFromCenter;
    }

    private void SpawnFuelPickupWhenDue(WaveDefinition currentWave)
    {
        int fuelPickupCount = currentWave.fuelPickupHorizontalPositions.Length;

        if (spawnedFuelPickupCount >= fuelPickupCount)
        {
            return;
        }

        float fuelPickupInterval = currentWave.durationInSeconds / (fuelPickupCount + 1);
        float nextFuelPickupTime = fuelPickupInterval * (spawnedFuelPickupCount + 1);

        if (waveElapsedSeconds < nextFuelPickupTime)
        {
            return;
        }

        Vector2 spawnPosition = new Vector2(
            currentWave.fuelPickupHorizontalPositions[spawnedFuelPickupCount],
            CalculateSpawnHeight(fuelPickupPrefab));

        Instantiate(fuelPickupPrefab, spawnPosition, Quaternion.identity);
        spawnedFuelPickupCount = spawnedFuelPickupCount + 1;
    }

    private float CalculateSpawnHeight(GameObject prefab)
    {
        float prefabHalfHeight = prefab.GetComponent<SpriteRenderer>().sprite.bounds.extents.y;

        return mainCamera.transform.position.y + mainCamera.orthographicSize + prefabHalfHeight;
    }
}