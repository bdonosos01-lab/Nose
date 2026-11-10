# Diablo Immortal Damage Calculator (.NET 10)

Aplicación de consola en C# para comparar daño total entre dos clases de **Diablo Immortal** en una rotación de combate de 12 segundos.

## ✨ Características

- Selección de dos clases diferentes con menú por flechas.
- Clases incluidas:
  - Necromancer
  - Wizard
  - Demon Hunter (extra)
- Cada clase incluye 4 habilidades orientadas a configuraciones de daño alto PvE.
- Cálculo detallado por habilidad:
  - Daño base por multiplicador
  - Bonus de Skill Damage
  - Promedio crítico esperado
  - Bonus de daño a élites
- Simulación de rotación completa con impacto de Attack Speed.
- Resultado final con:
  - Tabla por habilidad
  - Total de rotación y DPS
  - Clase ganadora + porcentaje de ventaja
- Consola con colores para lectura rápida.

---

## 📁 Estructura del repositorio

```text
.
├── DiabloImmortalDamageCalculator.sln
├── README.md
├── .gitignore
└── src/
    └── DiabloDamageCalculator/
        ├── DiabloDamageCalculator.csproj
        ├── Program.cs
        ├── Models/
        │   ├── DiabloClass.cs
        │   ├── PlayerStats.cs
        │   ├── RotationResult.cs
        │   ├── Skill.cs
        │   ├── SkillDamageResult.cs
        │   └── SkillType.cs
        ├── Services/
        │   ├── ClassRepository.cs
        │   └── DamageCalculator.cs
        └── UI/
            ├── ConsoleMenu.cs
            └── ResultRenderer.cs
```

---

## ▶️ Requisitos

- .NET SDK 10 (preview) o superior compatible.

## 🛠️ Compilar y ejecutar

Desde la raíz del proyecto:

```bash
dotnet build DiabloImmortalDamageCalculator.sln
dotnet run --project src/DiabloDamageCalculator
```

---

## 🚀 Modo "todo en uno" (un solo archivo)

Si prefieres **un único archivo** para llevarlo a tu PC y ejecutarlo, usa:

- `DiabloImmortalDamageCalculator_AllInOne.cs`

Ese archivo contiene **todo el programa completo** (modelos, cálculo, menús y renderizado) en una sola pieza.

Compilación/ejecución rápida:

```bash
# Opción 1: dentro de este repo
dotnet run --project src/DiabloDamageCalculator

# Opción 2: usando el archivo único (copiándolo a un proyecto consola vacío)
# 1) dotnet new console -n DiabloAIO
# 2) reemplaza Program.cs por DiabloImmortalDamageCalculator_AllInOne.cs
# 3) dotnet run
```

---

## 📊 Fórmulas usadas

1. **Daño base habilidad** = `Attack × (Multiplicador / 100)`
2. **Con bonus de skill** = `DañoBase × (1 + SkillDamageBonus)`
3. **Crítico promedio** = `Daño × (1 + (CritChance × CritDamage))`
4. **Daño a élites** = `Daño × (1 + DamageToElites)`
5. **Rotación** = suma de daño total por habilidad durante la ventana de combate (12s), ajustando usos por velocidad de ataque.

> Nota: valores de multiplicadores están hardcodeados para escenarios meta PvE y sirven como aproximación práctica para comparativa.

---

## 🧪 Ejemplo de salida (resumen)

```text
=== Wizard | Ventana: 12s ===
Habilidad                        Tipo         Usos      Daño/Uso     Daño Total
Arcane Wind                      Instantaneo    2        121,248       242,496
Disintegrate                     DoT            4        190,177       760,708
Meteor                           Instantaneo    1        239,128       239,128
Black Hole                       DoT            1        115,999       115,999
TOTAL ROTACIÓN: 1,358,331
DPS ESTIMADO:   113,194

Ganador: Wizard
Ventaja: 8.72% sobre Necromancer
```

---

## 🖼️ Capturas

Al ser una app de consola, la “captura” habitual sería la salida en terminal mostrando la tabla comparativa completa, la clase ganadora y la ventaja porcentual.

Si quieres, puedo añadir en una siguiente iteración una versión con interfaz gráfica (por ejemplo, Avalonia o WinForms) manteniendo el mismo motor de cálculo.
