using DiabloDamageCalculator.Models;

namespace DiabloDamageCalculator.UI;

/// <summary>
/// Renderizado de resultados en formato tabla con colores.
/// </summary>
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
