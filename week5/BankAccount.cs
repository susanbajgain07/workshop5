using System;

namespace Task1;

public class BankAccount
{
    // Private fields
    private int accountNumber;
    private double balance;
    // Constructor to set the account number
    public BankAccount(int accountNumber)
    {
        this.accountNumber = accountNumber;

        this.balance = 0; // Initialize balance to 0

    }

    // Public property for AccountNumber (get only)
    public int AccountNumber
    {
        get { return accountNumber; }
    }
    // Public property for Balance (with a private set and validation)
    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value > 0)
            {
                balance = value;
            }
            else
            {
                throw new ArgumentException("Balance must be a positive value");
            }
        }
    }
    // Method to deposit money into the account
    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            Balance += amount;
        }
        else
        {
            throw new ArgumentException("Deposit amount must be positive");
        }
    }
    // Method to withdraw money from the account
    public void Withdraw(double amount)
    {
        if (amount > 0 && amount <= Balance)
        {
            Balance -= amount;
        }
        else if (amount > balance)
        {
            Console.WriteLine("Insufficient funds for withdrawal.");
        }
        else
        {
            throw new ArgumentException("Invalid withdraw amount");
        }
    }
}
