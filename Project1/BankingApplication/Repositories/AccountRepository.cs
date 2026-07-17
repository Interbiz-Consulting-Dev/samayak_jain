using BankingApplication.Interfaces;
using BankingApplication.Models;
using System.Collections.Generic;
namespace BankingApplication.Repositories
{
    internal class AccountRepository : IRepository<Account>//Implementing generic interface with Account type
    {
        private readonly List<Account> accounts;
        public AccountRepository()
        {
            accounts = new List<Account>();
        }
        public void Add(Account acc)
        {
            accounts.Add(acc);
        }
        public void Remove(Account acc)
        {
            accounts.Remove(acc);
        }
        public Account GetById(string accNumber)
        {
            foreach(Account account in accounts)
{
                if (account.AccountNumber == accNumber)
                    return account;
            }
            return null;
        }
        public List<Account> GetAll()
        {
            return accounts;
        }
    }
}