using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class RangeAttack : MonoBehaviour
{
    // Bullet settings
    [Header("Bullets settings")] 
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float bulletSpeed;
    
    // Camera to calculate the position of the mouse
    private Camera cam;
    
    // Shooting cooldown variables
    private bool canShoot = true;
    [Header("Shooting Cooldown settings")]
    [SerializeField] private float cooldown;

    // Get the main Camera
    private void Awake()
    {
        cam = Camera.main;
    }

    // Check for the right click input and look if shooting cooldown is over
    private void Update()
    {
        if(Input.GetButton("Fire2") && canShoot)
        {
            StartCoroutine(ShootCooldown());
            Shoot();
        }
    }

    // Shooting function
    private void Shoot()
    {
        Vector3 mousePos = (Vector2)cam.ScreenToWorldPoint(Input.mousePosition);
        Vector3 lookDir = mousePos - transform.position;
        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.Euler(lookDir.x, lookDir.y, lookDir.z));
        bullet.GetComponent<Rigidbody2D>().AddForce(lookDir.normalized * bulletSpeed, ForceMode2D.Impulse);
    }

    // Cooldown 
    private IEnumerator ShootCooldown()
    {
        canShoot = false;
        yield return new WaitForSeconds(cooldown);
        canShoot = true;
    }
}