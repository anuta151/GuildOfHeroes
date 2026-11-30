// ГИЛЬДИЯ ГЕРОЕВ
Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);
Hero alexander = new Hero("   Александр   ", 150); 

alexander.TakeDamage(10);
alexander.Heal(10);

Console.WriteLine(">>> Участники готовы <<<");
Console.WriteLine();
Console.WriteLine(yaroslav.GetInfo());
Console.WriteLine();
Console.WriteLine(anastasia.GetInfo());
Console.WriteLine();
Console.WriteLine(artem.GetInfo());
Console.WriteLine();
Console.WriteLine(alexander.GetInfo());
Console.WriteLine($"Предел здоровья Александра: {alexander.MaxHealth}");


//ЛИЧНЫЙ ПРОЕКТ (КОМПЬЮТЕРЫ)
Console.WriteLine(); // Просто пустая строка для отступа
Console.WriteLine("Мой личный проект (Компьютеры):");
Computer pc1 = new Computer("ASUS ROG", "Intel Core i7", 16, 120000);
Computer pc2 = new Computer("MacBook Pro", "Apple M2", 8, 150000);

Console.WriteLine($"ОЗУ pc1 до апгрейда: {pc1.RamSize}ГБ");
pc1.UpgradeRam(16);
Console.WriteLine($"ОЗУ pc1 после апгрейда: {pc1.RamSize}ГБ");

pc1.UpgradeRam(-5); // Недопустимое значение
Console.WriteLine($"ОЗУ pc1 после неверного апгрейда: {pc1.RamSize}ГБ");

Console.WriteLine($"\nКомпьютер 2 (не изменился): {pc2.Model}, ОЗУ: {pc2.RamSize}ГБ");