namespace XYZ;

public class Player
{
    public string Name;
    public Unit PlayerUnit;
    public Unit EnemyUnit;
    public Input Input;
    public ConsoleWrite Writer;
    public int firebollDamage = 100;

    public Player(string name, Unit playerUnit, Unit enemyUnit, Input input, ConsoleWrite writer)
    {
        Name = name;
        PlayerUnit = playerUnit;
        EnemyUnit = enemyUnit;
        Input =  input;
        Writer = writer;
        
        playerUnit.AbilityDescription.Add($"Ударить оружием (урон {playerUnit.Damage})");
        playerUnit.AbilityDescription.Add($"Щит следушия аттака не нанесет урона (может сумироватся)");
        playerUnit.AbilityDescription.Add($"Огненый шар (урон {firebollDamage})");

    }

    public void Turn()
    {
        Writer.WriteUnitHealth("Ваше здоровье: ", PlayerUnit);
        Writer.WriteUnitHealth("Ваше здоровье: ", EnemyUnit);
        
        Writer.WriteAllAbilies($"{Name}! Выбирите действие: " , PlayerUnit);
        
        switch (Input.GetPlayerCommand())
        {
            case 1:
                EnemyUnit.TakeDamage(PlayerUnit.Damage, PlayerUnit, true);
                break;
            case 2:
                PlayerUnit.ShieldCount += 1;
                break;
            case 3:
                EnemyUnit.TakeDamage(firebollDamage, PlayerUnit, true);
                break;
        }
    }

}