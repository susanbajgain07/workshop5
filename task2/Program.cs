using System;
namespace Task2;
// Program.cs
class Program
{
    static void Main(string[] args)
    {
        Car myCar = new Car("Toyota", 180, 4);
        Motorcycle myMotorcycle = new Motorcycle("Honda", 200, true);

        myCar.DisplayInfo();
        myCar.Start();
        myCar.Stop();

        myMotorcycle.DisplayInfo();
        myMotorcycle.Start();
        myMotorcycle.Stop();
    }
}