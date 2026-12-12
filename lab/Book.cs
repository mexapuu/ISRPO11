public class Book
{
    private string _title = "Без названия";

    public string Title
    {
        get
        {
            return _title;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                _title = "Без названия";
                return;
            }

            _title = value.Trim();
        }
    }

    public string Author { get; private set; }
    public int Pages { get; private set; }
    public bool IsAvailable { get; private set; }

    public Book(string title, string author, int pages)
    {
        Title = title;

        if (string.IsNullOrWhiteSpace(author))
        {
            Author = "Неизвестный автор";
        }
        else
        {
            Author = author.Trim();
        }

        if (pages <= 0)
        {
            Pages = 1;
        }
        else
        {
            Pages = pages;
        }

        IsAvailable = true;
    }

    public void Borrow()
    {
        if (!IsAvailable)
        {
            Console.WriteLine($"Книга \"{Title}\" уже выдана читателю.");
            return;
        }

        IsAvailable = false;
    }

    public void ReturnBook()
    {
        if (IsAvailable)
        {
            Console.WriteLine($"Книга \"{Title}\" и так находится в библиотеке.");
            return;
        }

        IsAvailable = true;
    }

    public string GetBookInfo()
    {
        string status = IsAvailable ? "В наличии" : "Выдана";
        return $"Книга: «{Title}» | Автор: {Author} | Стр.: {Pages} | Статус: {status}";
    }
}