using BankingApplication.Models;
using BankingApplication.Repositories;
using System;
using System.Collections.Generic;

namespace BankingApplication.Services
{
    internal class LoanService
    {
        private readonly LoanRepository loanRepository;
        public LoanService(LoanRepository loanRepository)
        {
            this.loanRepository = loanRepository;
        }

        // Apply for a new loan
        public void ApplyLoan(Loan loan)
        {
            loanRepository.Add(loan);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Loan '{loan.LoanId}' has been approved successfully.");
            Console.ResetColor();
        }

        // Close an existing loan
        public void CloseLoan(string loanId)
        {
            Loan loan = loanRepository.GetById(loanId);

            if (loan == null)
            {
                throw new InvalidOperationException($"Loan '{loanId}' does not exist.");
            }

            loan.CloseLoan();
        }

        // View a particular loan
        public Loan GetLoan(string loanId)
        {
            Loan loan = loanRepository.GetById(loanId);

            if (loan == null)
            {
                throw new InvalidOperationException($"Loan '{loanId}' does not exist.");
            }

            return loan;
        }

        // View all loans
        public List<Loan> GetAllLoans()
        {
            return loanRepository.GetAll();
        }

        // Calculate interest for a particular loan
        public decimal CalculateInterest(string loanId)
        {
            Loan loan = loanRepository.GetById(loanId);

            if (loan == null)
            {
                throw new InvalidOperationException($"Loan '{loanId}' does not exist.");
            }

            return loan.CalculateInterest();
        }
    }
}