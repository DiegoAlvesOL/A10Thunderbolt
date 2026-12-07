// Propósito: controla a vida do disco inimigo e o destrói quando a vida chega a zero.
// Consumido por: PlayerBullet (chama TakeDamage na colisão, a partir do F05-C05) e pelo prefab EnemyDisc.
// Camada: gameplay, inimigos.

using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 1;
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
        Destroy(gameObject);
    }
    
    [ContextMenu("Test: Take 1 Damage")]
    private void TakeOneDamageForTest()
    {
        TakeDamage(1);
    }
    
}
