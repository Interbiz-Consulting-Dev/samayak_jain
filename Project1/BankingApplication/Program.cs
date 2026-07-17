using BankingApplication.Repositories;
using BankingApplication.Services;
using BankingApplication.MenuManager;

namespace BankingApplication
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Repositories
            CustomerRepository customerRepository = new CustomerRepository();
            AccountRepository accountRepository = new AccountRepository();
            LoanRepository loanRepository = new LoanRepository();
            TransactionRepository transactionRepository = new TransactionRepository();

            // Services
            CustomerService customerService = new CustomerService(customerRepository);
            AccountService accountService = new AccountService(accountRepository);
            LoanService loanService = new LoanService(loanRepository);

            ReportService reportService = new ReportService(
                customerRepository,
                accountRepository,
                loanRepository,
                transactionRepository);

            // Start Application
            MenuManager.MenuManager menu = new MenuManager.MenuManager(
                customerService,
                accountService,
                loanService,
                reportService,
                transactionRepository);

            menu.Start();

            System.Console.ReadKey();
        }
    }
}