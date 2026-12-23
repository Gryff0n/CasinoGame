using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    public int maxHealth = 3;
    public int currentHealth;
    
    // Unity Events for enemies when hit by melee or ranged attacks
    
    public UnityEvent OnEnemyMeleeHit;
    public UnityEvent OnEnemyRangeHit;

    // Unity Events for player when hit by melee or ranged attacks

    public UnityEvent OnPlayerMeleeHit;
    public UnityEvent OnPlayerRangeHit;

    // Set the current health to the max health at start of the game
    private void Start()
    {
        currentHealth = maxHealth;
    }

    // Public function used to damage enemies and player
    public void Damage(int damage, bool isMelee)
    {
        currentHealth -= damage;
        
        // Destroy the Game Object if he is dead
        if (currentHealth < 1)
        {
            Destroy(gameObject);
        }

        // invoke Events depending on the hit type.
        // Useful to manage if target should or should not receive knockback and more

        if(gameObject.tag == "Player")
        {
            if (isMelee)
            { 
                OnPlayerMeleeHit.Invoke();
            }
            else
            {
                OnPlayerRangeHit.Invoke();
            }
        }
        else
        {
            if (isMelee)
            {
                OnEnemyMeleeHit.Invoke();
            }
            else
            {
                OnEnemyRangeHit.Invoke();
            }
        }
    }

    // Public variable to heal the enemies and player
    public void Heal(int heal)
    {
        currentHealth += heal;
        if (currentHealth > maxHealth) 
        {
            currentHealth = maxHealth;
        }
    }
}
