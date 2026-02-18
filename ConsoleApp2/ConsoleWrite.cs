using XYZ;

namespace XYZ;

public class ConsoleWrite
{
    
    public static void DamageMessage(string damagerName, float dmg, string defenderName)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"{damagerName} наносит {defenderName} урон: {dmg}");
        Console.ResetColor();
    }

    public static void HealMessage(string damagerName, float dmg)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"{damagerName} восстановил здоровье: {dmg}");
        Console.ResetColor();
    }
    public static void WriteDamagesWithType(
        AttackType attackType,
        string damagerName,
        string defenderName,
        List<float> damages)
    {
        foreach (var dmg in damages)
        {
            switch (attackType)
            {
                case AttackType.Damage:
                    DamageMessage(damagerName, dmg, defenderName);
                    break;
                case AttackType.Heal:
                    HealMessage(damagerName, dmg);
                    break;
                case AttackType.Self:
                    DamageMessage(damagerName, dmg, damagerName);
                    break;
            }
        }

        damages.Clear();
    }

    public void WriteDamageFromTo(Dictionary<AttackType, List<float>> damages, string damagerName, string damageName, string defenderName)
    {
        foreach (var dmg in damages)
        {
            WriteDamagesWithType(dmg.Key, damagerName, defenderName, dmg.Value);
        }
    }

    public void WriteUnitHealth(string owner, Unit unit)
    {
        Console.WriteLine($"{owner}: {unit.currentHealth}");
    }

    public void WriteAllAbilies(string mesage, Unit unit)
    {
        Console.WriteLine($"{mesage}");
        for (int q = 0; q < unit.GetAbilityCount(); q++)
        {
            Console.WriteLine($"{q+1}. {unit.GetAbilityDescription(q)}");
        }
        Console.WriteLine();
    }
    
    
}
