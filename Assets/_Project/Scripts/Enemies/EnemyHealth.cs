// Propósito: controlar a vida do disco inimigo, destruí-lo quando a vida chega a zero e avisar o WaveManager.
// Consumido por: PlayerBullet, WaveManager e os prefabs EnemyDisc e EnemyDiscZigzag.
// Camada: gameplay, inimigos.

using UnityEngine;

/// <summary>
/// Guarda a vida do disco inimigo.
/// </summary>
public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 1;

    /// <summary>
    /// Quem criou o disco e conta os vivos. Preenchido pelo WaveManager no nascimento.
    /// </summary>
    [HideInInspector]
    public WaveManager waveManager;

    private int currentHealth;
    private bool isAlreadyDestroyed;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    /// <summary>
    /// Remove vida do disco e o destrói quando a vida chega a zero.
    /// </summary>
    /// <param name="damageAmount">Quantidade de vida a remover.</param>
    public void TakeDamage(int damageAmount)
    {
        if (isAlreadyDestroyed)
        {
            return;
        }

        currentHealth = currentHealth - damageAmount;
        Debug.Log($"{gameObject.name} took {damageAmount} damage Current health {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isAlreadyDestroyed = true;
        Debug.Log($"{gameObject.name} was destroyed");

        if (waveManager != null)
        {
            waveManager.RegisterEnemyDestroyed();
        }

        Destroy(gameObject);
    }

    [ContextMenu("Test: Take 1 Damage")]
    private void TakeOneDamageForTest()
    {
        TakeDamage(1);
    }
}