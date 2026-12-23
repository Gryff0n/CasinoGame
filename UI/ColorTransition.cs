using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class ColorTransition : MonoBehaviour
{
    [SerializeField] private GameObject target;
    
    [SerializeField] private Color[] colors;
    [SerializeField] private float duration;

    private Volume volume;

    private Image image;
    private int currentColorIndex = 0;
    private float t = 0f;

    private void Start()
    {
        image = target.GetComponent<Image>();
        image.color = colors[currentColorIndex];
    }

    private void Update()
    {
        t += Time.deltaTime / duration;
        image.color = Color.Lerp(colors[currentColorIndex],colors[(currentColorIndex + 1) % colors.Length], t);

        if (t >= 1)
        {
            t = 0f;
            currentColorIndex = (currentColorIndex + 1) % colors.Length;
        }
    }
}
