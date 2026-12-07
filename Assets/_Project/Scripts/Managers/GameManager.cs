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

    public void RegisterDefeat()
    {
        if (CurrentState != GameState.Playing)
        {
            return;
        }
        
        CurrentState = GameState.Defeat;
        Time.timeScale = FrozenTimeScale;
        Debug.Log("Derrota:  a stamina chegou a zero.");
    }
}
