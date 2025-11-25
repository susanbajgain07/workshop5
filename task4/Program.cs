namespace Task4;

public class Program
{
    public static void Main(string[] args)
    {
        Vehicle myCar = new Car();
        myCar.Display();
        myCar.StartEngine();
        myCar.StopEngine();

        Console.WriteLine();

        Vehicle myBike = new Bike();
        myBike.Display();
        myBike.StartEngine();
        myBike.StopEngine();
    }
}