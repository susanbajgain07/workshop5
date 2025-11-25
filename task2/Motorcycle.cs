using System;
using Task2;

namespace Task2;

public class Motorcycle : Vehicle
{
    // Unique field for Motorcycle (e.g., HasSideCar)
    public bool HasSideCar { get; set; }

    public Motorcycle(string brand, int speed, bool hasSideCar) : base(brand, speed)
    {
        HasSideCar = hasSideCar;
    }

    // Override DisplayInfo() to add motorcycle-specific info
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Type: Motorcycle");
        Console.WriteLine($"Has Side Car: {HasSideCar}");
    }
}
