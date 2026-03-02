namespace DiabloDamageCalculator.Models;

/// <summary>
/// Clase jugable de Diablo Immortal con su set de habilidades de rotación.
/// </summary>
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
