// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

//классы нужны чтобы не занимать много место писать похежему придмету те же свойства а просто подставить класс еу
//public class Person 
//{

//    public int Age
//    {
//        get { return age; } 
//set { age = value; }
 //   }
//}


//var c1 = new Car();

//Console.WriteLine(c1);
//public class Car
//{
//    public string Brand { get; }

//    public int Speed { get; private set; }

//    public Car()
//    {

//    }


//}



public class Book
{
    public string Author { get; }

    public string Name { get; }

    public int Pages { get;}

    public Book()
    {
        Name = "Мцыри";
        Author = "Михаил Юрьевич Лермонтов";
        Pages = 50;
    }

    public Book(string author, string name, string Pages)
    {
        Author = author;
        Name = name;
    }
}
Console.WriteLine(Book autor);

// я не доделала лол