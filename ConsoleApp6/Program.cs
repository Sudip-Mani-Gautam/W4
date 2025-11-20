using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter marks: ");
        string marksInput = Console.ReadLine();

        Console.Write("Enter total: ");
        string totalInput = Console.ReadLine();

        // TryParse is used for safe conversion
        bool validMarks = int.TryParse(marksInput, out int marks);
        bool validTotal = int.TryParse(totalInput, out int total);

        if (!validMarks || !validTotal)
        {
            Console.WriteLine("Invalid input! Please enter valid integers.");
            return;
        }

        // BREAKPOINT 1 → before calculation

        // Incorrect calculation (original mistake)
        // double percentage = marks / total * 100;

        // FIX: make one value double to avoid integer division
        double percentage = (double)marks / total * 100;

        // BREAKPOINT 2 → after calculation

        Console.WriteLine("Percentage: " + percentage + "%");

        Console.ReadLine();
    }
}
