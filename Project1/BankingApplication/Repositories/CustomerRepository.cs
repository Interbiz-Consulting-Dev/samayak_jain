using BankingApplication.Interfaces;
using BankingApplication.Models;
using System.Collections.Generic;
namespace BankingApplication.Repositories
{
    internal class CustomerRepository : IRepository<Customer>
    {
        private readonly List<Customer> customers;
        public CustomerRepository()
        {
            customers = new List<Customer>();
        }
        public void Add(Customer item)
        {
            customers.Add(item);
        }
        public void Remove(Customer item)
        {
            customers.Remove(item);
        }
        public Customer GetById(string customerId)
        {
            foreach (Customer customer in customers)
            {
                if (customer.CustomerId == customerId)
                    return customer;
            }
            return null;
        }
        public Customer GetByPAN(string customerPAN)
        {
            foreach (Customer customer in customers)
            {
                if (customer.PanNumber == customerPAN)
                    return customer;
            }
            return null;
        }
        public List<Customer> GetAll()
        {
            return customers;
        }
    }
}