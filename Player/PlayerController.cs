using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using MilkShake;

public class PlayerController : MonoBehaviour
{

    // base variables
    [Header("Basic variables")]
    public float speed = 5f; // Vitesse de déplacement du joueur
    private Rigidbody2D rb; // rigidbody
    private bool isInvulnerable = false;
    [HideInInspector] public Health health;

    // UI

    public Image[] healthImages;

    // Camera shake
    [Header("Camera shaker parameters")]
    public Shaker cameraShaker;
    public ShakePreset playerDamage;
    public ShakePreset playerShoot;
    public ShakePreset playerSpecial;

    // Audio
    [Header("AudioSource")]
    public AudioSource audioSource;

    void Start()
    {
        // initialisation des variables et des fonctions
        health = GetComponent<Health>();
        isInvulnerable = false;
        health.currentHealth = health.maxHealth; 
        UpdateUI(); 
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        // Déplacements
        Move();
    }

    void Move()
    {
        float moveInputY = Input.GetAxisRaw("Vertical");
        float moveInputX = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(moveInputX * speed, moveInputY * speed);
        if (moveInputX < 0)
        {
            transform.rotation = Quaternion.Euler(0, 180, 0);
        }
        else if (moveInputX > 0)
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }


    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "Walker")
        {
            TakeDamage(1, true);
        }
    }

    public void TakeDamage(int damageAmount, bool isMelee)
    {
        if(isInvulnerable)
        {
            return;
        }
        else
        {
            StartCoroutine(InvulnerablePeriod());
            health.Damage(damageAmount, isMelee);
            UpdateUI();
            cameraShaker.Shake(playerDamage);
        }
        
    }

    void UpdateUI()
    {
        for (int i = 0; i < healthImages.Length; i++)
        {
            if (i < health.currentHealth)
            {
                healthImages[i].enabled = true;
            }
            else
            {
                healthImages[i].enabled = false;
            }
        }
    }
    IEnumerator InvulnerablePeriod()
    {
        isInvulnerable = true;
        yield return new WaitForSeconds(1.5f);
        isInvulnerable = false;
    }
}