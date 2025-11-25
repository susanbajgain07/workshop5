namespace Task3;
public class Program
{
    public static void Main(string[] args)
    {
        Printer printer = new Printer();

        printer.Print("Hello, World!");
        printer.Print("Hello, again!", 3);

        // Nepali Teacher object
        NepaliTeacher nepTeacher = new NepaliTeacher();
        nepTeacher.Name = "Mr. Kumal";

        Console.WriteLine("=== Nepali Teacher ===");
        Console.WriteLine("Name: " + nepTeacher.Name);
        nepTeacher.Teaching();     // overridden
        nepTeacher.SalaryInfo();   // from base

        // English Teacher object
        EnglishTeacher engTeacher = new EnglishTeacher();
        engTeacher.Name = "Ms. Basnet";

        Console.WriteLine("\n=== English Teacher ===");
        Console.WriteLine("Name: " + engTeacher.Name);
        engTeacher.Teaching();      // base behavior
        engTeacher.SalaryInfo();    // base 
    }
}
