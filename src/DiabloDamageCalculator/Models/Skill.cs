namespace DiabloDamageCalculator.Models;

/// <summary>
/// Representa una habilidad con sus propiedades de daño.
/// </summary>
public sealed class Skill
{
    public Skill(string name, decimal damageMultiplierPercent, SkillType type, decimal castTimeSeconds, decimal cooldownSeconds)
    {
        Name = name;
        DamageMultiplierPercent = damageMultiplierPercent;
        Type = type;
        CastTimeSeconds = castTimeSeconds;
        CooldownSeconds = cooldownSeconds;
    }

    public string Name { get; }
    public decimal DamageMultiplierPercent { get; }
    public SkillType Type { get; }
    public decimal CastTimeSeconds { get; }
    public decimal CooldownSeconds { get; }
}
