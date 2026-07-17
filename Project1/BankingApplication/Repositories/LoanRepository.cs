using BankingApplication.Interfaces;
using BankingApplication.Models;
using System.Collections.Generic;
namespace BankingApplication.Repositories
{
    internal class LoanRepository : IRepository<Loan>
    {
        private readonly List<Loan> loans;
        public LoanRepository()
        {
            loans = new List<Loan>();
        }
        public void Add(Loan loan)
        {
            loans.Add(loan);
        }
        public void Remove(Loan loan)
        {
            loans.Remove(loan);
        }
        public Loan GetById(string loanId)
        {
            foreach (Loan loan in loans)
            {
                if (loan.LoanId == loanId)
                    return loan;
            }
            return null;
        }
        public List<Loan> GetAll()
        {
            return loans;
        }
    }
}
