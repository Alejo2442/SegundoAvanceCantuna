using UnityEngine;

/// <summary>
/// Guarda las BONIFICACIONES acumuladas por upgrades.
/// El ladrillo mantiene sus stats base del prefab y suma estos bonos encima.
/// </summary>
public class WeaponStats : MonoBehaviour
{
    public static WeaponStats Instance { get; private set; }

    [Header("Bonificaciones acumuladas (arrancan en 0)")]
    public int   damageBonus    = 0;
    public float speedBonus     = 0f;
    public float rangeBonus     = 0f;
    public float knockbackBonus = 0f;
    public float splashBonus    = 0f;

    [Header("Mejoras especiales")]
    public int  multishot   = 1;
    public bool piercing    = false;
    public bool splashDamage = false;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }
}
