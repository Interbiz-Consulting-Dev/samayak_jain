using BankingApplication.Enums;
using BankingApplication.Structs;
using System;
using BankingApplication.Extensions;

namespace BankingApplication.Models
{
    internal abstract class Person
    {
        //Properties
        public string PersonId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public Gender Gender { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public Address Address { get; set; }
        protected Person(string personId, string name, int age, Gender gender, string phoneNumber, string email, Address address)
        {
            PersonId = personId;
            Name = name.ToTitleCase();
            Age = age;
            Gender = gender;
            PhoneNumber = phoneNumber;
            Email = email;
            Address = address;
        }
        public virtual void DisplayInfo()
        {
            Console.WriteLine("\n========== PERSON DETAILS ==========");
            Console.WriteLine($"ID          : P{PersonId}");
            Console.WriteLine($"Name        : {Name}");
            Console.WriteLine($"Age         : {Age}");
            Console.WriteLine($"Gender      : {Gender}");
            Console.WriteLine($"Phone       : {PhoneNumber}");
            Console.WriteLine($"Email       : {Email}");
            Console.WriteLine($"Address     : {Address}");
        }
        public override string ToString()
        {
            return $"{Name} ({PersonId})";
        }
    }
}
