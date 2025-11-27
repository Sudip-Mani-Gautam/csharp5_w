using System;
using System.Runtime.ConstrainedExecution;

namespace ConsoleApp2
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create Car object
            Car car = new Car();
            car.Brand = "Toyota";
            car.Model = "Corolla";
            car.Speed = 180;
            car.Seats = 5;

            // Create Motorcycle object
            Motorcycle bike = new Motorcycle();
            bike.Brand = "Honda";
            bike.Model = "Shine";
            bike.Speed = 120;
            bike.HasCarrier = true;

            // Demonstrate Car
            Console.WriteLine("=== Car Information ===");
            car.StartEngine();
            car.DisplayInfo();
            car.StopEngine();

            Console.WriteLine();

            // Demonstrate Motorcycle
            Console.WriteLine("=== Motorcycle Information ===");
            bike.StartEngine();
            bike.DisplayInfo();
            bike.StopEngine();

            Console.ReadLine();
        }
    }
}

public class Vehicle
{
    public string Make { get; set; }
    public string Model { get; set; }

    // Provide Brand for existing code; map to Make to preserve consistency
    public string Brand
    {
        get => Make;
        set => Make = value;
    }

    public int Speed { get; set; }

    public virtual void Start()
    {
        Console.WriteLine($"{Brand} starting...");
    }

    public virtual void Stop()
    {
        Console.WriteLine($"{Brand} stopped.");
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Brand: {Brand}");
        if (!string.IsNullOrEmpty(Model))
            Console.WriteLine($"Model: {Model}");
        Console.WriteLine($"Speed: {Speed}");
    }
}
