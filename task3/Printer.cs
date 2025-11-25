using System;

namespace Task3;

public class Printer
{
    public void Print(string message)
    {
        Console.WriteLine(message);
    }
    public void Print(string message, int count)
    {
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine(message);
        }
    }
}
