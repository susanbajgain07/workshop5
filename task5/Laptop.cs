using System;

namespace Task5;

public class Laptop : ElectronicDevice
{

    // Extra method
    public void TurnOnBattery()
    {
        Console.WriteLine("Laptop battery is now ON.");
    }

    // Override ShowInfo()
    public override void ShowInfo()
    {
        Console.WriteLine("=== Laptop Details ===");
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Price: Rs. {Price}");
    }
    // Constructor
    public Laptop(string brand, int price) : base(brand, price)
    {
    }
}
