// Propósito: mover o tiro do inimigo para baixo e destruí-lo ao sair pela parte de baixo da tela.
// Consumido por: prefab EnemyBullet, instanciado pelo EnemyShooter.
// Camada: gameplay, combate.

using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class EnemyBullet : MonoBehaviour
{
    public float bulletSpeed = 12f;
    
    private Rigidbody2D bulletRigidbody;
    private SpriteRenderer bulletSpriteRenderer;
    private Camera mainCamera;

    private void Awake()
    {
        bulletRigidbody = GetComponent<Rigidbody2D>();
        bulletSpriteRenderer = GetComponent<SpriteRenderer>();
        mainCamera = Camera.main;
    }
    
    
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        bulletRigidbody.linearVelocity = Vector2.down * bulletSpeed;
    }

    
    
    // Update is called once per frame
    private void Update()
    {
        if (IsBelowBottomOfScreen())
        {
            Destroy(gameObject);
        } 
    }

    private bool IsBelowBottomOfScreen()
    {
        float screenBottomY = mainCamera.transform.position.y - mainCamera.orthographicSize;
        float bulletTopY = bulletSpriteRenderer.bounds.max.y;
        
        return bulletTopY < screenBottomY;
    }
}
