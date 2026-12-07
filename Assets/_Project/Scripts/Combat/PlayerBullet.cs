// Propósito: mover o tiro do jogador para cima e destruí-lo ao sair pelo topo da tela.
// Consumido por: prefab PlayerBullet, instanciado pelo PlayerShooter (F04-C02).
// Camada: jogabilidade, combate.

using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerBullet : MonoBehaviour
{

    public float bulletSpeed = 20f;
    public int damageAmount = 1;
    
    private Rigidbody2D bulletRigidbody;
    private SpriteRenderer bulletSpriteRenderer;
    private Camera mainCamera;

    private void OnTriggerEnter2D(Collider2D otherCollider)
    {
        if (!otherCollider.CompareTag("Enemy"))
        {
            return;
        }

        EnemyHealth enemyHealth = otherCollider.GetComponent<EnemyHealth>();
        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damageAmount);
        }
        
        Destroy(gameObject);
    }
    


    private void Awake()
    {
        bulletRigidbody = GetComponent<Rigidbody2D>();
        bulletSpriteRenderer = GetComponent<SpriteRenderer>();
        mainCamera = Camera.main;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        bulletRigidbody.linearVelocity = Vector2.up * bulletSpeed;
    }
    
    

    // Update is called once per frame
    private void Update()
    {
        if (IsAboveTopOfScreen())
        {
            Destroy(gameObject);
        }
    }

    private bool IsAboveTopOfScreen()
    {
        float screenTopY = mainCamera.transform.position.y + mainCamera.orthographicSize;
        float bulletBottomY = bulletSpriteRenderer.bounds.min.y;

        return bulletBottomY > screenTopY;
    }
    
    
}
