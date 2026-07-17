using BankingApplication.Enums;
using BankingApplication.Exceptions;
using BankingApplication.Interfaces;
using System;

namespace BankingApplication.Models
{
    internal abstract class Account : IAccount //Implementing the interface
    {
        private decimal _balance;
        public decimal Balance
        {
            get
            {
                return _balance;
            }
            protected set
            {
                _balance = value;
            }
        }
        private static int _accountNumber = 10001; //private static field so that it cannot be changed unintentionally 
        public string AccountNumber { get; private set; }
        public bool IsActive { get; private set; }
        public Customer Customer { get; private set; }
        public AccountType AccountType { get;  private set; }
        public DateTime CreatedDate { get; private set; }
        public DateTime? ClosedDate { get; private set; }

        public Account(Customer customer, AccountType accountType)
        {
            Balance = 0;
            IsActive = true;
            Customer = customer;
            AccountType = accountType;
            CreatedDate = DateTime.Now;
            ClosedDate = null;
            AccountNumber = $"A{_accountNumber++}";
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new InvalidAmountException("Deposit amount must be greater than zero");//Mannual throwing of exception
            }
            Balance += amount;
            Console.WriteLine($"Rs.{amount} have been deposited to your {AccountType} account");
            Console.WriteLine($"Available Balance: Rs.{Balance}");
        }

        public virtual void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new InvalidAmountException("Withdrawl amount must be greater than zero");
            }
            Balance -= amount;
            Console.WriteLine($"Rs.{amount} have been withdrawn from your {AccountType} account");
            Console.WriteLine($"Available Balance: Rs.{Balance}");
        }

        public virtual void Display()
        {
            Console.WriteLine("\n========== ACCOUNT DETAILS ==========");
            Console.WriteLine($"Account Number           : A{AccountNumber}");
            Console.WriteLine($"Account Type             : {AccountType}");
            Console.WriteLine($"Available Balance        : {Balance}");
            Console.WriteLine($"Date of Opening          : {CreatedDate}");
            Console.WriteLine($"Status                   : {(IsActive ? "Active" : "Closed")}");
        }


        public void CloseAccount()
        {
            if (!IsActive)
            {
                Console.WriteLine("Account is already closed.");
                return;
            }
            IsActive = false;
            ClosedDate = DateTime.Now;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Account {AccountNumber} closed successfully.");
            Console.ResetColor();
        }
        public abstract decimal CalculateInterest();//Creating abstract method for child classes
    }
}