var entityList = new List<Enemy>();

for (var i = 0; i < 5; i++)
{
    entityList.Add(EnemyFactory.Create(name: "Wolf"));
}

var player = new Player(name: "Mike", maxhealth: 400);

var dice = 0;
var enemyId = 0;
var Round = 0;


while (true)
{

    Round += 1;

    if (player.IsDead)
    {
        Console.WriteLine($"Игра окончена. {player.Name} погиб");
        break;
    }

    var CurrentEnemy = entityList.ElementAt(enemyId);

    if (CurrentEnemy.IsDead)
    {
        Console.WriteLine($"{player.Name} побежден");
        enemyId++;
        Round = 1;
        Console.WriteLine($"{player.Name} отдыхает между врагами (+20 HP)");
        player.Health += 20;

        CurrentEnemy = entityList.ElementAt(enemyId);
    }

    if (entityList.ElementAt(enemyId).IsDead)
        enemyId++;

    if (entityList.All(x => x.IsDead))
    {
        Console.WriteLine($"Игра окончена. {player.Name} победил");
        break;
    }

    Console.WriteLine("+------------------------------------------------+");
    Console.WriteLine($"| Раунд {Round} / Игрок {player} / {CurrentEnemy} ");
    Console.WriteLine("+------------------------------------------------+");

    dice = Random.Shared.Next(0, 20) + Random.Shared.Next(0, 20);

    if (dice > CurrentEnemy.CD)
    {
        dice = Random.Shared.Next(0, 100);
        if (dice > CurrentEnemy.EvadeChance)
        {
            CurrentEnemy.Health -= player.Attack(1.5);
            Console.WriteLine($"{CurrentEnemy.Name} получил урон от {player.Name} /{dice}");

        }
        else
        {
            CurrentEnemy.Health -= player.Attack(0.2);
            Console.WriteLine($"{CurrentEnemy.Name} увернулся от атаки {player.Name} /{dice}");
        }
        CurrentEnemy.Health -= player.Attack(0.2);
        Console.WriteLine($"{CurrentEnemy.Name} неудачная атака {player.Name} /{dice}");
    }

    else
    {
        Console.Write($"");
    }

    if (dice > player.CD)
    {
        dice = Random.Shared.Next(0, 100);
        if (dice > player.EvadeChance)
        {
            player.Health -= player.Attack(1.5);
            Console.WriteLine($"{player.Name} получил урон от {CurrentEnemy.Name} /{dice}");

        }
        else
        {
            player.Health -= player.Attack(0.2);

            Console.WriteLine($"{player.Name} увернулся от атаки {CurrentEnemy.Name} /{dice}");
        }
        player.Health -= player.Attack(0.2);
        Console.WriteLine($"{player.Name} неудачная атака {CurrentEnemy.Name} /{dice}");
    }
    Console.WriteLine($"{player.Name}:{player.Health} / {CurrentEnemy.Name}:{CurrentEnemy.Health}");

}

