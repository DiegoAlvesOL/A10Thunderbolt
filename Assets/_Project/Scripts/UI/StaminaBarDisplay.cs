// Propósito: mostrar na tela a stamina atual do jogador, em barra e em porcentagem.
// Consumido por: HudCanvas na cena Gameplay.
// Camada: interface.

using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class StaminaBarDisplay : MonoBehaviour
{
    
    public PlayerStamina playerStamina;
    
    public Image barFillImage;

    public TMP_Text percentText;

    private void Update()
    {
        int currentStamina = playerStamina.CurrentStamina;

        barFillImage.fillAmount = (float)currentStamina / PlayerStamina.MaximumStamina;
        percentText.text = $"{currentStamina}";

    }
    
}
