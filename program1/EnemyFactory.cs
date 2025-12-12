
static class EnemyFactory
{
    public static Enemy Create(string name)
    {
        return new Enemy(name, maxhealth: Random.Shared.Next(120, 225));
    }
}
