using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Controla el timer de mejoras y define el pool de upgrades disponibles.
/// </summary>
public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance { get; private set; }

    [Header("Configuración")]
    [SerializeField] private float upgradeInterval = 30f;
    [SerializeField] private UpgradeUI upgradeUI;

    private float timer  = 0f;
    private bool  paused = false;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Update()
    {
        if (paused) return;

        timer += Time.deltaTime;
        if (timer >= upgradeInterval)
        {
            timer = 0f;
            TriggerUpgrade();
        }
    }

    void TriggerUpgrade()
    {
        if (upgradeUI == null)
        {
            Debug.LogWarning("UpgradeManager: upgradeUI no está asignado en el Inspector.");
            return;
        }

        List<UpgradeData> pool = GetAvailableUpgrades();
        if (pool.Count == 0) return;

        // Elegir 3 opciones distintas al azar
        List<UpgradeData> options  = new List<UpgradeData>();
        List<int>         used     = new List<int>();
        int count = Mathf.Min(3, pool.Count);

        while (options.Count < count)
        {
            int idx = Random.Range(0, pool.Count);
            if (!used.Contains(idx))
            {
                used.Add(idx);
                options.Add(pool[idx]);
            }
        }

        paused         = true;
        Time.timeScale = 0f;
        upgradeUI.Show(options);
    }

    public void OnUpgradeSelected(UpgradeData upgrade)
    {
        upgrade.Apply();
        paused         = false;
        Time.timeScale = 1f;
        upgradeUI.Hide();
    }

    List<UpgradeData> GetAvailableUpgrades()
    {
        WeaponStats s = WeaponStats.Instance;
        if (s == null) return new List<UpgradeData>();

        List<UpgradeData> pool = new List<UpgradeData>();

        // Apilables (siempre disponibles)
        pool.Add(new UpgradeData(
            "Más Daño",
            "Cada disparo inflige +1 de daño.",
            () => s.damageBonus += 1));

        pool.Add(new UpgradeData(
            "Velocidad",
            "El proyectil viaja más rápido.",
            () => s.speedBonus += 3f));

        pool.Add(new UpgradeData(
            "Más Alcance",
            "El ladrillo viaja más distancia antes de desaparecer.",
            () => s.rangeBonus += 250f));

        pool.Add(new UpgradeData(
            "Knockback",
            "Los enemigos salen disparados con más fuerza.",
            () => s.knockbackBonus += 5f));

        pool.Add(new UpgradeData(
            "Área de Explosión",
            "El radio de la onda expansiva aumenta.",
            () => s.splashBonus += 0.8f));

        // Multidisparo (apilable hasta 5 proyectiles)
        if (s.multishot < 5)
            pool.Add(new UpgradeData(
                "Multidisparo",
                $"Dispara un proyectil adicional en abanico. (Actual: {s.multishot})",
                () => s.multishot += 1));

        // Únicas (solo aparecen si no se tienen)
        if (!s.piercing)
            pool.Add(new UpgradeData(
                "Perforación",
                "El ladrillo atraviesa enemigos sin detenerse.",
                () => s.piercing = true));

        if (!s.splashDamage)
            pool.Add(new UpgradeData(
                "Daño en Área",
                "La onda expansiva también hace daño a los enemigos cercanos.",
                () => s.splashDamage = true));

        return pool;
    }
}

/// <summary>
/// Datos de una mejora: nombre, descripción y acción que la aplica.
/// </summary>
public class UpgradeData
{
    public string        Name;
    public string        Description;
    public System.Action Apply;

    public UpgradeData(string name, string description, System.Action apply)
    {
        Name        = name;
        Description = description;
        Apply       = apply;
    }
}
