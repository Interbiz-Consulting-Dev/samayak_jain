using BankingApplication.Exceptions;
using System;

namespace BankingApplication.Models
{
    internal class Loan
    {
        // Static counter for Loan IDs
        private static int _nextLoanId = 10001;
        public string LoanId { get; }

        public Customer Customer { get; }

        public decimal LoanAmount { get; private set; }

        public decimal InterestRate { get; private set; }

        public string LoanType { get; private set; }

        public DateTime IssuedDate { get; }

        public DateTime DueDate { get; private set; }

        public bool IsActive { get; private set; }

        // Constructor
        public Loan(Customer customer, decimal loanAmount, decimal interestRate, string loanType, DateTime dueDate)
        {
            if (loanAmount <= 0) throw new InvalidAmountException("Loan amount must be greater than zero.");

            LoanId = $"L{_nextLoanId++}";
            Customer = customer;
            LoanAmount = loanAmount;
            InterestRate = interestRate;
            LoanType = loanType;
            DueDate = dueDate;

            IssuedDate = DateTime.Now;
            IsActive = true;
        }

        // Calculate simple interest
        public decimal CalculateInterest()
        {
            return (LoanAmount * InterestRate) / 100;
        }

        // Close loan
        public void CloseLoan()
        {
            if (!IsActive)
            {
                Console.WriteLine("Loan is already closed.");
                return;
            }

            IsActive = false;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Loan {LoanId} has been closed successfully.");
            Console.ResetColor();
        }

        // Display details
        public void DisplayDetails()
        {
            Console.WriteLine("\n========== LOAN DETAILS ==========");

            Console.WriteLine($"Loan ID         : L{LoanId}");
            Console.WriteLine($"Customer ID     : {Customer.CustomerId}");
            Console.WriteLine($"Loan Type       : {LoanType}");
            Console.WriteLine($"Loan Amount     : Rs.{LoanAmount}");
            Console.WriteLine($"Interest Rate   : {InterestRate}%");
            Console.WriteLine($"Interest Amount : Rs.{CalculateInterest()}");
            Console.WriteLine($"Issued Date     : {IssuedDate:dd-MMM-yyyy}");
            Console.WriteLine($"Due Date        : {DueDate:dd-MMM-yyyy}");
            Console.WriteLine($"Status          : {(IsActive ? "Active" : "Closed")}");
        }

        public override string ToString()
        {
            return $"{LoanId} | {Customer.CustomerId} | Rs.{LoanAmount}";
        }
    }
}