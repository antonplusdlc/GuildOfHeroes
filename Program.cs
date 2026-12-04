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