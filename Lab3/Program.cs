namespace Lab3;

class Program
{
    static void Main(string[] args)
    {
        // Problem 1: Simple For Loop
        Console.WriteLine("Problem 1: Simple For Loop");
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine(i);
        }
        Console.WriteLine();

        // Problem 2: Even Numbers from 1 to 20
        Console.WriteLine("Problem 2: Even Numbers from 1 to 20");
        for (int i = 1; i <= 20; i++)
        {
            if (i % 2 == 0)
            {
                Console.WriteLine(i);
            }
        }
        Console.WriteLine();

        // Problem 3: While Loop Countdown
        Console.WriteLine("Problem 3: While Loop Countdown");
        int countdown = 5;
        while (countdown >= 1)
        {
            Console.WriteLine(countdown);
            countdown--;
        }
        Console.WriteLine();

        // Problem 4: Multiples of 10 (10 to 1000)
        Console.WriteLine("Problem 4: Multiples of 10 (10 to 1000)");
        int multipleOfTen = 10;
        while (multipleOfTen <= 1000)
        {
            Console.WriteLine(multipleOfTen);
            multipleOfTen += 10;
        }
        Console.WriteLine();

        // Problem 5: Seasons of the Year
        Console.WriteLine("Problem 5: Seasons of the Year");
        string[] seasons = { "Spring", "Summer", "Fall", "Winter" };
        foreach (string season in seasons)
        {
            Console.WriteLine(season);
        }
        Console.WriteLine();

        // Problem 6: Days of the Week (1–7)
        Console.WriteLine("Problem 6: Days of the Week (1–7)");
        string[] days = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
        Console.Write("Enter a number from 1 to 7: ");
        string? userInput = Console.ReadLine();

        if (int.TryParse(userInput, out int dayNumber) && dayNumber >= 1 && dayNumber <= 7)
        {
            Console.WriteLine($"Day {dayNumber} is {days[dayNumber - 1]}.");
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a number from 1 to 7.");
        }
        Console.WriteLine();

        // Problem 7: Favorite Books and Authors
        Console.WriteLine("Problem 7: Favorite Books and Authors");
        string[] books = { "To Kill a Mockingbird", "1984", "The Hobbit" };
        string[] authors = { "Harper Lee", "George Orwell", "J.R.R. Tolkien" };
        for (int i = 0; i < books.Length; i++)
        {
            Console.WriteLine($"{books[i]} by {authors[i]}");
        }
        Console.WriteLine();

        // Problem 8: Temperature Tracker
        Console.WriteLine("Problem 8: Temperature Tracker");
        int[] temperatures = { 72, 65, 88, 59, 77 };
        Array.Sort(temperatures);
        Console.WriteLine("Sorted temperatures:");
        foreach (int temp in temperatures)
        {
            Console.WriteLine(temp);
        }
        Console.WriteLine($"Lowest temperature: {temperatures[0]}");
        Console.WriteLine($"Highest temperature: {temperatures[^1]}");
        Console.WriteLine();

        // Problem 9: Reverse Countdown
        Console.WriteLine("Problem 9: Reverse Countdown");
        int[] reverseCountdown = { 5, 4, 3, 2, 1 };
        Array.Reverse(reverseCountdown);
        for (int i = 0; i < reverseCountdown.Length; i++)
        {
            Console.WriteLine(reverseCountdown[i]);
        }
    }
}
