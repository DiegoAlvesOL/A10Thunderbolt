// Propósito: guardar o estado da partida e encerrar o jogo na derrota.
// Consumido por: PlayerStamina e o GameObject GameManager, na cena Gameplay.
// Camada: regras do jogo.

using UnityEngine;

public enum GameState
{
    Playing,
    Victory,
    Defeat
}


/// <summary>
/// Função para controlar o estado da partida
/// </summary>
public class GameManager : MonoBehaviour
{

    private const float NormalTimeScale = 1f;
    private const float FrozenTimeScale = 0f;
    
    public GameState CurrentState { get; private set; }

    private void Awake()
    {
        Time.timeScale = NormalTimeScale;
        CurrentState = GameState.Playing;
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
        Debug.Log("Derrota:  a stamina chegou a zero.");
    }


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
        Debug.Log("Vitória: todos os discos foram destruídos");
    }

    private void FinishGame(GameState finalState)
    {
        CurrentState = finalState;
        Time.timeScale = FrozenTimeScale;
    }
}
