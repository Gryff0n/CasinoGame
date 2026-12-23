using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnProjectileHit : MonoBehaviour
{
    // Variables 

    private Health enemyHealth;
    [Header("Particle to display on hit")]
    [SerializeField] private ParticleSystem particles;

    // Get Health component at start
    private void Start()
    {
        enemyHealth = GetComponent<Health>();
    }

    // On trigger of a projectile, damage the enemy hit and instantiate particles, then destroys the bullet 
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Projectile")
        {
            enemyHealth.Damage(1, false);
            InstantiateParticles(other.gameObject);
            Destroy(other.gameObject);
        }
    }

    // Function to instantiate the particles when enemy hit by a bullet, takes the bullet in reference to calculate the orientation of the particles
    private void InstantiateParticles(GameObject bullet)
    {
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogWarning("Projectile has no Rigidbody2D!");
            return;
        }

        // Direction inverse de la balle
        Vector2 direction = -rb.velocity.normalized;

        // Calcul de l’angle d’inclinaison dans le plan XY (par rapport à droite)
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // On applique l’angle sur X, en gardant les Y/Z du prefab
        Quaternion rotation = Quaternion.Euler(angle, -90f, -90f);

        Instantiate(particles, transform.position, rotation);
    }

}
