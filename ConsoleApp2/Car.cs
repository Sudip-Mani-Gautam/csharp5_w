using System;

namespace InheritanceExample
{
    public class Car : Vehicle
    {
        public int Seats { get; set; }

        public override void DisplayInfo()
        {
            base.DisplayInfo(); // Reusing base class method
            Console.WriteLine($"Seats: {Seats}");
        }
    }
}
