using System;

class Vehicle
{
    protected int speed;
    protected int fuel;

    public Vehicle(int s, int f)
    {
        speed = s;
        fuel = f;
    }

    public virtual void ShowInfo() =>
        Console.WriteLine($"Speed: {speed}, Fuel: {fuel}");

    public virtual void Drive()
    {
        fuel -= 5;
        Console.WriteLine("Vehicle is moving...");
    }
}

class Car : Vehicle
{
    private int passengers;
    public Car(int s, int f, int p) : base(s, f) => passengers = p;

    public override void Drive()
    {
        fuel -= 10;
        Console.WriteLine("Car is moving with passengers...");
    }

    public override void ShowInfo() =>
        Console.WriteLine($"Speed: {speed}, Fuel: {fuel}, Passengers: {passengers}");
}

class Truck : Vehicle
{
    private int cargoWeight;
    public Truck(int s, int f, int c) : base(s, f) => cargoWeight = c;

    public override void Drive()
    {
        fuel -= 15;
        Console.WriteLine("Truck is moving with cargo...");
    }

    public override void ShowInfo() =>
        Console.WriteLine($"Speed: {speed}, Fuel: {fuel}, Cargo Weight: {cargoWeight}");
}

class MainProgram
{
    static void Main()
    {
        Vehicle[] vehicles = new Vehicle[3];
        vehicles[0] = new Vehicle(80, 100);
        vehicles[1] = new Car(120, 100, 4);
        vehicles[2] = new Truck(60, 100, 5000);

        foreach (Vehicle v in vehicles)
        {
            v.Drive();
            v.ShowInfo();
            Console.WriteLine();
        }
    }
}
