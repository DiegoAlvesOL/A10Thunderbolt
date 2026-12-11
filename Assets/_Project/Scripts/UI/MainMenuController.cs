// Propósito: reagir aos cliques dos botões Play e Quit do menu principal.
// Consumido por: eventos OnClick do PlayButton e do QuitButton na cena MainMenu.
// Camada: interface.


using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    private const string GamePlaySceneName = "GamePlay";
    
    [SerializeField] private GameObject howToPlayPanel;
    
    public void PlayGame()
    {
        SceneManager.LoadScene(GamePlaySceneName);
    }
    
    public void OpenHowToPlay()
    {
        howToPlayPanel.SetActive(true);
    }

    /// <summary>
    /// Esconde o painel de instrução. Chamado pelo botão Back.
    /// </summary>
    public void CloseHowToPlay()
    {
        howToPlayPanel.SetActive(false);
    }
    
    
    public void QuitGame()
    {
        Debug.Log("Quit: O jogo seria fechado agora");
        Application.Quit();
    }
}
