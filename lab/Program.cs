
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

//  Самостоятельная работа: Библиотека 
Console.WriteLine();
Console.WriteLine(">>> Проверка библиотеки <<<");

Book book1 = new Book("   Мастер и Маргарита   ", "М. А. Булгаков", 480);
Book book2 = new Book("   ", "А. С. Пушкин", -50);

Console.WriteLine("До действий:");
Console.WriteLine(book1.GetBookInfo());
Console.WriteLine(book2.GetBookInfo());

Console.WriteLine("\nДопустимое действие (выдача первой книги):");
book1.Borrow();
Console.WriteLine(book1.GetBookInfo());

Console.WriteLine("\nНедопустимое действие (повторная выдача первой книги):");
book1.Borrow();

Console.WriteLine("\nВозврат первой книги (вторая книга не затронута):");
book1.ReturnBook();
Console.WriteLine(book1.GetBookInfo());
Console.WriteLine(book2.GetBookInfo());