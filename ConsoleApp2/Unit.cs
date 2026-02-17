namespace XYZ;

public class Unit
{
    public int MaxHealth;
    public int currentHealth;
    public int Damage;
    public int abilityNumbers;
    public bool IsAlive = true;
    public List<string> AbilityDescription = new();
    public int ShieldCount = 0;
    public bool LastDamageFromWerapond = false;
    Dictionary<Program.AttackType, List<float>> DamageHistore = new();

    public Unit(int damage, int maxHealth)
    {
        Damage = damage;
        MaxHealth = maxHealth;
        currentHealth = MaxHealth;

        DamageHistore[Program.AttackType.Damage] = new List<float>();
        DamageHistore[Program.AttackType.Damage] = new List<float>();
        DamageHistore[Program.AttackType.Damage] = new List<float>();
        
    }
    
    public void TakeDamage(int damage, Unit origin, bool isWereponDamage = false)
    {
        LastDamageFromWerapond = isWereponDamage;
        bool isHeal = damage < 0;
        Program.AttackType attackType = Program.AttackType.Damage;
        if (isHeal)
            attackType = Program.AttackType.Heal;
        else if (origin == this)
            attackType = Program.AttackType.Self;

        if (IsShield() && IsAlive)
        {
            ShieldCount--;
            DamageHistore[attackType].Add(0);
            return;
        }
        
        currentHealth -= damage;
        DamageHistore[attackType].Add(damage);

        if (currentHealth <= 0)
        {
            IsAlive = false;
            return;
        }
        
        if (currentHealth > MaxHealth)
            currentHealth = MaxHealth;
    }

    public string GetAbilityDescription(int abilityNumbers)
    {
        return AbilityDescription[abilityNumbers];
    }

    public int GetAbilityCount()
    {
        return AbilityDescription.Count;
    }

    public bool IsShield()
    {
        return ShieldCount > 0;
    }
}