// Propósito: reagir aos cliques dos botões Play Again e Menu das telas finais.
// Consumido por: eventos OnClick dos botões do VictoryPanel e do DefeatPanel, na cena Gameplay.
// Camada: interface.

using UnityEngine;
using UnityEngine.SceneManagement;

public class EndScreenController : MonoBehaviour
{
    
    private const string GameplaySceneName = "Gameplay";
    private const string MainMenuSceneName = "MainMenu";
    private const float NormalTimeScale = 1f;

    public void PlayAgain()
    {
        LoadSceneWithNormalTime(GameplaySceneName);
    }

    public void OpenMainMenu()
    {
        LoadSceneWithNormalTime(MainMenuSceneName);
    }

    private void LoadSceneWithNormalTime(string sceneName)
    {
        Time.timeScale = NormalTimeScale;
        SceneManager.LoadScene(sceneName);
    }
}
