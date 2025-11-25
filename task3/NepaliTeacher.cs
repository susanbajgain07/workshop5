using System;
using Task3;

namespace Task3;

public class NepaliTeacher : Teacher
{
    // Overriding the Teaching method
    public override void Teaching()
    {
        Console.WriteLine("NepaliTeacher teaches Nepali");
    }
}
