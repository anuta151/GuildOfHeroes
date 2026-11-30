// Probe.Run();

// 1. ГИЛЬДИЯ ГЕРОЕВ
Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);
Hero alexander = new Hero("Александр", 150);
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

board.AddQuest(new Quest(101, "Вернуть поплавок", 100, 30));
board.TryAssign(101, "Сергей");
board.TryComplete(101);

board.AddQuest(new Quest(102, "Проверить нижнюю площадку", 100, 10));
board.AddQuest(new Quest(103, "Снять мерки для насоса больницы", 100, 20));
board.AddQuest(new Quest(104, "Обследовать ответвление", 100, 15));

Console.WriteLine($"Сергей на №102: {board.TryAssign(102, "Сергей")}");
Console.WriteLine($"Сергей на №103: {board.TryAssign(103, "Сергей")}");
Console.WriteLine($"Отмена №102: {board.TryCancel(102)}");
Console.WriteLine($"Сергей на №103: {board.TryAssign(103, "Сергей")}");
Console.WriteLine($"Завершение №103: {board.TryComplete(103)}");
Console.WriteLine($"Ярослав на №104: {board.TryAssign(104, "Ярослав")}");
Console.WriteLine($"Удалить Сергея: {board.TryRemoveMember("Сергей")}");

Console.WriteLine();
List<Quest> quests = board.GetQuests();
foreach (Quest quest in quests) {
    Console.WriteLine(quest.GetInfo());
}

Console.WriteLine();
Console.WriteLine(sergey.GetInfo());


// 2. ЛИЧНЫЙ ПРОЕКТ (КОМПЬЮТЕРЫ)
Console.WriteLine();
Console.WriteLine("Мой личный проект (Склад компьютеров):");

Computer pc1 = new Computer("ASUS ROG", "Intel Core i7", 16, 120000);
ComputerCollection myStore = new ComputerCollection("Мой компьютерный магазин");
myStore.AddComputer(pc1);

List<Order> allOrders = new List<Order>();
Order order1 = new Order(1);
Order order2 = new Order(2);

Console.WriteLine($"Заказ 1 на pc1: {order1.TryStart(pc1)}");
Console.WriteLine($"Заказ 2 на pc1: {order2.TryStart(pc1)}"); // Ошибка из-за проверки занятости

allOrders.Add(order1);
allOrders.Add(order2);

if (myStore.IsBusy(pc1, allOrders)) {
    Console.WriteLine("Компьютер занят заказом №1, второй заказ отклонен.");
}

order1.TryFinish();
Console.WriteLine($"Заказ 1 завершен: {order1.Status}");
Console.WriteLine($"ОЗУ после заказа: {pc1.RamSize}ГБ");