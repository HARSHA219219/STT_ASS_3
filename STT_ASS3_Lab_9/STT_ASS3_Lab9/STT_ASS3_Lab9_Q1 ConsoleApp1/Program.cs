using System;

// Simple object-oriented calculator example
public class Calculator
{
    public int A { get; }
    public int B { get; }

    public Calculator(int a, int b)
    {
        A = a;
        B = b;
    }

    public int Add() => A + B;
    public int Subtract() => A - B;
    public int Multiply() => A * B;
    public double? Divide()
    {
        if (B == 0) return null;
        return (double)A / B;
    }

    public bool IsSumEven() => Add() % 2 == 0;
}

public static class ConsoleInput
{
    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (int.TryParse(input, out var value)) return value;
            Console.WriteLine("Invalid input. Please enter a whole number (integer).");
        }
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Basic OOP Calculator - Add, Subtract, Multiply, Divide");

        int num1 = ConsoleInput.ReadInt("Enter the first integer: ");
        int num2 = ConsoleInput.ReadInt("Enter the second integer: ");

        var calc = new Calculator(num1, num2);

        int sum = calc.Add();
        int difference = calc.Subtract();
        int product = calc.Multiply();
        double? quotient = calc.Divide();

        Console.WriteLine();
        Console.WriteLine($"Numbers: {num1} and {num2}");
        Console.WriteLine($"Addition: {sum}");
        Console.WriteLine($"Subtraction: {difference}");
        Console.WriteLine($"Multiplication: {product}");
        if (quotient.HasValue)
            Console.WriteLine($"Division: {quotient.Value}");
        else
            Console.WriteLine("Division: Cannot divide by zero.");

        if (calc.IsSumEven())
            Console.WriteLine($"The sum ({sum}) is even.");
        else
            Console.WriteLine($"The sum ({sum}) is odd.");
    }
}
