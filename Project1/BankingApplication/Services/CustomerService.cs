using BankingApplication.Exceptions;
using BankingApplication.Extensions;
using BankingApplication.Models;
using BankingApplication.Repositories;
using System;
using System.Collections.Generic;

namespace BankingApplication.Services
{
    internal class CustomerService
    {
        private readonly CustomerRepository customerRepository;
        public CustomerService(CustomerRepository customerRepository)
        {
            this.customerRepository = customerRepository;
        }
        public void RegisterCustomer(Customer customer)
        {
            Customer existing = customerRepository.GetById(customer.CustomerId);
            if (!customer.PanNumber.IsValidPAN())
            {
                throw new Exception("Invalid PAN Number.");
            }
            Customer existingPan = customerRepository.GetByPAN(customer.PanNumber);
            if (existing != null)
            {
                throw new DuplicateCustomerException($"Customer with Id '{customer.CustomerId}' already exists");
            }
            if (existingPan != null)
            {
                throw new DuplicateCustomerException($"Customer with PAN Number '{customer.PanNumber}' already exists");
            }
            customerRepository.Add(customer);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Customer registered successfully.");
            Console.ResetColor();
        }
        public void RemoveCustomer(string customerId)
        {
            Customer existing = customerRepository.GetById(customerId);
            //Logic for RemovingCustomer decision
            if (existing == null)
            {
                throw new CustomerNotFoundException($"Customer {customerId} not found.");
            }
            bool hasActiveAccount = existing.Accounts.Exists(account => account.IsActive);
            if (hasActiveAccount)
            {
                throw new InvalidOperationException("Customer has active accounts. Close all accounts before removing the customer.");
            }
            customerRepository.Remove(existing);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Customer removed successfully.");
            Console.ResetColor();
        }
        public Customer GetCustomer(string customerId)
        {
            return customerRepository.GetById(customerId);
        }
        public List<Customer> GetAllCustomers()
        {
            return customerRepository.GetAll();
        }
    }
}
