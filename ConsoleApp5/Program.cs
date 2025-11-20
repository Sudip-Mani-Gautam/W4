using System;

class Program
{
    static void Main(string[] args)
    {
        // -------- ENUM PART --------

        Console.Write("Enter a day: ");
        string inputDay = Console.ReadLine().Trim().ToLower();

        DayType dayType;

        if (inputDay == "friday" || inputDay == "saturday")
        {
            dayType = DayType.Weekend;
        }
        else
        {
            dayType = DayType.Weekday;
        }

        Console.WriteLine("It is: " + dayType);


        // -------- RECORD PART --------

        // Creating first book object
        Book book1 = new Book("C# Basics", "Sudip Gautam", 499.99);

        // Creating second book using "with" expression
        Book book2 = book1 with { title = "Advanced C#", price = 799.50 };

        // Printing first book details
        Console.WriteLine("\n--- Book 1 ---");
        Console.WriteLine($"Title: {book1.title}");
        Console.WriteLine($"Author: {book1.author}");
        Console.WriteLine($"Price: {book1.price}");

        // Deconstructing second book
        var (title2, author2, price2) = book2;

        // Printing second book details after deconstruction
        Console.WriteLine("\n--- Book 2 (Deconstructed) ---");
        Console.WriteLine($"Title: {title2}");
        Console.WriteLine($"Author: {author2}");
        Console.WriteLine($"Price: {price2}");

        Console.ReadLine();
    }
}
