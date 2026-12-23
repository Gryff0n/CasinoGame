using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FistAttack : MonoBehaviour
{
    // Variables

    public Transform attackPoint;
    public float attackRange;
    public LayerMask enemyLayers;
    public int damage = 1;
    private bool canAttack = true;

    // Punch cooldown 

    [SerializeField] private float punchCooldown = 0.5f;

    public Animator animator;
    void Start()
    {
        attackPoint = transform.GetChild(0).transform;
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // Check for left click input
        if (Input.GetButton("Fire1"))
        {
            // Check if player can attack
            if (canAttack)
            {
                // Plays the animation
                animator.SetBool("isPunching", true);
            }
        }

    }

    // Activated in the animation using an Animation Event.
    private void Attack()
    {
        animator.SetBool("isPunching", false);
        StartCoroutine(PunchCooldown());
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);
        foreach(Collider2D enemy in  hitEnemies)
        {
            Health health = enemy.GetComponent<Health>();
            health.Damage(damage, true);
            if (health.currentHealth < 1)
            {
                Destroy(enemy);
            }
        }
    }

    // Draws the sphere so we can see the range of the attack in editor mode
    void OnDrawGizmosSelected()
    {
        if(attackPoint == null)
        {
            return;
        }

        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }

    // Cooldown for the punch
    private IEnumerator PunchCooldown()
    {
        canAttack = false;
        yield return new WaitForSeconds(punchCooldown);
        canAttack = true;
    }
}