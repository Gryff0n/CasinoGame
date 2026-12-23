using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class button : MonoBehaviour
{
    public bool isPressed;
    public Sprite pressed_sprite;
    private SpriteRenderer buttonRenderer;
    // Start is called before the first frame update
    void Start()
    {
        buttonRenderer = gameObject.GetComponent<SpriteRenderer>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            isPressed = true;
            buttonRenderer.sprite = pressed_sprite;
        }
    }
}
