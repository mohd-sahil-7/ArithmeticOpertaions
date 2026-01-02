using System;

class Program
{
    static void Main()
    {
        int a = 20;
        int b = 5;

        int addition = a + b;
        int subtraction = a - b;
        int multiplication = a * b;
        double division = (double)a / b;

        Console.WriteLine("Addition: " + addition);
        Console.WriteLine("Subtraction: " + subtraction);
        Console.WriteLine("Multiplication: " + multiplication);
        Console.WriteLine("Division: " + division);

        Console.ReadLine();
    }
}
