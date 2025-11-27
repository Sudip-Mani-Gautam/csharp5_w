using System;

namespace InheritanceExample
{
    public class Motorcycle : Vehicle
    {
        public bool HasCarrier { get; set; }

        public override void DisplayInfo()
        {
            base.DisplayInfo(); // Reusing base class method
            Console.WriteLine($"Has Carrier: {HasCarrier}");
        }
    }
}
