namespace XYZ;

public class Enemy
{
    public Unit PlayerUnit;
    public Unit EnemyUnit;
    public Input Input;
    public int AbilityCount;
    public int SecondAbilityModifitier;
    public int ThirdAbilityModifitier;

    public Enemy(Unit playerUnit, Unit enemyUnit, Input input)
    {
        PlayerUnit = playerUnit;
        EnemyUnit = enemyUnit;
        Input = input;
        AbilityCount = 3;
        SecondAbilityModifitier = 3;
        ThirdAbilityModifitier = 100;
    }

    // public void Turn()
    // {
    //     switch (Input.)
    //     {
    //         
    //     }
    // }

}