using System;

namespace Task5;

public class Smartphone : ElectronicDevice
{

    // Extra method
    public void EnableCamera()
    {
        Console.WriteLine("Smartphone camera is enabled.");
    }

    // Override ShowInfo()
    public override void ShowInfo()
    {
        Console.WriteLine("=== Smartphone Details ===");
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Price: Rs. {Price}");
    }
    // Constructor
    public Smartphone(string brand, int price) : base(brand, price)
    {
    }

}
