// Propósito: controlar a stamina do A-10 e aplicar o dano recebido por colisão.
// Consumido por: prefab Player (e, nos próximos cards, HUD, pickup e GameManager).
// Camada: jogabilidade, jogador.

using System;
using UnityEngine;

public class PlayerStamina : MonoBehaviour
{
    
    private const int MinimumStamina = 0;
    private const int MaximumStamina = 100;

    public int enemyBulletDamagePercent = 25;
    public int enemyContactDamagePercent = 100;
    
    public int CurrentStamina { get; private set; }

    private void Awake()
    {
        CurrentStamina = MaximumStamina;
        
    }

    private void OnTriggerEnter2D(Collider2D otherCollider)
    {
        if (otherCollider.CompareTag("EnemyBullet"))
        {
            TakeDamage(enemyBulletDamagePercent);
            Destroy(otherCollider.gameObject);
        }
        else if (otherCollider.CompareTag("Enemy"))
        {
            TakeDamage(enemyContactDamagePercent);
        }
    }

    /// <summary>
    /// Classe que retira a estamina do jogador
    /// </summary>
    /// <param name="damageAmount"></param>
    public void TakeDamage(int damageAmount)
    {
        SetStamina(CurrentStamina - damageAmount);
    }

    public void Heal(int healAmount)
    {
        SetStamina(CurrentStamina + healAmount);
    }

    private void SetStamina(int newStamina)
    {
        int limitedStamina = Mathf.Clamp(newStamina, MinimumStamina, MaximumStamina);
        if (limitedStamina == CurrentStamina)
        {
            return;
        }

        CurrentStamina = limitedStamina;
        Debug.Log($"Stamina do Jogador: {CurrentStamina}");
        
    }
        
}
