using BankingApplication.Enums;
using BankingApplication.Exceptions;
using BankingApplication.Models;
using BankingApplication.Repositories;
using BankingApplication.Services;
using BankingApplication.Structs;
using System;
using System.Collections.Generic;
using System.Runtime.Remoting.Messaging;

namespace BankingApplication.MenuManager
{
    //Class that manages the console display and actions based on that
    internal class MenuManager
    {
        private readonly CustomerService customerService;
        private readonly AccountService accountService;
        private readonly LoanService loanService;
        private readonly ReportService reportService;
        private readonly TransactionRepository transactionRepository;

        public MenuManager(
            CustomerService customerService,
            AccountService accountService,
            LoanService loanService,
            ReportService reportService,
            TransactionRepository transactionRepository)
        {
            this.customerService = customerService;
            this.accountService = accountService;
            this.loanService = loanService;
            this.reportService = reportService;
            this.transactionRepository = transactionRepository;
        }

        public void Start()
        {
            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                ShowMainMenu();

                Console.Write("\nEnter your choice : ");

                int choice;

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nInvalid Input!");
                    Console.ResetColor();
                    Pause();
                    continue;
                }
                try //using try finally so that application does not terminate after an exception is thrown
                {
                    switch (choice)
                    {
                        case 1:
                            RegisterCustomer();
                            break;

                        case 2:
                            ViewCustomer();
                            break;

                        case 3:
                            ViewAllCustomers();
                            break;

                        case 4:
                            OpenSavingsAccount();
                            break;

                        case 5:
                            OpenCurrentAccount();
                            break;

                        case 6:
                            DepositMoney();
                            break;

                        case 7:
                            WithdrawMoney();
                            break;

                        case 8:
                            CloseAccount();
                            break;

                        case 9:
                            ViewAccount();
                            break;

                        case 10:
                            ViewAllAccounts();
                            break;

                        case 11:
                            ApplyLoan();
                            break;

                        case 12:
                            ViewLoan();
                            break;

                        case 13:
                            ViewAllLoans();
                            break;

                        case 14:
                            ReportsMenu();
                            break;

                        case 0:
                            exit = true;
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("\nThank you for using Banking Management System.");
                            Console.ResetColor();
                            break;

                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nInvalid Choice!");
                            Console.ResetColor();
                            break;
                    }
                }
                //Multiple catch blocks
                catch(InsufficientBalanceException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                    Console.ResetColor();
                }
                catch (InvalidAmountException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                    Console.ResetColor();
                }
                catch (MinimumBalanceException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                    Console.ResetColor();
                }
                catch (OverDraftException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                    Console.ResetColor();
                }
                catch (TransactionDetailException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                    Console.ResetColor();
                }
                catch (DuplicateCustomerException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                    Console.ResetColor();
                }
                catch (CustomerNotFoundException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                    Console.ResetColor();
                }
                catch (InvalidAccountException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                    Console.ResetColor();
                }
                catch (InvalidAgeException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                    Console.ResetColor();
                }
                catch (InvalidNumberException ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                    Console.ResetColor();
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(ex.Message);
                    Console.ResetColor();
                }
                finally
                {
                    if (!exit)
                    {
                        Pause();
                    }
                }
            }
        }

        //Menu options
        private void ShowMainMenu()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("======================================================");
            Console.WriteLine("           BANKING MANAGEMENT SYSTEM");
            Console.WriteLine("======================================================");

            Console.ResetColor();

            Console.WriteLine("\nCUSTOMER");
            Console.WriteLine("1. Register Customer");
            Console.WriteLine("2. View Customer");
            Console.WriteLine("3. View All Customers");

            Console.WriteLine("\nACCOUNT");
            Console.WriteLine("4. Open Savings Account");
            Console.WriteLine("5. Open Current Account");
            Console.WriteLine("6. Deposit Money");
            Console.WriteLine("7. Withdraw Money");
            Console.WriteLine("8. Close Account");
            Console.WriteLine("9. View Account");
            Console.WriteLine("10. View All Accounts");

            Console.WriteLine("\nLOAN");
            Console.WriteLine("11. Apply Loan");
            Console.WriteLine("12. View Loan");
            Console.WriteLine("13. View All Loans");

            Console.WriteLine("\nREPORTS");
            Console.WriteLine("14. Generate Reports");

            Console.WriteLine("\n0. Exit");
        }

        //---------------------------------------------------
        // Module Specific Options
        //---------------------------------------------------

        //---------------------------------------------------
        // CUSTOMER
        //---------------------------------------------------
        private void RegisterCustomer()
        {
            Console.Clear();
            Console.WriteLine("========== REGISTER CUSTOMER ==========\n");

            Console.Write("Person ID : ");
            string personId = Console.ReadLine();

            Console.Write("Customer ID : ");
            string customerId = Console.ReadLine();

            Console.Write("Name : ");
            string name = Console.ReadLine();

            Console.Write("Age : ");
            int age = Convert.ToInt32(Console.ReadLine());
            if (age <= 0 || age > 99) throw new InvalidAgeException("Not a valid age");

            Gender gender = ReadGender();

            Console.Write("Phone Number : ");
            string phone = Console.ReadLine();
            if(phone.Length!=10) throw new InvalidNumberException("Phone number must contain only 10 digits");

            Console.Write("Email : ");
            string email = Console.ReadLine();

            Console.Write("PAN Number : ");
            string pan = Console.ReadLine();

            Address address = ReadAddress();

            Customer customer = new Customer(personId, name, age, gender, phone, email, address, customerId, pan);
            customerService.RegisterCustomer(customer);
        }
        private void ViewCustomer()
        {
            Console.Clear();
            Console.WriteLine("========== VIEW CUSTOMER ==========\n");

            Console.Write("Enter Customer ID : ");

            string customerId = Console.ReadLine();

            Customer customer = customerService.GetCustomer(customerId);

            if (customer == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nCustomer not found.");
                Console.ResetColor();
                return;
            }

            customer.DisplayInfo();
        }

        private void ViewAllCustomers()
        {
            Console.Clear();
            Console.WriteLine("========== CUSTOMER LIST ==========\n");

            var customers = customerService.GetAllCustomers();

            if (customers.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("No customers found.");
                Console.ResetColor();
                return;
            }

            foreach (Customer customer in customers)
            {
                customer.DisplayInfo();

                Console.WriteLine("--------------------------------------");
            }
        }

        private Gender ReadGender()
        {
            Console.WriteLine("\nSelect Gender");

            Console.WriteLine("1. Male");
            Console.WriteLine("2. Female");
            Console.WriteLine("3. Other");

            Console.Write("Choice : ");

            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    return Gender.Male;

                case 2:
                    return Gender.Female;

                case 3:
                    return Gender.Other;

                default:
                    Console.WriteLine("Invalid choice.");

                    return Gender.Other;
            }
        }
        private Address ReadAddress()
        {
            Address address = new Address();

            Console.WriteLine("\nEnter Address Details");

            Console.Write("House Number : ");
            address.HouseNumber = Console.ReadLine();

            Console.Write("Street : ");
            address.Street = Console.ReadLine();

            Console.Write("City : ");
            address.City = Console.ReadLine();

            Console.Write("State : ");
            address.State = Console.ReadLine();

            Console.Write("Pincode : ");
            address.Pincode = Console.ReadLine();

            return address;
        }

        //---------------------------------------------------
        // ACCOUNT
        //---------------------------------------------------

        private void OpenSavingsAccount()
        {
            Console.Clear();
            Console.WriteLine("========== OPEN SAVINGS ACCOUNT ==========\n");

            Console.Write("Customer ID : ");
            string customerId = Console.ReadLine();

            Customer customer = customerService.GetCustomer(customerId);

            if (customer == null)
            {
                Console.WriteLine("Customer not found.");
                return;
            }

            Console.Write("Initial Deposit : ");
            decimal balance = Convert.ToDecimal(Console.ReadLine());

            SavingsAccount account =
                new SavingsAccount(customer, balance);

            accountService.OpenAccount(account);
        }

        private void OpenCurrentAccount()
        {
            Console.Clear();
            Console.WriteLine("========== OPEN CURRENT ACCOUNT ==========\n");

            Console.Write("Customer ID : ");
            string customerId = Console.ReadLine();

            Customer customer = customerService.GetCustomer(customerId);

            if (customer == null)
            {
                Console.WriteLine("Customer not found.");
                return;
            }

            Console.Write("Initial Deposit : ");
            decimal balance = Convert.ToDecimal(Console.ReadLine());

            CurrentAccount account =
                new CurrentAccount(customer, balance);

            accountService.OpenAccount(account);
        }

        private void DepositMoney()
        {
            Console.Clear();

            Console.WriteLine("========== DEPOSIT ==========\n");

            Console.Write("Account Number : ");
            string accountNumber = Console.ReadLine();

            Console.Write("Amount : ");
            decimal amount = Convert.ToDecimal(Console.ReadLine());

            accountService.Deposit(accountNumber, amount);

            Account account = accountService.GetAccount(accountNumber);

            Transaction transaction =
                new Transaction(
                    account,
                    TransactionType.Deposit,
                    amount,
                    TransactionStatus.Success);

            transactionRepository.Add(transaction);
        }

        private void WithdrawMoney()
        {
            Console.Clear();

            Console.WriteLine("========== WITHDRAW ==========\n");

            Console.Write("Account Number : ");
            string accountNumber = Console.ReadLine();

            Console.Write("Amount : ");
            decimal amount = Convert.ToDecimal(Console.ReadLine());

            accountService.Withdraw(accountNumber, amount);

            Account account = accountService.GetAccount(accountNumber);

            Transaction transaction =
                new Transaction(
                    account,
                    TransactionType.Withdrawal,
                    amount,
                    TransactionStatus.Success);

            transactionRepository.Add(transaction);
        }

        private void CloseAccount()
        {
            Console.Clear();

            Console.WriteLine("========== CLOSE ACCOUNT ==========\n");

            Console.Write("Account Number : ");

            string accountNumber = Console.ReadLine();

            accountService.CloseAccount(accountNumber);
        }

        private void ViewAccount()
        {
            Console.Clear();

            Console.WriteLine("========== VIEW ACCOUNT ==========\n");

            Console.Write("Account Number : ");

            string accountNumber = Console.ReadLine();

            Account account =
                accountService.GetAccount(accountNumber);

            if (account == null)
            {
                Console.WriteLine("Account not found.");
                return;
            }

            account.Display();
        }

        private void ViewAllAccounts()
        {
            Console.Clear();

            Console.WriteLine("========== ALL ACCOUNTS ==========\n");

            List<Account> accounts =
                accountService.GetAllAccounts();

            if (accounts.Count == 0)
            {
                Console.WriteLine("No accounts found.");
                return;
            }

            foreach (Account account in accounts)
            {
                account.Display();

                Console.WriteLine("------------------------------------");
            }
        }

        // LOAN
        private void ApplyLoan()
        {
            Console.Clear();
            Console.WriteLine("========== APPLY LOAN ==========\n");
            Console.Write("Customer ID : ");
            string customerId = Console.ReadLine();
            Customer customer = customerService.GetCustomer(customerId);
            if (customer == null)
            {
                Console.WriteLine("Customer not found.");
                return;
            }
            Console.Write("Loan Amount : ");
            decimal amount = Convert.ToDecimal(Console.ReadLine());
            Console.Write("Interest Rate (%) : ");
            decimal interest = Convert.ToDecimal(Console.ReadLine());
            Console.Write("Loan Type : ");
            string loanType = Console.ReadLine();
            Console.Write("Loan Duration (Years) : ");
            int years = Convert.ToInt32(Console.ReadLine());
            DateTime dueDate = DateTime.Now.AddYears(years);
            Loan loan = new Loan(
                customer,
                amount,
                interest,
                loanType,
                dueDate);
            loanService.ApplyLoan(loan);
        }
        private void ViewLoan()
        {
            Console.Clear();
            Console.WriteLine("========== VIEW LOAN ==========\n");
            Console.Write("Loan ID : ");
            string loanId = Console.ReadLine();

            Loan loan = loanService.GetLoan(loanId);
            if (loan == null)
            {
                Console.WriteLine("Loan not found.");
                return;
            }
            loan.DisplayDetails();
        }
        private void ViewAllLoans()
        {
            Console.Clear();
            Console.WriteLine("========== ALL LOANS ==========\n");
            List<Loan> loans = loanService.GetAllLoans();
            if (loans.Count == 0)
            {
                Console.WriteLine("No loans available.");
                return;
            }
            foreach (Loan loan in loans)
            {
                loan.DisplayDetails();
                Console.WriteLine("----------------------------------------");
            }
        }

        // REPORTS
        private void ReportsMenu()
        {
            Console.Clear();
            Console.WriteLine("========== REPORTS ==========\n");
            Console.WriteLine("1. Customer Report");
            Console.WriteLine("2. Account Report");
            Console.WriteLine("3. Loan Report");
            Console.WriteLine("4. Transaction Report");
            Console.WriteLine("5. Bank Summary");
            Console.WriteLine("0. Back");
            Console.Write("\nEnter Choice : ");
            int choice = Convert.ToInt32(Console.ReadLine());
            switch (choice)
            {
                case 1:
                    reportService.GenerateCustomerReport();
                    break;
                case 2:
                    reportService.GenerateAccountReport();
                    break;
                case 3:
                    reportService.GenerateLoanReport();
                    break;
                case 4:
                    reportService.GenerateTransactionReport();
                    break;
                case 5:
                    ShowBankSummary();
                    break;
                case 0:
                    return;
                default:
                    Console.WriteLine("Invalid Choice.");
                    break;
            }
        }
        private void ShowBankSummary()
        {
            Console.Clear();
            Console.WriteLine("========== BANK SUMMARY ==========\n");
            var summary = reportService.GetBankSummary();
            Console.WriteLine($"Total Customers      : {summary.Customers}");
            Console.WriteLine($"Total Accounts       : {summary.Accounts}");
            Console.WriteLine($"Active Accounts      : {summary.ActiveAccounts}");
            Console.WriteLine($"Total Loans          : {summary.Loans}");
            Console.WriteLine($"Total Loan Amount    : Rs.{summary.TotalLoanAmount}");
        }

        // HELPER METHOD
        private void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}