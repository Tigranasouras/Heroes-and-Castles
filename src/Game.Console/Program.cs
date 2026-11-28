using Game.Core.Combat;

Monster brute = new Monster(100, new Attack(70));
Table table = new Table(60);

brute.Attacking(table);

Console.WriteLine($"Brute HP: {brute.Health.CurrentHealth}");
Console.WriteLine($"Table HP: {table.Health.CurrentHealth}");