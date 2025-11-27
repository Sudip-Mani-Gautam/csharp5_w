using System;

namespace InheritanceExample
{
    class Program
    {
        static void Main(string[] args)
        {
            // Car Object
            Car car = new Car();
            car.Brand = "Toyota";
            car.Speed = 200;
            car.Seats = 5;

            // Motorcycle Object
            Motorcycle moto = new Motorcycle();
            moto.Brand = "Honda";
            moto.Speed = 120;
            moto.HasCarrier = true;

            // --- Car Demo ---
            Console.WriteLine("=== Car Information ===");
            car.Start();
            car.DisplayInfo();
            car.Stop();

            Console.WriteLine();

            // --- Motorcycle Demo ---
            Console.WriteLine("=== Motorcycle Information ===");
            moto.Start();
            moto.DisplayInfo();
            moto.Stop();

            Console.ReadLine();
        }
    }
}
