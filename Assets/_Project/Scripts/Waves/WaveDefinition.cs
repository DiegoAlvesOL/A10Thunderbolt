// Propósito: descrever os dados de uma wave.
// Consumido por: WaveManager.
// Camada: gameplay, dados das waves.

using UnityEngine;
[System.Serializable]
public class WaveDefinition
{
    public float durationInSeconds;

    public int straightEnemyCount;
    public int zigzagEnemyCount;
    public float spawnIntervalInSeconds;
    public float enemySpeed;
    public float enemyFireIntervalInSeconds;
    public float[] fuelPickupHorizontalPositions;


}
