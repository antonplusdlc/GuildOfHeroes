Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);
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

void PrintBookInfo(Book b) {
    Console.WriteLine();

    Console.WriteLine("next book");
    Console.WriteLine($"Name: {b.Name}");
    Console.WriteLine($"Author: {b.Author}");
    Console.WriteLine($"Genre: {b.Genre}");
    Console.WriteLine($"Release Year {b.ReleaseYear}");
}

Book b1 = new Book("name1", "a1", "g1");
Book b2 = new Book("name2", "a1", "g2", 1999);
Book b3 = new Book("name3", "a2", "g1", 2027);

PrintBookInfo(b1);
PrintBookInfo(b2);
PrintBookInfo(b3);