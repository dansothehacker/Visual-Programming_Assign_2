using System;

namespace Assignment_2
{
    public class BankAccount
    {
        // Private fields (Encapsulation: these cannot be changed directly from the outside)
        private string accountNumber;
        private string accountHolder;
        private double balance;

        // Constructor to set up a new account
        public BankAccount(string accNum, string accHolder, double initialBalance)
        {
            this.accountNumber = accNum;
            this.accountHolder = accHolder;
            this.balance = initialBalance;
        }

        // Public properties to READ the data, but not change it
        public string AccountNumber { get => accountNumber; }
        public string AccountHolder { get => accountHolder; }
        public double Balance { get => balance; }

        // Methods to interact with the balance safely
        public void Deposit(double amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Deposit amount must be greater than zero.");

            balance += amount;
        }

        public void Withdraw(double amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Withdrawal amount must be greater than zero.");

            if (amount > balance)
                throw new InvalidOperationException("Insufficient funds! Transaction declined.");

            balance -= amount;
        }
    }
}