using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Project
{
    public class InvalidAgeException : Exception
    {
        // Default constructor
        public InvalidAgeException() : base() { }

        // Constructor that accepts a custom message
        public InvalidAgeException(string message) : base(message) { }
    }

    public class UserRegistration
    {
        public void RegisterUser(int age)
        {
            if (age < 18)
            {
                throw new InvalidAgeException("User must be 18 years or older to register.");
            }
            Console.WriteLine("Registration successful!");
        }
    }
}