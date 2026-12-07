// Propósito: fazer o combustível (G) descer e destruí-lo ao sair pela parte de baixo da tela.
// Consumido por: prefab FuelPickup e PlayerStamina, que lê o valor da cura.
// Camada: jogabilidade, itens coletáveis.


using UnityEngine;

public class FuelPickup : MonoBehaviour
{

    public int healPercent = 25;

    public float fallSpeed = 6f;

    private Rigidbody2D pickupRigidbody;
    private SpriteRenderer pickupSpriteRenderer;
    private Camera mainCamera;

    private void Awake()
    {
        pickupRigidbody = GetComponent<Rigidbody2D>();
        pickupSpriteRenderer = GetComponent<SpriteRenderer>();
        mainCamera = Camera.main;
    }
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        pickupRigidbody.linearVelocity = Vector2.down * fallSpeed;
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
        float pickupTopY = pickupSpriteRenderer.bounds.max.y;
        
        return pickupTopY < screenBottomY;
    }
}
