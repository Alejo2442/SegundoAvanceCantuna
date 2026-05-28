using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// Maneja la pantalla de selección de mejoras.
/// Asigna en el Inspector: panel, 3 botones, 3 textos de nombre y 3 de descripción.
/// </summary>
public class UpgradeUI : MonoBehaviour
{
    [Header("Panel principal (desactivado al inicio)")]
    [SerializeField] private GameObject panel;

    [Header("Tarjetas de mejora (deben ser exactamente 3)")]
    [SerializeField] private Button[]            upgradeButtons;
    [SerializeField] private TextMeshProUGUI[]   upgradeNameTexts;
    [SerializeField] private TextMeshProUGUI[]   upgradeDescTexts;

    void Start()
    {
        if (panel != null) panel.SetActive(false);
    }

    public void Show(List<UpgradeData> options)
    {
        panel.SetActive(true);

        for (int i = 0; i < upgradeButtons.Length; i++)
        {
            int index = i; // captura correcta del índice en el closure

            upgradeNameTexts[i].text = options[i].Name;
            upgradeDescTexts[i].text = options[i].Description;

            upgradeButtons[i].onClick.RemoveAllListeners();
            upgradeButtons[i].onClick.AddListener(() =>
            {
                UpgradeManager.Instance.OnUpgradeSelected(options[index]);
            });
        }
    }

    public void Hide()
    {
        panel.SetActive(false);
    }
}
