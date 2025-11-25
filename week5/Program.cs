namespace Task1;
class Program
{
    static void Main(string[] args)
    {
        // Create an object of BankAccount
        BankAccount account = new BankAccount(12345);
        // Display initial account state
        Console.WriteLine("Initial account state:");
        Console.WriteLine($"Account Number: {account.AccountNumber}, Balance: {account.Balance}");
        // Deposite money
        account.Deposit(500);
        // Display account state after deposit
        Console.WriteLine("After depositing $500:");
        Console.WriteLine($"Account Number: {account.AccountNumber}, Balance: {account.Balance}");
        // Withdraw money
        account.Withdraw(200);
        // Display account state after withdrawal
        Console.WriteLine("After withdrawing $200:");
        Console.WriteLine($"Account Number: {account.AccountNumber}, Balance: {account.Balance}");
        // Attempt to withdraw more than the balance
        try
        {
            account.Withdraw(400); // This will throw an exception
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        // Remaining balance
        Console.WriteLine($"Remaining balance: {account.Balance}");
    }
}
