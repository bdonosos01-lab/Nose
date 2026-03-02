using DiabloDamageCalculator.Models;

namespace DiabloDamageCalculator.Services;

/// <summary>
/// Motor de cálculo para daño por habilidad y daño total de rotación.
/// </summary>
public static class DamageCalculator
{
    public static RotationResult CalculateRotation(DiabloClass selectedClass, PlayerStats stats, decimal combatWindowSeconds = 12m)
    {
        var results = new List<SkillDamageResult>();

        foreach (var skill in selectedClass.Skills)
        {
            var perUse = CalculateDamagePerUse(skill, stats);
            var uses = EstimateUses(skill, stats.AttackSpeed, combatWindowSeconds);

            results.Add(new SkillDamageResult
            {
                SkillName = skill.Name,
                SkillType = skill.Type,
                UsesInRotation = uses,
                DamagePerUse = perUse,
                TotalDamageInWindow = perUse * uses
            });
        }

        return new RotationResult
        {
            ClassName = selectedClass.Name,
            CombatWindowSeconds = combatWindowSeconds,
            SkillResults = results
        };
    }

    private static decimal CalculateDamagePerUse(Skill skill, PlayerStats stats)
    {
        // 1) Daño base de habilidad.
        var baseDamage = stats.Attack * (skill.DamageMultiplierPercent / 100m);

        // 2) Bonus de skill damage.
        var skillBonusDamage = baseDamage * (1m + stats.SkillDamageBonus);

        // 3) Crítico esperado promedio.
        var critAdjusted = skillBonusDamage * (1m + (stats.CritChance * stats.CritDamage));

        // 4) Bonus de daño a élites.
        var eliteAdjusted = critAdjusted * (1m + stats.DamageToElites);

        // 5) Ajuste ligero para DoT: suelen mantener uptime, pero pegan por ticks.
        return skill.Type == SkillType.DoT ? eliteAdjusted * 0.94m : eliteAdjusted;
    }

    private static decimal EstimateUses(Skill skill, decimal attackSpeedBonus, decimal combatWindowSeconds)
    {
        // Attack Speed acelera animaciones/canales. Reducción efectiva del tiempo de ejecución.
        var speedFactor = 1m + attackSpeedBonus;
        var effectiveCastTime = skill.CastTimeSeconds / speedFactor;

        if (skill.CooldownSeconds <= 0)
        {
            // Habilidades sin CD: cuántas veces caben en la ventana.
            return Math.Max(1m, Math.Floor(combatWindowSeconds / effectiveCastTime));
        }

        var effectiveCycle = Math.Max(effectiveCastTime, skill.CooldownSeconds / speedFactor);
        return Math.Max(1m, Math.Floor(combatWindowSeconds / effectiveCycle));
    }
}
