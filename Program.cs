// 1. ГИЛЬДИЯ ГЕРОЕВ
Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);
Hero alexander = new Hero("   Александр   ", 150);
Hero sergey = new Hero("Сергей", 110);

alexander.TakeDamage(10);
alexander.Heal(10);

Guild guild = new Guild("Гильдия героев");
guild.Heroes.Add(yaroslav);
guild.Heroes.Add(anastasia);
guild.Heroes.Add(artem);
guild.Heroes.Add(alexander);
guild.Heroes.Add(sergey);

Console.WriteLine($">>> {guild.Name}: перекличка <<<");
Console.WriteLine($"Участников: {guild.Heroes.Count}");

if (guild.Heroes.Count > 0) {
    Console.WriteLine($"Первый: {guild.Heroes[0].Name}");
    Console.WriteLine($"Последний: {guild.Heroes[guild.Heroes.Count - 1].Name}");
}

Console.WriteLine();
foreach (Hero hero in guild.Heroes) {
    Console.WriteLine(hero.GetInfo());
    Console.WriteLine();
}

int strongCount = 0;
foreach (Hero hero in guild.Heroes) {
    if (hero.Health >= 120) {
        strongCount += 1;
    }
}
Console.WriteLine($"Могут нести тяжёлые ящики (здоровье от 120): {strongCount}");

if (guild.Heroes.Count > 0) {
    Hero strongest = guild.Heroes[0];
    foreach (Hero hero in guild.Heroes) {
        if (hero.Health > strongest.Health) {
            strongest = hero;
        }
    }
    Console.WriteLine($"Самый здоровый: {strongest.Name} ({strongest.Health})");
}

// 2. ЛИЧНЫЙ ПРОЕКТ (КОМПЬЮТЕРЫ)
Console.WriteLine();
Console.WriteLine("Мой личный проект (Склад компьютеров):");

Computer pc1 = new Computer("ASUS ROG", "Intel Core i7", 16, 120000);
Computer pc2 = new Computer("MacBook Pro", "Apple M2", 8, 150000);
Computer pc3 = new Computer("Lenovo IdeaPad", "AMD Ryzen 5", 16, 65000);
Computer pc4 = new Computer("Acer Aspire", "Intel Core i3", 8, 45000);

ComputerCollection myStore = new ComputerCollection("Мой компьютерный магазин");
myStore.Computers.Add(pc1);
myStore.Computers.Add(pc2);
myStore.Computers.Add(pc3);
myStore.Computers.Add(pc4);

Console.WriteLine($"Всего компьютеров на складе: {myStore.Computers.Count}");
Console.WriteLine($"Первый: {myStore.Computers[0].Model}");
Console.WriteLine($"Последний: {myStore.Computers[myStore.Computers.Count - 1].Model}");

Console.WriteLine();
foreach (Computer comp in myStore.Computers) {
    Console.WriteLine($"Модель: {comp.Model}, ОЗУ: {comp.RamSize}ГБ, Цена: {comp.Price} руб.");
}

int goodRamCount = 0;
foreach (Computer comp in myStore.Computers) {
    if (comp.RamSize >= 16) {
        goodRamCount++;
    }
}
Console.WriteLine($"Компьютеров с ОЗУ от 16ГБ: {goodRamCount}");