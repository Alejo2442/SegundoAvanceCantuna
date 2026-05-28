using UnityEngine;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// Muestra una pantalla roja semitransparente cuando el jugador recibe daño.
/// Agrega este script a un objeto en el Canvas con una Image de pantalla completa.
/// </summary>
public class DamageFlash : MonoBehaviour
{
    public static DamageFlash Instance { get; private set; }

    [SerializeField] private Image flashImage;
    [SerializeField] private float flashDuration = 0.35f;
    [SerializeField] private Color flashColor = new Color(1f, 0f, 0f, 0.45f);

    void Awake()
    {
        Instance = this;
        if (flashImage != null)
            flashImage.color = new Color(flashColor.r, flashColor.g, flashColor.b, 0f);
    }

    public void Flash()
    {
        if (flashImage == null) return;
        StopAllCoroutines();
        StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        // Aparece rojo de golpe
        flashImage.color = flashColor;

        // Desaparece gradualmente
        float elapsed = 0f;
        while (elapsed < flashDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(flashColor.a, 0f, elapsed / flashDuration);
            flashImage.color = new Color(flashColor.r, flashColor.g, flashColor.b, alpha);
            yield return null;
        }

        flashImage.color = new Color(flashColor.r, flashColor.g, flashColor.b, 0f);
    }
}
