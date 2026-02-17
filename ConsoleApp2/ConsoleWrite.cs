using XYZ;

namespace XYZ;

public class ConsoleWrite
{
    static void WriteDamagesWithType(
        Program.AttackType attackType,
        string damagerName,
        string defenderName,
        List<float> damages)
    {
        foreach (var dmg in damages)
        {
            switch (attackType)
            {
                case Program.AttackType.Damage:
                    Program.DamageMessage(damagerName, dmg, defenderName);
                    break;
                case Program.AttackType.Heal:
                    Program.HealMessage(damagerName, dmg);
                    break;
                case Program.AttackType.Self:
                    Program.DamageMessage(damagerName, dmg, damagerName);
                    break;
            }
        }

        damages.Clear();
    }

    public void WriteDamageFromTo(Dictionary<Program.AttackType, List<float>> damages, string damagerName, string damageName, string defenderName)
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
