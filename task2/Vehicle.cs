using System;

namespace Task2;

public class Vehicle
{
    public String Brand { get; set; }
    public int Speed { get; set; }

    public Vehicle(string brand, int speed)
    {
        Brand = brand;
        Speed = speed;
    }
    public void Start()
    {
        Console.WriteLine("Vehicle started");
    }
    public void Stop()
    {
        Console.WriteLine("Vehicle stopped");
    }
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"\n--- Vehicle Information ---");
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Speed: {Speed} mph");
    }
}
