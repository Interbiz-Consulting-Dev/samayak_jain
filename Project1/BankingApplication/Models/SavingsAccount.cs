using BankingApplication.Enums;
using BankingApplication.Exceptions;
using System;

namespace BankingApplication.Models
{
    internal class SavingsAccount : Account
    {
        // Savings Account specific properties
        public decimal InterestRate { get; private set; }

        public decimal MinimumBalance { get; private set; }

        // Constructor
        public SavingsAccount(Customer customer, decimal initialBalance)
            : base(customer, AccountType.Savings)
        {
            InterestRate = 4.0m;
            MinimumBalance = 500.0m;
            Balance = initialBalance;
        }

        // Override Withdraw
        public override void Withdraw(decimal amount)
        {

            if (Balance < amount)
            {
                throw new InsufficientBalanceException("Your account does not have sufficient balance");
            }
            if ((Balance - amount) < MinimumBalance)
            {
                throw new MinimumBalanceException($"Minimum balance of Rs.{MinimumBalance} must be maintained.");
            }

            // Use base class logic
            base.Withdraw(amount);
        }

        // Override Display
        public override void Display()
        {
            base.Display();
            Console.WriteLine($"Interest Rate            : {InterestRate}%");
            Console.WriteLine($"Minimum Balance          : Rs.{MinimumBalance}");
        }

        // Implementing abstract method
        public override decimal CalculateInterest()
        {
            return (Balance * InterestRate) / 100;
        }
    }
}
