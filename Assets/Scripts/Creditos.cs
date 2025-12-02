using System.Collections;
using TMPro;
using UnityEngine;

public class Creditos : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text creditText; // Asignar en el Inspector (TextMeshPro - UI)

    [Header("Mensajes")]
    public string introMessage = "Sucumbiste ante la entidad... \n Tu conocimiento no era el suficiente, quiza en otra vida, quiza en otro mundo podrias haber detenido esta maldicion, la maldicion que tu mismo creaste";
    public string[] names = new string[] { "Angel Manuel Hernandez Fragoso", "Jaffet Uribe Ramires alias el soberbio" };
    public string finalMessage = "Fin";

    [Header("Tiempos (segundos)")]
    public float introDuration = 5f;
    public float nameDuration = 3f;
    public float finalDuration = 3f;
    public float fadeDuration = 0.6f;

    void Start()
    {
        if (creditText == null)
            creditText = GetComponent<TMP_Text>();

        if (creditText == null)
        {
            Debug.LogWarning("Creditos: no hay referencia a TMP_Text. Asigna `creditText` en el Inspector.");
            return;
        }

        // Empezar con texto transparente
        var c = creditText.color;
        creditText.color = new Color(c.r, c.g, c.b, 0f);

        StartCoroutine(PlayCredits());
    }

    IEnumerator PlayCredits()
    {
        // Mensaje inicial
        yield return ShowEntry(introMessage, introDuration);

        // Nombres (uno tras otro)
        foreach (var n in names)
        {
            yield return ShowEntry(n, nameDuration);
        }

        // Mensaje final
        yield return ShowEntry(finalMessage, finalDuration);
    }

    IEnumerator ShowEntry(string message, float displayTime)
    {
        creditText.text = message;
        yield return Fade(0f, 1f, fadeDuration);
        yield return new WaitForSeconds(displayTime);
        yield return Fade(1f, 0f, fadeDuration);
    }

    IEnumerator Fade(float from, float to, float duration)
    {
        float t = 0f;
        Color baseColor = creditText.color;
        while (t < duration)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(from, to, Mathf.Clamp01(t / duration));
            creditText.color = new Color(baseColor.r, baseColor.g, baseColor.b, a);
            yield return null;
        }

        creditText.color = new Color(baseColor.r, baseColor.g, baseColor.b, to);
    }
}
