namespace DiabloDamageCalculator.Models;

/// <summary>
/// Resultado final de daño para una habilidad en una ventana de combate.
/// </summary>
public sealed class SkillDamageResult
{
    public required string SkillName { get; init; }
    public required SkillType SkillType { get; init; }
    public required decimal UsesInRotation { get; init; }
    public required decimal DamagePerUse { get; init; }
    public required decimal TotalDamageInWindow { get; init; }
}
