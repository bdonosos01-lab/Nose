using DiabloDamageCalculator.Models;
using DiabloDamageCalculator.Services;
using DiabloDamageCalculator.UI;

namespace DiabloDamageCalculator;

public static class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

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

        Console.WriteLine("\nGracias por usar Diablo Immortal Damage Calculator.");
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
