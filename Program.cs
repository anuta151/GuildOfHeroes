Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);

Console.WriteLine($"До вызовов: {yaroslav.Health}, {anastasia.Health}, {artem.Health}");

yaroslav.TakeDamage(25);
anastasia.TakeDamage(30);

Console.WriteLine($"После вызовов: {yaroslav.Health}, {anastasia.Health}, {artem.Health}");

yaroslav.TakeDamage(-20);
Console.WriteLine($"После неверного урона: {yaroslav.Health}");

artem.TakeDamage(200);
Console.WriteLine($"После сильного урона, Артём: {artem.Health}");

yaroslav.Heal(10);
yaroslav.GainExperience(40);
yaroslav.GainExperience(25);

Console.WriteLine($"После лечения, Ярослав: {yaroslav.Health}");
Console.WriteLine($"Опыт Ярослава: {yaroslav.Experience}");

bool yaroslavAlive = yaroslav.IsAlive();
Console.WriteLine($"Ярослав жив: {yaroslavAlive}");
Console.WriteLine($"Артём жив: {artem.IsAlive()}");

if (yaroslavAlive) {
    Console.WriteLine("Ярослав может продолжать приключение.");
} else {
    Console.WriteLine("Ярослав больше не может сражаться.");
}

string info = yaroslav.GetInfo();
Console.WriteLine("Строка получена. Сейчас выведем её:");
Console.WriteLine(info);

Console.WriteLine();
Console.WriteLine(anastasia.GetInfo());
Console.WriteLine();
Console.WriteLine(artem.GetInfo());


//ЛИЧНЫЙ ПРОЕКТ (КОМПЬЮТЕРЫ)

Console.WriteLine("\n=== Мой личный проект (Компьютеры) ===");
Computer pc1 = new Computer("ASUS ROG", "Intel Core i7", 16, 120000);
Computer pc2 = new Computer("MacBook Pro", "Apple M2", 8, 150000);
Computer pc3 = new Computer("Lenovo IdeaPad", "AMD Ryzen 5", 16, 65000);

Console.WriteLine($"ОЗУ pc1 до апгрейда: {pc1.RamSize}ГБ");
pc1.UpgradeRam(16); // Допустимый апгрейд
Console.WriteLine($"ОЗУ pc1 после апгрейда на 16: {pc1.RamSize}ГБ");

pc1.UpgradeRam(-5); // Недопустимый апгрейд
Console.WriteLine($"ОЗУ pc1 после неверного апгрейда: {pc1.RamSize}ГБ");

Console.WriteLine($"\nКомпьютер 2 (не изменился): {pc2.Model}, ОЗУ: {pc2.RamSize}ГБ");

Console.WriteLine($"Компьютер 1: {pc1.Model}, Процессор: {pc1.Processor}, ОЗУ: {pc1.RamSize}ГБ, Цена: {pc1.Price} руб.");
Console.WriteLine($"Компьютер 2: {pc2.Model}, Процессор: {pc2.Processor}, ОЗУ: {pc2.RamSize}ГБ, Цена: {pc2.Price} руб.");
Console.WriteLine($"Компьютер 3: {pc3.Model}, Процессор: {pc3.Processor}, ОЗУ: {pc3.RamSize}ГБ, Цена: {pc3.Price} руб.");