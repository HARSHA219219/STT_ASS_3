using System;
public class Program
{
    private int data;
    private static int alive = 0;
    // Constructor
    public Program()
    {
        alive++;
        Console.WriteLine($"Constructor Called > Alive Objects: {alive}");
    }
    // Method to set data
    public void Set_Data(int x)
    {
        data = x;
    }
    // Method to display data
    public void Show_Data()
    {
        Console.WriteLine($"Data Value: {data}");
    }
    // Destructor (Finalizer)
    ~Program()
    {
        Console.WriteLine($"Object with Data = {data} Destroyed");
        alive--;
        Console.WriteLine($"Alive Objects after Destruction: {alive}");
    }
    // Test method to demonstrate object creation and destruction
    public static void Test()
    {
        Console.WriteLine("=== Object Creation Phase ===");
        Program p1 = new Program();
        p1.Set_Data(10);

        Program p2 = new Program();
        p2.Set_Data(20);

        Program p3 = new Program();
        p3.Set_Data(30);

        Console.WriteLine("\n=== Display Data ===");
        p1.Show_Data();
        p2.Show_Data();
        p3.Show_Data();

        Console.WriteLine("\n=== Exiting Test Method ===");
    }

    // Main method
    public static void Main(string[] args)
    {
        Test();

        Console.WriteLine("\n=== Forcing Garbage Collection ===");
        GC.Collect();
        GC.WaitForPendingFinalizers();

        Console.WriteLine("\n=== Program Ended ===");
    }
}
