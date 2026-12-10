// Propósito: reagir aos cliques dos botões Play e Quit do menu principal.
// Consumido por: eventos OnClick do PlayButton e do QuitButton na cena MainMenu.
// Camada: interface.


using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    private const string GamePlaySceneName = "GamePlay";

    /// <summary>
    /// Carrega o jogo chamada pelo botão Play.
    /// </summary>
    public void PlayGame()
    {
        SceneManager.LoadScene(GamePlaySceneName);
    }


    /// <summary>
    /// Fecha o jogo
    /// </summary>
    public void QuitGame()
    {
        Debug.Log("Quit: O jogo seria fechado agora");
        Application.Quit();
    }
}
