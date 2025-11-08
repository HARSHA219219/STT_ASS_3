using System;
using System.Numerics;

// See https://aka.ms/new-console-template for more information


// For loop: print numbers1 to10 on a single line
Console.WriteLine("For loop:");
for (int i = 1; i <= 10; i++)
{
    // Print number followed by a space (no newline)
    Console.Write(i + (i < 10 ? " " : ""));
}
Console.WriteLine();

// Foreach loop: print numbers1 to10 on a single line
Console.WriteLine("Foreach loop:");
int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
foreach (var n in numbers)
{
    Console.Write(n + (n < 10 ? " " : ""));
}
Console.WriteLine();

// Do-while loop: keep asking user for input until they enter "exit"
string input;
do
{
    Console.Write("Enter text (type 'exit' to quit): ");
    input = Console.ReadLine() ?? string.Empty;
    if (!input.Equals("exit", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine($"You entered: {input}");
    }
} while (!input.Equals("exit", StringComparison.OrdinalIgnoreCase));

// Ask the user for a number and call function2 to compute factorial
Console.Write("Enter a non-negative integer to compute its factorial: ");
string? line = Console.ReadLine();
if (int.TryParse(line, out int value))
{
    if (value < 0)
    {
        Console.WriteLine("Factorial is undefined for negative numbers.");
    }
    else
    {
        BigInteger fact = Utils.function2(value);
        Console.WriteLine($"{value}! = {fact}");
    }
}
else
{
    Console.WriteLine("Invalid number input.");
}

// Utility class with the requested function2
static class Utils
{
    // function2 calculates factorial of n using BigInteger to avoid overflow for reasonably large n
    public static BigInteger function2(int n)
    {
        BigInteger result = 1;
        for (int i = 2; i <= n; i++)
        {
            result *= i;
        }
        return result;
    }
}
