using BankingApplication.Models;
using BankingApplication.Repositories;
using BankingApplication.Exceptions;
using System;
using System.Collections.Generic;

//Module specific services
namespace BankingApplication.Services
{
    internal class AccountService
    {
        private readonly AccountRepository accountRepository;

        public AccountService(AccountRepository accountRepository)
        {
            this.accountRepository = accountRepository;
        }
        //Opening a new account
        public void OpenAccount(Account account)
        {
            accountRepository.Add(account);
            account.Customer.AddAccount(account);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Account {account.AccountNumber} opened successfully.");
            Console.ResetColor();
        }
        //Closing an account
        public void CloseAccount(string accountNumber)
        {
            Account existing = accountRepository.GetById(accountNumber);
            if(existing == null)
            {
                throw new InvalidAccountException($"No active account with Account Number '{accountNumber}'");
            }
            existing.CloseAccount();
        }
        //Depositting money into the account
        public void Deposit(string accountNumber, decimal amount)
        {
            Account existing = accountRepository.GetById(accountNumber);
            if (existing == null)
            {
                throw new InvalidAccountException($"Account '{accountNumber}' does not exist.");
            }
            existing.Deposit(amount);
        }
        //Withdrawing money from the account
        public void Withdraw(string accountNumber, decimal amount)
        {
            Account existing = accountRepository.GetById(accountNumber);
            if (existing == null)
            {
                throw new InvalidAccountException($"Account '{accountNumber}' does not exist.");
            }
            existing.Withdraw(amount);
        }
        //Find a particular account
        public Account GetAccount(string accountNumber)
        {
            return accountRepository.GetById(accountNumber);
        }
        //Get all the accounts
        public List<Account> GetAllAccounts()
        {
            return accountRepository.GetAll();
        }
    }
}
