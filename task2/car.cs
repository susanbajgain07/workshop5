using System;
using Task2;

namespace Task2;

public class Car : Vehicle
{
    // Unique field for Car
    public int seats;
    public Car(string brand, int speed, int seats) : base(brand, speed)
    {
        this.seats = seats;
    }
    // Override DisplayInfo() to add car-specific info
    public override void DisplayInfo()
    {
        // Call the base class method to reuse common display logic
        base.DisplayInfo();
        Console.WriteLine($"Type: Car");
        Console.WriteLine($"Seats: {seats}");
    }

}
