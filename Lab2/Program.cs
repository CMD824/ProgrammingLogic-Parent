using System;

class Program
{
    /*
     * Name: [Ishmael Bilal]
     * Title: IT-1050 - Lab 2
     * Description: Practice with operators, boolean logic, conditional statements, and switch statements
     */

    static void Main(string[] args)
    {
        // ===== PART 1: Operator Practice =====
        Console.WriteLine("===== PART 1: Operator Practice =====");
        
        int a = 10;
        int b = 5;
        int c = 15;

        // Comparison operators
        bool isAGreaterThanB = a > b;
        bool isALessThanC = a < c;
        bool isAGreaterThanBAndC = a > b && a > c;
        bool isAGreaterThanBOrC = a > b || a > c;

        Console.WriteLine("a > b: " + isAGreaterThanB);
        Console.WriteLine("a < c: " + isALessThanC);
        Console.WriteLine("a > b && a > c: " + isAGreaterThanBAndC);
        Console.WriteLine("a > b || a > c: " + isAGreaterThanBOrC);
        Console.WriteLine();

        // ===== PART 2: Boolean Logic =====
        Console.WriteLine("===== PART 2: Boolean Logic =====");
        
        bool isRaining = true;
        bool haveUmbrella = false;

        if (isRaining && !haveUmbrella)
        {
            Console.WriteLine("Take an umbrella!");
        }
        else
        {
            Console.WriteLine("You're good to go!");
        }
        Console.WriteLine();

        // ===== PART 3: Conditional Logic – Movie Ticket Pricing =====
        Console.WriteLine("===== PART 3: Movie Ticket Pricing =====");
        Console.WriteLine("Please enter your age:");
        
        int age = int.Parse(Console.ReadLine());

        if (age < 5)
        {
            Console.WriteLine("Ticket is free!");
        }
        else if (age >= 5 && age <= 12)
        {
            Console.WriteLine("Child ticket: $5");
        }
        else if (age >= 13 && age <= 64)
        {
            Console.WriteLine("Standard ticket: $10");
        }
        else if (age >= 65)
        {
            Console.WriteLine("Senior ticket: $6");
        }
        Console.WriteLine();

        // ===== PART 4: Using a switch Statement =====
        Console.WriteLine("===== PART 4: Day of the Week =====");
        Console.WriteLine("Please enter a day number (1-7):");
        
        int dayNumber = int.Parse(Console.ReadLine());

        switch (dayNumber)
        {
            case 1:
                Console.WriteLine("Monday");
                break;
            case 2:
                Console.WriteLine("Tuesday");
                break;
            case 3:
                Console.WriteLine("Wednesday");
                break;
            case 4:
                Console.WriteLine("Thursday");
                break;
            case 5:
                Console.WriteLine("Friday");
                break;
            case 6:
                Console.WriteLine("Saturday");
                break;
            case 7:
                Console.WriteLine("Sunday");
                break;
            default:
                Console.WriteLine("Invalid day!");
                break;
        }
    }
}
