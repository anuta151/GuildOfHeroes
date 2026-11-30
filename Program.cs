
Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);
Hero alexander = new Hero("   Александр   ", 150);
Hero sergey = new Hero("Сергей", 110);

alexander.TakeDamage(10);
alexander.Heal(10);

Guild guild = new Guild("Гильдия героев");
guild.AddHero(yaroslav);
guild.AddHero(anastasia);
guild.AddHero(artem);
guild.AddHero(alexander);
guild.AddHero(sergey);

List<Hero> members = guild.GetMembers();

Console.WriteLine($">>> {guild.Name}: перекличка <<<");
Console.WriteLine($"Участников: {guild.MemberCount}");

if (members.Count > 0) {
    Console.WriteLine($"Первый: {members[0].Name}");
    Console.WriteLine($"Последний: {members[members.Count - 1].Name}");
}

Console.WriteLine();
foreach (Hero hero in members) {
    Console.WriteLine(hero.GetInfo());
    Console.WriteLine();
}

Hero? found = guild.FindHeroByName(" аРтЁм ");
if (found != null) {
    Console.WriteLine($"Найден по запросу « аРтЁм »: {found.Name}");
} else {
    Console.WriteLine("По запросу « аРтЁм » никого нет.");
}

Console.WriteLine($"Повтор Александра принят: {guild.AddHero(alexander)}");
Console.WriteLine($"Удалён отсутствующий: {guild.RemoveHero("Борис")}");
Console.WriteLine($"Участников после проверок: {guild.MemberCount}");

Console.WriteLine($"Могут нести тяжёлые ящики (здоровье от 120): {guild.CountHealthy(120)}");

Hero? strongest = guild.FindStrongest();
if (strongest != null) {
    Console.WriteLine($"Самый здоровый: {strongest.Name} ({strongest.Health})");
}

Console.WriteLine();
Console.WriteLine("Мой личный проект (Склад компьютеров):");

Computer pc1 = new Computer("ASUS ROG", "Intel Core i7", 16, 120000);
Computer pc2 = new Computer("MacBook Pro", "Apple M2", 8, 150000);
Computer pc3 = new Computer("Lenovo IdeaPad", "AMD Ryzen 5", 16, 65000);
Computer pc4 = new Computer("Acer Aspire", "Intel Core i3", 8, 45000);

ComputerCollection myStore = new ComputerCollection("Мой компьютерный магазин");
myStore.AddComputer(pc1);
myStore.AddComputer(pc2);
myStore.AddComputer(pc3);
myStore.AddComputer(pc4);

Console.WriteLine($"Всего компьютеров: {myStore.Count}");

Computer? foundPc = myStore.FindByModel("  macbook PRO ");
if (foundPc != null) {
    Console.WriteLine($"Найден по запросу: {foundPc.Model}");
}

Console.WriteLine($"Повтор ASUS ROG принят: {myStore.AddComputer(pc1)}");
Console.WriteLine($"Компьютеров с ОЗУ от 16ГБ: {myStore.CountWithRam(16)}");