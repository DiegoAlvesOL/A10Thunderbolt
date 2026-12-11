// Propósito: guardar o estado da partida, contar os discos destruídos e mostrar a tela final.
// Consumido por: PlayerStamina, WaveManager e o GameObject GameManager, na cena Gameplay.
// Camada: regras do jogo.

using TMPro;
using UnityEngine;

/// <summary>
/// Situações possíveis de uma partida.
/// </summary>
public enum GameState
{
    Playing,
    Victory,
    Defeat
}

/// <summary>
/// Controla o estado da partida.
/// </summary>
public class GameManager : MonoBehaviour
{
    private const float NormalTimeScale = 1f;
    private const float FrozenTimeScale = 0f;

    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject defeatPanel;
    [SerializeField] private TMP_Text victoryCountText;
    [SerializeField] private TMP_Text defeatCountText;

    private int destroyedEnemyCount;

    /// <summary>
    /// Estado atual da partida.
    /// </summary>
    public GameState CurrentState { get; private set; }

    private void Awake()
    {
        Time.timeScale = NormalTimeScale;
        CurrentState = GameState.Playing;
        destroyedEnemyCount = 0;
    }

    /// <summary>
    /// Soma um disco destruído, apenas enquanto a partida está em andamento.
    /// </summary>
    public void RegisterEnemyDestroyed()
    {
        if (CurrentState != GameState.Playing)
        {
            return;
        }

        destroyedEnemyCount = destroyedEnemyCount + 1;
    }

    /// <summary>
    /// Encerra a partida com derrota.
    /// </summary>
    public void RegisterDefeat()
    {
        if (CurrentState != GameState.Playing)
        {
            return;
        }

        FinishGame(GameState.Defeat);
        ShowEndScreen(defeatPanel, defeatCountText);
        Debug.Log("Derrota: a stamina chegou a zero.");
    }

    /// <summary>
    /// Encerra a partida com vitória quando as waves acabaram e não há discos vivos.
    /// </summary>
    /// <param name="areAllWavesFinished">Indica se a última wave terminou.</param>
    /// <param name="aliveEnemyCount">Quantidade de discos ainda vivos.</param>
    public void CheckVictory(bool areAllWavesFinished, int aliveEnemyCount)
    {
        if (CurrentState != GameState.Playing)
        {
            return;
        }

        if (!areAllWavesFinished || aliveEnemyCount > 0)
        {
            return;
        }

        FinishGame(GameState.Victory);
        ShowEndScreen(victoryPanel, victoryCountText);
        Debug.Log("Vitória: todos os discos foram destruídos");
    }

    private void FinishGame(GameState finalState)
    {
        CurrentState = finalState;
        Time.timeScale = FrozenTimeScale;
    }

    private void ShowEndScreen(GameObject endPanel, TMP_Text countText)
    {
        countText.text = $"DISCS DESTROYED {destroyedEnemyCount}";
        endPanel.SetActive(true);
    }
}