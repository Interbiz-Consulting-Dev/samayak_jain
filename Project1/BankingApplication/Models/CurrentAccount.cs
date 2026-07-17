using BankingApplication.Enums;
using BankingApplication.Exceptions;
using System;

namespace BankingApplication.Models
{
    internal class CurrentAccount : Account//Inheriting from the base class
    {
        private readonly decimal OverDraftLimit;
        public CurrentAccount(Customer customer, decimal initialBalance) : base(customer, AccountType.Current)
        {
            OverDraftLimit = 10000m;
            Balance = initialBalance;
        }

        public override void Withdraw(decimal amount)
        {
            if((Balance-amount) < -OverDraftLimit)
            {
                throw new OverDraftException($"Overdraft limt excceded!\nCannot withraw Rs.{amount}");
            }
            base.Withdraw(amount);
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine($"Overdraft Limit            : Rs.{OverDraftLimit}");
        }

        public override decimal CalculateInterest()//Implementing the abstract method
        {
            return 0m;
        }
    }
}
