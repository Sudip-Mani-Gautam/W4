
using ConsoleApp2;
using System;

class Program
{
    static void Main(string[] args)
    {
        // Create object of Calculator
        Calculator calc = new Calculator();

        // Call the void method
        calc.PrintWelcome();

        // Call Add method
        int sum = calc.Add(10, 20);
        Console.WriteLine("Addition Result: " + sum);

        // Call Multiply with two parameters
        int multi1 = calc.Multiply(5, 4);
        Console.WriteLine("Multiplication (5 * 4): " + multi1);

        // Call Multiply with one parameter (num2 uses default = 1)
        int multi2 = calc.Multiply(6);
        Console.WriteLine("Multiplication (6 * default): " + multi2);

        Console.ReadLine();
    }
}
