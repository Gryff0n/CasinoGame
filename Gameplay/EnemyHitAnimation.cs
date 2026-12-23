using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyHitAnimation : MonoBehaviour
{
    // References
    public Animator animator;
    private SpriteRenderer spriteRenderer;
    void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator.enabled = false;
        spriteRenderer.enabled = false;
    }

    public void Play()
    {
        StartCoroutine(OnAnimHit());
    }
    public IEnumerator OnAnimHit()
    {
        animator.enabled = true;
        spriteRenderer.enabled = true;
        yield return new WaitForSeconds(0.25f);
        animator.enabled = false;
        spriteRenderer.enabled = false;
    }
}
