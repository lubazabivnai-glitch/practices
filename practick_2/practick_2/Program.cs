// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");



//задании практики 8 (? я не помню)


public class Car
{
    public string Brand { get; set; }

    public int Speed { get; set; }

    public void Accelerate() => Speed += 10;

    public Car (string brand)
    {
        Brand = brand;
        Speed = 10;
    }
}



//Задание 2. Использование конструктора
//Добавьте конструктор, принимающий марку автомобиля и начальную скорость:
//Задание 3. Класс Book
//Создайте класс Book:
//свойства: Title, Author, Pages;
//метод Read(int pages) — выводит сообщение "Вы прочитали X страниц из Y" и не позволяет прочитать больше, чем доступно

public class Book
{
    public string Title { get; set; }

    public string Author { get; set; }

    public int Pages { get; set; }

    private int readPages = 0;
    public Book (string title, string author, int pages)
    {
        Title = title;
        Author = author;
        Pages = pages;
    }
    public void Display()
    {
        Console.WriteLine($"Название: {Title}, автор: {Author}, страницa: {Pages}");
    }
    public void Read(int pagesToRead)
    {
        if (readPages + pagesToRead <= Pages)
        {
            readPages += pagesToRead;
            Console.WriteLine($"Вы прочитали {pagesToRead} страниц. Всего прочитано: {readPages} из {Pages}.");
        }
        else
        {
            int pagesLeft = Pages - readPages;
            if (pagesLeft > 0)
            {
                readPages = Pages;
                Console.WriteLine($"Вы прочитали оставшиеся {pagesLeft} страниц. Книга полностью прочитана.");
            }
            else
            {
                Console.WriteLine("Книга уже полностью прочитана. Невозможно прочитать больше страниц.");
            }
        }
    }

    public void Display2()
    {
        
        Console.WriteLine($"Название: {Title}, Автор: {Author}, Всего страниц: {Pages}. Прочитано: {readPages}");
    }

    public override string ToString()
    {
        
        return $"[Книга] Название: {Title}, Автор: {Author}, Страниц: {Pages}";
    }
}
class Program
{
    
    static void Main(string[] args)
    {
        
        Book myBook = new Book("Мастер и Маргарита", "Михаил Булгаков", 480);

        myBook.Display();
        myBook.Read(100);
        myBook.Read(50);
        myBook.Read(500);
        myBook.Display();
    }
}

//о боже