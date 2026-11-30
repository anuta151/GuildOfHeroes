Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);

// проверка независимости объектов
yaroslav.Health = 75; 

Console.WriteLine(">>> Герой 1 <<<");
Console.WriteLine($"Имя: {yaroslav.Name}");
Console.WriteLine($"Здоровье: {yaroslav.Health}");
Console.WriteLine($"Уровень: {yaroslav.Level}");
Console.WriteLine($"Опыт: {yaroslav.Experience}");

Console.WriteLine();

Console.WriteLine(">>> Герой 2 <<<");
Console.WriteLine($"Имя: {anastasia.Name}");
Console.WriteLine($"Здоровье: {anastasia.Health}");
Console.WriteLine($"Уровень: {anastasia.Level}");
Console.WriteLine($"Опыт: {anastasia.Experience}");

Console.WriteLine();

Console.WriteLine(">>> Герой 3 <<<");
Console.WriteLine($"Имя: {artem.Name}");
Console.WriteLine($"Здоровье: {artem.Health}");
Console.WriteLine($"Уровень: {artem.Level}");
Console.WriteLine($"Опыт: {artem.Experience}");


// 
Console.WriteLine("\n Мой личный проект (Компьютеры)");
Computer pc1 = new Computer("ASUS ROG", "Intel Core i7", 16, 120000);
Computer pc2 = new Computer("MacBook Pro", "Apple M2", 8, 150000);
Computer pc3 = new Computer("Lenovo IdeaPad", "AMD Ryzen 5", 16, 65000);

pc1.RamSize = 32; // Сделали апгрейд только первому компьютеру

Console.WriteLine($"Компьютер 1: {pc1.Model}, Процессор: {pc1.Processor}, ОЗУ: {pc1.RamSize}ГБ, Цена: {pc1.Price} руб.");
Console.WriteLine($"Компьютер 2: {pc2.Model}, Процессор: {pc2.Processor}, ОЗУ: {pc2.RamSize}ГБ, Цена: {pc2.Price} руб.");
Console.WriteLine($"Компьютер 3: {pc3.Model}, Процессор: {pc3.Processor}, ОЗУ: {pc3.RamSize}ГБ, Цена: {pc3.Price} руб.");
