namespace DiabloDamageCalculator.Models;

/// <summary>
/// Estadísticas ofensivas del personaje.
/// Todos los porcentajes se almacenan en formato decimal (ej: 25% = 0.25).
/// </summary>
public sealed class PlayerStats
{
    public required decimal Attack { get; init; }
    public required decimal CritChance { get; init; }
    public required decimal CritDamage { get; init; }
    public required decimal SkillDamageBonus { get; init; }
    public required decimal AttackSpeed { get; init; }
    public required decimal DamageToElites { get; init; }
}
