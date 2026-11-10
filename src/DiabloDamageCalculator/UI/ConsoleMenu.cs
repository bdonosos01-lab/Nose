using DiabloDamageCalculator.Models;

namespace DiabloDamageCalculator.UI;

/// <summary>
/// Menú interactivo con navegación por flechas.
/// </summary>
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
