// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

//
//тип_возрвтв имяФункцииЧИрДелаетФукнкция
//{
//    тело функций
//}

//static void ShowGreet(string username)
//{
//    Console.WriteLine("hi!");
//}

//ShowGreet();
//ShowGreet("2");
//ShowGreet("3");
//ShowGreet("4");
//ShowGreet("5");
//ShowGreet("6");



//static string ShowGreet(string username, string city="Undefinet")
//{
//    return $"hello my name is {username}, i'm from {city}";
//}

//Console.WriteLine(ShowGreet("evg", "Saint pet"));
//Console.WriteLine(ShowGreet("ilya", "Moscow"));
//Console.WriteLine(ShowGreet("luyba", "Polivskoi"));

// задание 1     не знаю я не поняла.вффы ну зделаю как думаю(это все из за плохого инета...)
using System.Numerics;

Console.WriteLine("Задание 1");
static void SayHello()
{
    Console.Write("Привет, мир! ");
}
    SayHello();
    SayHello();
    SayHello();

//задание 2 ту ту ту  типа two

Console.WriteLine(" ");

Console.WriteLine("Задание 2");

static void Greet (string name)
{
    Console.WriteLine($"Привет, {name}!");
}

Greet("Саша");
Greet("Ярослав");
Greet("Анна");

// Задание 3
Console.WriteLine("Задание 3");

static void PrintPerson(string name, int age, string city)
{
    Console.WriteLine($"Имя {name}, возраст {age}, город {city}");
}

PrintPerson("Егор", 15, "Москва");
PrintPerson("Рембо", 17, "Омск");
//так да?

//задание 4
Console.WriteLine("Задание 4");

static void PrintPerson2(string name, int age = 18, string hobby = "Не указано")
{
    Console.WriteLine($"Имя: {name}, возраст: {age}, хобби: {hobby}");
}
//переданы все параметры
PrintPerson2("Егор", 15, "Программирование");
PrintPerson2("Анна", 14, "Чтение");

//передано только имя (все остольное по умолчанию)
PrintPerson2("Саша");
PrintPerson2("Ярослав");

//переданы имя и возраст (все остольное по умолчанию)
PrintPerson2("Олег", 16);

//задание 5
Console.WriteLine("Задание 5");

static int Square(int x)
{
    return x * x;
}

int number = 5;

int result = Square(number);

Console.WriteLine($"Квадрат числа {number} равен {result}");

Console.WriteLine($"Квадрат числа 10 равен {Square(10)}");

//задание 6
Console.WriteLine("Задание 6");

//мне леньб :_(


//практика 2

//var player1 = new Player { Name = "Evgeny" };
//Console.WriteLine(player1.Level);

//var player2 = new Player { Name = "Evgeny" };
//Console.WriteLine(player2.Level);

//var player3 = new Player { Name = "Evgeny" };
//Console.WriteLine(player3.Level);
//player3.LvlUp();
//player3.LvlUp();
//Console.WriteLine(pleyer3 level);

//var player4 = new Player { Name = "Evgeny" };
//Console.WriteLine(player4.Level);

//var player5 = new Player { Name = "Evgeny" };
//Console.WriteLine(player5.Level);



var player1 = new Player("Evgeniy");
Console.WriteLine(player1.Level);
player1.LvlUp();
player1.LvlUp();
player1.LvlUp();



public class Player
{
    public string Name { get; set; }

    public int Level { get; private set; }

    public Player(string name)
    {
        Name = name;
        Level = 0;
    }

    public void LvlUp() => Level++;

}


//Задание 2. Использование конструктора
//Добавьте конструктор, принимающий марку автомобиля и начальную скорость:
//Задание 3. Класс Book
//Создайте класс Book:
//свойства: Title, Author, Pages;
//метод Read(int pages) — выводит сообщение "Вы прочитали X страниц из Y" и не позволяет прочитать больше, чем доступно.







