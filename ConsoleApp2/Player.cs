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
        playerUnit.AbilityDescription.Add($"Ударить оружием (урон {playerUnit.Damage})");
        playerUnit.AbilityDescription.Add($"Ударить оружием (урон {playerUnit.Damage})");

    }

}