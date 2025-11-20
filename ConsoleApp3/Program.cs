using ConsoleApp1;
using System;

class Program
{
    static void Main(string[] args)
    {
        ParameterDemo demo = new ParameterDemo();

        // ---------------- REF Example ----------------
        int value = 20;
        Console.WriteLine("Original Value: " + value);

        demo.Increase(ref value);

        Console.WriteLine("After Increase(ref): " + value);


        // ---------------- OUT Example ----------------
        demo.GetFullName(out string myName);
        Console.WriteLine("Full Name (out): " + myName);


        // ---------------- PARAMS Example ----------------
        int sumResult = demo.SumAll(5, 10, 15, 20);
        Console.WriteLine("Sum of All (params): " + sumResult);

        Console.ReadLine();
    }
}
