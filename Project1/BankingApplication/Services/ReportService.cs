using BankingApplication.Interfaces;
using BankingApplication.Models;
using BankingApplication.Repositories;
using System;

namespace BankingApplication.Services
{
    internal class ReportService
    {
        private readonly CustomerRepository customerRepository;
        private readonly AccountRepository accountRepository;
        private readonly LoanRepository loanRepository;
        private readonly TransactionRepository transactionRepository;

        public ReportService(CustomerRepository customerRepository, AccountRepository accountRepository,
            LoanRepository loanRepository, TransactionRepository transactionRepository)
        {
            this.customerRepository = customerRepository;
            this.accountRepository = accountRepository;
            this.loanRepository = loanRepository;
            this.transactionRepository = transactionRepository;
        }

        // Customer Report
        public void GenerateCustomerReport()
        {
            Console.WriteLine("\n========== CUSTOMER REPORT ==========");

            foreach (Customer customer in customerRepository.GetAll())
            {
                customer.DisplayInfo();
                Console.WriteLine("------------------------------------");
            }
        }

        // Account Report
        public void GenerateAccountReport()
        {
            Console.WriteLine("\n========== ACCOUNT REPORT ==========");

            foreach (Account account in accountRepository.GetAll())
            {
                account.Display();
                Console.WriteLine("------------------------------------");
            }
        }

        // Loan Report
        public void GenerateLoanReport()
        {
            Console.WriteLine("\n========== LOAN REPORT ==========");

            foreach (Loan loan in loanRepository.GetAll())
            {
                loan.DisplayDetails();
                Console.WriteLine("------------------------------------");
            }
        }

        // Transaction Report
        public void GenerateTransactionReport()
        {
            Console.WriteLine("\n========== TRANSACTION REPORT ==========");

            foreach (Transaction transaction in transactionRepository.GetAll())
            {
                transaction.DisplayDetails();
                Console.WriteLine("------------------------------------");
            }
        }

        // Tuple Example
        public (int Customers, int Accounts, int ActiveAccounts, int Loans, decimal TotalLoanAmount) GetBankSummary()
        {
            int customerCount = 0;
            int accountCount = 0;
            int activeAccountCount = 0;
            int loanCount = 0;
            decimal totalLoanAmount = 0;

            foreach (Customer customer in customerRepository.GetAll())
            {
                customerCount++;
            }
            foreach (Account account in accountRepository.GetAll())
            {
                accountCount++;

                if (account.IsActive)
                {
                    activeAccountCount++;
                }
            }
            foreach (Loan loan in loanRepository.GetAll())
            {
                loanCount++;
                totalLoanAmount += loan.LoanAmount;
            }
            return (customerCount, accountCount, activeAccountCount, loanCount, totalLoanAmount);
        }
    }
}