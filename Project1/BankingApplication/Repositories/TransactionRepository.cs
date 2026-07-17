using BankingApplication.Interfaces;
using BankingApplication.Models;
using System.Collections.Generic;
namespace BankingApplication.Repositories
{
    internal class TransactionRepository : IRepository<Transaction>
    {
        private readonly List<Transaction> transactions;
        public TransactionRepository()
        {
            transactions = new List<Transaction>();
        }
        public void Add(Transaction transaction)
        {
            transactions.Add(transaction);
        }
        public void Remove(Transaction transaction)
        {
            transactions.Remove(transaction);
        }
        public Transaction GetById(string transactionId)
        {
            foreach (Transaction transaction in transactions)
            {
                if (transaction.TransactionId == transactionId)
                    return transaction;
            }
            return null;
        }
        public List<Transaction> GetAll()
        {
            return transactions;
        }
    }
}
