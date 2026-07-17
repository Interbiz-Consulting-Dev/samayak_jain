using BankingApplication.Enums;
using System;

namespace BankingApplication.Models
{
    internal class Transaction
    {
        // Static counter for auto-generating Transaction IDs
        private static int _nextTransactionId = 10001;

        // Properties
        public string TransactionId { get; }

        public Account Account { get; }

        public TransactionType TransactionType { get; }

        public decimal Amount { get; }

        public DateTime TransactionTime { get; }

        public TransactionStatus Status { get; }

        // Constructor
        public Transaction(Account account, TransactionType transactionType, decimal amount, TransactionStatus status)
        {
            TransactionId = $"T{_nextTransactionId++}";
            Account = account;
            TransactionType = transactionType;
            Amount = amount;
            Status = status;
            TransactionTime = DateTime.Now;
        }

        // Display transaction details
        public void DisplayDetails()
        {
            Console.WriteLine("\n========== TRANSACTION DETAILS ==========");

            Console.WriteLine($"Transaction ID   : T{TransactionId}");
            Console.WriteLine($"Account Number   : {Account.AccountNumber}");
            Console.WriteLine($"Customer ID      : {Account.Customer.CustomerId}");
            Console.WriteLine($"Transaction Type : {TransactionType}");
            Console.WriteLine($"Amount           : Rs.{Amount}");
            Console.WriteLine($"Transaction Time : {TransactionTime:dd-MMM-yyyy hh:mm:ss tt}");
            Console.WriteLine($"Status           : {Status}");
        }

        public override string ToString()
        {
            return $"{TransactionId} | {TransactionType} | Rs.{Amount} | {Status}";
        }
    }
}