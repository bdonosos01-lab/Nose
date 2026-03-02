using System.Text;

namespace DiabloImmortalDamageCalculatorAllInOne;

public static class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var classes = ClassRepository.GetAvailableClasses();

        do
        {
            var class1 = ConsoleMenu.SelectClass("Selecciona la Clase 1", classes);
            var class2 = ConsoleMenu.SelectClass("Selecciona la Clase 2 (diferente)", classes, class1);

            var stats1 = AskStats(class1.Name);
            var stats2 = AskStats(class2.Name);

            const decimal combatWindow = 12m;
            var result1 = DamageCalculator.CalculateRotation(class1, stats1, combatWindow);
            var result2 = DamageCalculator.CalculateRotation(class2, stats2, combatWindow);

            Console.Clear();
            ResultRenderer.ShowRotation(result1);
            ResultRenderer.ShowRotation(result2);
            ResultRenderer.ShowWinner(result1, result2);
        }
        while (ConsoleMenu.AskToRepeat());

        Console.WriteLine("\nGracias por usar Diablo Immortal Damage Calculator (All-In-One).");
    }

    private static PlayerStats AskStats(string className)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"Introduce estadísticas para {className}");
        Console.ResetColor();

        return new PlayerStats
        {
            Attack = ConsoleMenu.AskDecimal("Attack (daño base)"),
            CritChance = ConsoleMenu.AskPercentage("Critical Hit Chance (%)"),
            CritDamage = ConsoleMenu.AskPercentage("Critical Hit Damage (%)"),
            SkillDamageBonus = ConsoleMenu.AskPercentage("Skill Damage Bonus (%)"),
            AttackSpeed = ConsoleMenu.AskPercentage("Attack Speed (%)"),
            DamageToElites = ConsoleMenu.AskPercentage("Damage to Elites (%) [Enter para 0]", allowEmpty: true)
        };
    }
}

public enum SkillType
{
    Instantaneo,
    DoT
}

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

public sealed class DiabloClass
{
    public DiabloClass(string name, IReadOnlyList<Skill> skills)
    {
        Name = name;
        Skills = skills;
    }

    public string Name { get; }
    public IReadOnlyList<Skill> Skills { get; }
}

public sealed class PlayerStats
{
    public required decimal Attack { get; init; }
    public required decimal CritChance { get; init; }
    public required decimal CritDamage { get; init; }
    public required decimal SkillDamageBonus { get; init; }
    public required decimal AttackSpeed { get; init; }
    public required decimal DamageToElites { get; init; }
}

public sealed class SkillDamageResult
{
    public required string SkillName { get; init; }
    public required SkillType SkillType { get; init; }
    public required decimal UsesInRotation { get; init; }
    public required decimal DamagePerUse { get; init; }
    public required decimal TotalDamageInWindow { get; init; }
}

public sealed class RotationResult
{
    public required string ClassName { get; init; }
    public required decimal CombatWindowSeconds { get; init; }
    public required IReadOnlyList<SkillDamageResult> SkillResults { get; init; }

    public decimal TotalDamage => SkillResults.Sum(s => s.TotalDamageInWindow);
    public decimal Dps => CombatWindowSeconds > 0 ? TotalDamage / CombatWindowSeconds : 0;
}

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
        var baseDamage = stats.Attack * (skill.DamageMultiplierPercent / 100m);
        var skillBonusDamage = baseDamage * (1m + stats.SkillDamageBonus);
        var critAdjusted = skillBonusDamage * (1m + (stats.CritChance * stats.CritDamage));
        var eliteAdjusted = critAdjusted * (1m + stats.DamageToElites);

        return skill.Type == SkillType.DoT ? eliteAdjusted * 0.94m : eliteAdjusted;
    }

    private static decimal EstimateUses(Skill skill, decimal attackSpeedBonus, decimal combatWindowSeconds)
    {
        var speedFactor = 1m + attackSpeedBonus;
        var effectiveCastTime = skill.CastTimeSeconds / speedFactor;

        if (skill.CooldownSeconds <= 0)
        {
            return Math.Max(1m, Math.Floor(combatWindowSeconds / effectiveCastTime));
        }

        var effectiveCycle = Math.Max(effectiveCastTime, skill.CooldownSeconds / speedFactor);
        return Math.Max(1m, Math.Floor(combatWindowSeconds / effectiveCycle));
    }
}

public static class ConsoleMenu
{
    public static DiabloClass SelectClass(string title, IReadOnlyList<DiabloClass> classes, DiabloClass? forbiddenClass = null)
    {
        var filtered = forbiddenClass is null ? classes.ToList() : classes.Where(c => c.Name != forbiddenClass.Name).ToList();
        var selectedIndex = 0;

        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(title);
            Console.ResetColor();
            Console.WriteLine("Usa ↑/↓ para navegar y Enter para elegir.\n");

            for (var i = 0; i < filtered.Count; i++)
            {
                var item = filtered[i];
                var prefix = i == selectedIndex ? ">" : " ";

                if (i == selectedIndex)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                }

                Console.WriteLine($"{prefix} {item.Name}");
                Console.ResetColor();
            }

            var key = Console.ReadKey(intercept: true).Key;
            switch (key)
            {
                case ConsoleKey.UpArrow:
                    selectedIndex = selectedIndex == 0 ? filtered.Count - 1 : selectedIndex - 1;
                    break;
                case ConsoleKey.DownArrow:
                    selectedIndex = selectedIndex == filtered.Count - 1 ? 0 : selectedIndex + 1;
                    break;
                case ConsoleKey.Enter:
                    return filtered[selectedIndex];
            }
        }
    }

    public static bool AskToRepeat()
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("¿Quieres realizar otro cálculo? (S/N): ");
        Console.ResetColor();
        var answer = Console.ReadLine()?.Trim().ToUpperInvariant();
        return answer == "S" || answer == "SI";
    }

    public static decimal AskPercentage(string prompt, bool allowEmpty = false)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            var raw = Console.ReadLine()?.Trim();

            if (allowEmpty && string.IsNullOrWhiteSpace(raw))
            {
                return 0m;
            }

            if (decimal.TryParse(raw, out var value) && value >= 0)
            {
                return value / 100m;
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Entrada inválida. Introduce un número positivo (ej: 25 o 25.5).");
            Console.ResetColor();
        }
    }

    public static decimal AskDecimal(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            var raw = Console.ReadLine()?.Trim();

            if (decimal.TryParse(raw, out var value) && value > 0)
            {
                return value;
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Entrada inválida. Introduce un número mayor que cero.");
            Console.ResetColor();
        }
    }
}

public static class ResultRenderer
{
    public static void ShowRotation(RotationResult result)
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine($"\n=== {result.ClassName} | Ventana: {result.CombatWindowSeconds}s ===");
        Console.ResetColor();

        Console.WriteLine("--------------------------------------------------------------------------------");
        Console.WriteLine($"{"Habilidad",-32} {"Tipo",-12} {"Usos",6} {"Daño/Uso",14} {"Daño Total",14}");
        Console.WriteLine("--------------------------------------------------------------------------------");

        foreach (var skill in result.SkillResults)
        {
            Console.WriteLine($"{skill.SkillName,-32} {skill.SkillType,-12} {skill.UsesInRotation,6:F0} {skill.DamagePerUse,14:N0} {skill.TotalDamageInWindow,14:N0}");
        }

        Console.WriteLine("--------------------------------------------------------------------------------");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"TOTAL ROTACIÓN: {result.TotalDamage:N0}");
        Console.WriteLine($"DPS ESTIMADO:   {result.Dps:N0}");
        Console.ResetColor();
    }

    public static void ShowWinner(RotationResult first, RotationResult second)
    {
        Console.WriteLine("\n==================== COMPARATIVA FINAL ====================");

        var winner = first.TotalDamage >= second.TotalDamage ? first : second;
        var loser = ReferenceEquals(winner, first) ? second : first;

        var advantage = loser.TotalDamage > 0
            ? ((winner.TotalDamage - loser.TotalDamage) / loser.TotalDamage) * 100m
            : 0m;

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Ganador: {winner.ClassName}");
        Console.WriteLine($"Ventaja: {advantage:N2}% sobre {loser.ClassName}");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.WriteLine($"Perdedor: {loser.ClassName}");
        Console.ResetColor();
    }
}
