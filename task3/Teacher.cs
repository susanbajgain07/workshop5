namespace Task3;
public class Teacher
{
    public string? Name { get; set; }
    // Virtual method that can be overridden
    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches English");
    }
    // Method that cannot be overridden (without virtual or abstract keyword)
    public void SalaryInfo()
    {
        Console.WriteLine("Salary information is confidential and cannot be overridden.");
    }
}
