// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");


//

var c1 = new Car("Toyota");
Console.WriteLine(c1.Brand);
Console.WriteLine(c1.Speed);


public class Car
{
    public string Brand { get; } = "Toyota";
    public int Speed { get;}
    public string Model { get;} = "RAV4";

    public Car(string brand) : this(brand, 0, "RAV4")
    {

    } 

    public Car(string brand, int speed, string model)
    {
        Brand = brand;
        Speed = speed;
        Model = model;

    }
}

