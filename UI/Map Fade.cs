using UnityEngine;
using UnityEngine.UI;

public class MapFade : MonoBehaviour
{
    public bool isFullMap; // coche dans l'inspecteur
    private RawImage rawImage;
    private float targetAlpha;
    private float fadeSpeed = 2f;

    void Start()
    {
        rawImage = GetComponent<RawImage>();
        targetAlpha = rawImage.color.a;
    }

    void Update()
    {
        bool holding = Input.GetButton("Submit");
        if (isFullMap)
            targetAlpha = holding ? 1f : 0f;
        else
            targetAlpha = holding ? 0f : 1f;

        Color color = rawImage.color;
        color.a = Mathf.MoveTowards(color.a, targetAlpha, fadeSpeed * Time.unscaledDeltaTime);
        rawImage.color = color;
    }
}
