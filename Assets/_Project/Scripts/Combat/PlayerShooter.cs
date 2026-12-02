// Propósito: disparar tiros automaticamente, em intervalos regulares, a partir dos pontos de disparo nas asas.
// Consumido por: prefab Player, na cena Gameplay.
// Camada: jogabilidade, combate.



using UnityEngine;

public class PlayerShooter : MonoBehaviour
{

    public GameObject bulletPrefab;
    public Transform[] firePoints;
    public float fireInterval = 0.3f;
    private float fireTimer;

    private void Update()
    {
        fireTimer = fireTimer + Time.deltaTime;
        if (fireTimer >= fireInterval)
        {
            fireTimer = 0;
            FireFromAllPoints();
        }

    }

    private void FireFromAllPoints()
    {
        foreach (Transform firePoint in firePoints)
        {
            Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        }
    }
}
