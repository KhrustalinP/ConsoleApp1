
class Player
{

    public Player(string name, double maxhealth)
    {
        Name = name;
        MaxHealth = maxhealth;
        Health = MaxHealth;
    }
    
    private readonly double _basedamage = 10.0;

    public string Name { get; }
    public double MaxHealth { get; }
    public double Health { get; set; }
    public int CD { get; set; }

    public int EvadeChance { get; } = 30;
    public bool IsDead => Health <= 0;

    public override string ToString()
    {
        return $"{Name} ({Health}/{MaxHealth})";
    }

    public double Attack(double modifier)
    {
        return _basedamage * modifier;
    }


}