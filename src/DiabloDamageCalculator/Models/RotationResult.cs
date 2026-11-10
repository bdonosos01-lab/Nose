namespace DiabloDamageCalculator.Models;

/// <summary>
/// Resultado agregado de una rotación completa.
/// </summary>
public sealed class RotationResult
{
    public required string ClassName { get; init; }
    public required decimal CombatWindowSeconds { get; init; }
    public required IReadOnlyList<SkillDamageResult> SkillResults { get; init; }

    public decimal TotalDamage => SkillResults.Sum(s => s.TotalDamageInWindow);
    public decimal Dps => CombatWindowSeconds > 0 ? TotalDamage / CombatWindowSeconds : 0;
}
