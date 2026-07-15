using System;

namespace Lab2
{
    class Program
    {
        static void Main(string[] args)
        {
            // Operators
            int a = 10;
            int b = 3;
            Console.WriteLine($"a = {a}, b = {b}");
            Console.WriteLine($"a + b = {a + b}");
            Console.WriteLine($"a - b = {a - b}");
            Console.WriteLine($"a * b = {a * b}");
            Console.WriteLine($"a / b = {a / b} (integer division)");
            Console.WriteLine($"a % b = {a % b}");

            // Boolean logic
            bool p = a > b; // true
            bool q = (a % 2) == 0; // true if a even
            Console.WriteLine($"p (a>b) = {p}, q (a even) = {q}");
            Console.WriteLine($"p && q = {p && q}");
            Console.WriteLine($"p || q = {p || q}");
            Console.WriteLine($"!p = {!p}");

            // Conditional statements
            int score = 85;
            Console.WriteLine($"\nScore = {score}");
            if (score >= 90)
                Console.WriteLine("Grade: A");
            else if (score >= 80)
                Console.WriteLine("Grade: B");
            else if (score >= 70)
                Console.WriteLine("Grade: C");
            else
                Console.WriteLine("Grade: F");

            // Switch statement
            int day = (int)DateTime.Now.DayOfWeek; // Sunday=0
            Console.WriteLine($"\nDay number = {day}");
            switch (day)
            {
                case 0:
                    Console.WriteLine("Sunday");
                    break;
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
                default:
                    Console.WriteLine("Unknown day");
                    break;
            }

            // Combined example: using operators and boolean logic in condition
            int x = -5;
            Console.WriteLine($"\nx = {x}");
            if (x > 0 && x % 2 == 0)
                Console.WriteLine("x is positive and even");
            else if (x > 0)
                Console.WriteLine("x is positive and odd");
            else
                Console.WriteLine("x is zero or negative");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
