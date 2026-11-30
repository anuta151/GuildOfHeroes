// Probe.Run();

// 1. ГИЛЬДИЯ ГЕРОЕВ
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

Console.WriteLine($">>> {guild.Name}: участников {guild.MemberCount} <<<");
Console.WriteLine();

QuestBoard board = new QuestBoard(guild);

Quest floatQuest = new Quest(101, "Вернуть поплавок", 100, 30);
Console.WriteLine($"Поручение добавлено: {board.AddQuest(floatQuest)}");
Console.WriteLine($">>> №{floatQuest.Id}: {floatQuest.Title} <<<");

Console.WriteLine($"Назначение Сергея: {board.TryAssign(101, " сЕрГеЙ ")}");
Hero? assigned = floatQuest.AssignedHero;
if (assigned != null) {
    Console.WriteLine($"Исполнитель: {assigned.Name}");
}
Console.WriteLine($"Опыт после назначения: {sergey.Experience}");

Console.WriteLine($"Завершение: {board.TryComplete(101)}");
Console.WriteLine($"Опыт после завершения: {sergey.Experience}");
Console.WriteLine($"Повторное завершение: {board.TryComplete(101)}");
Console.WriteLine($"Опыт после повтора: {sergey.Experience}");

Console.WriteLine();
Console.WriteLine(floatQuest.GetInfo());
Console.WriteLine(sergey.GetInfo());


// 2. ЛИЧНЫЙ ПРОЕКТ (КОМПЬЮТЕРЫ)
Console.WriteLine();
Console.WriteLine("Мой личный проект (Склад компьютеров):");

Computer pc1 = new Computer("ASUS ROG", "Intel Core i7", 16, 120000);
Computer pc2 = new Computer("MacBook Pro", "Apple M2", 8, 150000);

ComputerCollection myStore = new ComputerCollection("Мой компьютерный магазин");
myStore.AddComputer(pc1);
myStore.AddComputer(pc2);

Order order1 = new Order(1);
Console.WriteLine($"Заказ создан: {order1.TryStart(pc1)}");
Console.WriteLine($"ОЗУ до заказа: {pc1.RamSize}ГБ");
Console.WriteLine($"Заказ выполнен: {order1.TryFinish()}");
Console.WriteLine($"ОЗУ после заказа: {pc1.RamSize}ГБ");

Console.WriteLine($"Повторное выполнение: {order1.TryFinish()}");
Console.WriteLine($"ОЗУ после повтора: {pc1.RamSize}ГБ");

Console.WriteLine(order1.GetInfo());