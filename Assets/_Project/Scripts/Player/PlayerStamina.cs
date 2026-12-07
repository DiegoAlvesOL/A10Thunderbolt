// Propósito: controlar a stamina do A-10 e aplicar o dano recebido por colisão.
// Consumido por: prefab Player e StaminaBarDisplay (e, nos próximos cards, pickup e GameManager).
// Camada: jogabilidade, jogador.

using UnityEngine;

/// <summary>
/// Guarda a stamina do jogador e reage a tiros e discos inimigos.
/// </summary>
public class PlayerStamina : MonoBehaviour
{
    private const int MinimumStamina = 0;
    private const int TestHealAmount = 25;

    public const int MaximumStamina = 100;
    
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
    /// Retira stamina do jogador.
    /// </summary>
    /// <param name="damageAmount">Quantidade a retirar.</param>
    public void TakeDamage(int damageAmount)
    {
        SetStamina(CurrentStamina - damageAmount);
    }

    /// <summary>
    /// Devolve stamina ao jogador.
    /// </summary>
    /// <param name="healAmount">Quantidade a devolver.</param>
    public void Heal(int healAmount)
    {
        SetStamina(CurrentStamina + healAmount);
    }

    [ContextMenu("Testar dano")]
    private void TestDamage()
    {
        TakeDamage(enemyBulletDamagePercent);
    }

    [ContextMenu("Testar cura")]
    private void TestHeal()
    {
        Heal(TestHealAmount);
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