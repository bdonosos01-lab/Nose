using DiabloDamageCalculator.Models;

namespace DiabloDamageCalculator.Services;

/// <summary>
/// Repositorio con clases y habilidades (valores hardcodeados basados en configuraciones meta PvE).
/// </summary>
public static class ClassRepository
{
    public static IReadOnlyList<DiabloClass> GetAvailableClasses()
    {
        return
        [
            new DiabloClass("Necromancer",
            [
                new Skill("Soulfire + Ignite", 340m, SkillType.DoT, 1.0m, 0m),
                new Skill("Corpse Explosion", 525m, SkillType.Instantaneo, 1.2m, 3m),
                new Skill("Dark Curse", 410m, SkillType.DoT, 1.0m, 12m),
                new Skill("Command Skeletons (Focus Burst)", 465m, SkillType.Instantaneo, 0.8m, 8m)
            ]),
            new DiabloClass("Wizard",
            [
                new Skill("Arcane Wind", 360m, SkillType.Instantaneo, 1.0m, 6m),
                new Skill("Disintegrate", 640m, SkillType.DoT, 3.0m, 0m),
                new Skill("Meteor", 710m, SkillType.Instantaneo, 1.4m, 9m),
                new Skill("Black Hole", 390m, SkillType.DoT, 1.1m, 14m)
            ]),
            new DiabloClass("Demon Hunter",
            [
                new Skill("Multishot", 485m, SkillType.Instantaneo, 1.0m, 3m),
                new Skill("Vengeance", 420m, SkillType.DoT, 1.0m, 12m),
                new Skill("Impale", 505m, SkillType.Instantaneo, 0.9m, 6m),
                new Skill("Rain of Vengeance", 690m, SkillType.DoT, 1.1m, 11m)
            ])
        ];
    }
}
