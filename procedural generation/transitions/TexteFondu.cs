using UnityEngine;
using TMPro;
using System.Collections;

public class TexteFondu : MonoBehaviour
{
    public TextMeshProUGUI monTexte;
    public float dureeFondu = 1f;
    public float dureeVisible = 2f;

    void Start()
    {
        StartCoroutine(FonduTexteRoutine());
    }

    IEnumerator FonduTexteRoutine()
    {
        // Apparition
        yield return StartCoroutine(Fondu(0f, 1f));

        // Pause visible
        yield return new WaitForSeconds(dureeVisible);

        // Disparition
        yield return StartCoroutine(Fondu(1f, 0f));
    }

    IEnumerator Fondu(float startAlpha, float endAlpha)
    {
        float t = 0f;
        Color couleur = monTexte.color;

        while (t < dureeFondu)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, endAlpha, t / dureeFondu);
            monTexte.color = new Color(couleur.r, couleur.g, couleur.b, alpha);
            yield return null;
        }

        // Fin propre
        monTexte.color = new Color(couleur.r, couleur.g, couleur.b, endAlpha);
    }
}
