Monster monster = new Monster("Гоблин", 30);

void LogDeath(string name)
{
    Console.WriteLine($"[Лог] Монстр {name} убит");
}

void AddExperience(string name)
{
    Console.WriteLine($"[Опыт] +50 за {name}");
}

monster.Died += LogDeath;
monster.Died += AddExperience;

monster.TakeDamage(15);
monster.TakeDamage(20);