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

    public void Turn()
    {
        switch (Input.GetAICommand(AbilityCount))
        {
            case 1:
                PlayerUnit.TakeDamage(EnemyUnit.Damage, EnemyUnit, true);
                break;
            case 2:
                int modifiedDamage = EnemyUnit.Damage * SecondAbilityModifitier;
                EnemyUnit.TakeDamage(EnemyUnit.Damage, EnemyUnit);
                PlayerUnit.TakeDamage(modifiedDamage, PlayerUnit);
                break;
            case 3:
                if (EnemyUnit.LastDamageFromWerapond)
                {
                    EnemyUnit.TakeDamage(ThirdAbilityModifitier, EnemyUnit);
                }
                else
                {
                    EnemyUnit.TakeDamage(-ThirdAbilityModifitier, EnemyUnit);
                }
                break;
        }
    }

}