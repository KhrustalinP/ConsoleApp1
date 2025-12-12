
class Enemy
{
    public Enemy(string name, double maxhealth)
    {
        Name = name;
        MaxHealth = maxhealth;
        Health = MaxHealth;
    }

    private double _basedamage;

    public string Name { get; }
    public double MaxHealth { get; }
    public double Health { get; set; }
    
    public bool IsDead => Health <= 0;

    public int CD { get; } = 10; // число
    public int EvadeChance { get; } = 10; // %

    public override string ToString()
    {
        return $"{Name} ({Health}/{MaxHealth})";
    }

    public double Attack(double modifier)
    {
        return _basedamage * modifier;
    }
}