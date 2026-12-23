using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class OnHitEvent : MonoBehaviour
{
    // Variables 

    [SerializeField]
    private float knockbackStrength = 16, knockbackDelay = 0.15f;
    public UnityEvent OnBegin, OnDone;

    // White highlight, take for reference a game object of the enemy fully white
    public void WhiteHighlight(GameObject target)
    {
        target.SetActive(true);
        StartCoroutine(_WhiteHighlight(target));
    }

    private IEnumerator _WhiteHighlight(GameObject reference)
    {
        yield return new WaitForSeconds(0.03f);
        reference.SetActive(false);
    }

    // Knockback feedback
    public void Knockback(GameObject target)
    {
        OnBegin?.Invoke();
        Rigidbody2D rb2d = target.GetComponent<Rigidbody2D>();
        Vector2 direction = (target.transform.position - FindObjectOfType<PlayerController>().transform.position).normalized;
        rb2d.AddForce(direction * knockbackStrength, ForceMode2D.Impulse);
        StartCoroutine(Reset(rb2d));
    }

    private IEnumerator Reset(Rigidbody2D rb)
    {
        yield return new WaitForSeconds(knockbackDelay);
        rb.velocity = Vector3.zero;
        OnDone?.Invoke();
    }
}