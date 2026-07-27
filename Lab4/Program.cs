using System;

namespace Lab4;

class Car
{
    public string model;
    public string color;
    public int year;

    public void Display()
    {
        Console.WriteLine("Car Details:");
        Console.WriteLine("Model: " + model);
        Console.WriteLine("Color: " + color);
        Console.WriteLine("Year: " + year);
    }

    public void Start()
    {
        Console.WriteLine("The car is starting.");
    }

    public void Drive(int miles)
    {
        Console.WriteLine("The car drove " + miles + " miles.");
    }

    public string GetDescription()
    {
        return year + " " + color + " " + model;
    }

    public void Repaint(string newColor)
    {
        color = newColor;
        Console.WriteLine("The car has been repainted to " + newColor + ".");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Car myCar = new Car();
        myCar.model = "Civic";
        myCar.color = "Black";
        myCar.year = 2020;

        myCar.Display();
        myCar.Start();
        myCar.Drive(50);

        string description = myCar.GetDescription();
        Console.WriteLine(description);

        myCar.Repaint("red");
        Console.WriteLine("Updated color: " + myCar.color);
    }
}
