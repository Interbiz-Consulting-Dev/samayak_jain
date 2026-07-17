using BankingApplication.Enums;
using BankingApplication.Structs;
using System;
using System.Collections.Generic;

namespace BankingApplication.Models
{
    internal class Customer : Person
    {
        public string CustomerId { get; set; }
        public string PanNumber { get; set; }
        public List<Account> Accounts { get; set; }
        public DateTime CreatedDate {  get; private set; }
        public bool IsActive { get; private set; }

        public Customer(string personId, string name, int age, Gender gender, string phoneNumber, string email, Address address, string customerId, string panNumber) : 
            base( personId, name, age, gender, phoneNumber, email, address)
        {
            CustomerId = customerId;
            PanNumber = panNumber;
            Accounts = new List<Account>();
            CreatedDate = DateTime.Now;
            IsActive = true;
        }

        //Overriding the virtual method to display customer details as well
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("\n========== CUSTOMER DETAILS ==========");
            Console.WriteLine($"Customer ID : C{CustomerId}");
            Console.WriteLine($"PAN Number  : {PanNumber}");
            Console.WriteLine($"Accounts    : {Accounts.Count}");
            Console.WriteLine($"Created On  : {CreatedDate:d}");
            Console.WriteLine($"Status      : {(IsActive ? "Active" : "Inactive")}");
        }

        //A customer adding a new account type
        public void AddAccount(Account account)
        {
            Accounts.Add(account);

            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine($"\nAccount {account.AccountNumber} added successfully for Customer {CustomerId}.");

            Console.ResetColor();
        }
        public override string ToString()
        {
            return $"{CustomerId} - {Name}";
        }
    }
}
