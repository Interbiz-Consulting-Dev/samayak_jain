using System;

//Custom exceptions used throughout the application
namespace BankingApplication.Exceptions
{
    internal class InsufficientBalanceException : Exception
    {
        public InsufficientBalanceException(string message) : base(message) { }

    }

    internal class InvalidAmountException : Exception
    {
        public InvalidAmountException(string message) : base(message) { }
    }

    internal class MinimumBalanceException : Exception
    {
        public MinimumBalanceException(string message) : base(message) { }
    }

    internal class OverDraftException : Exception
    {
        public OverDraftException(string message) : base(message) { }
    }

    internal class TransactionDetailException : Exception
    {
        public TransactionDetailException(string message) : base(message) { }
    }

    internal class DuplicateCustomerException : Exception
    {
        public DuplicateCustomerException(string message) : base(message) { }
    }

    internal class CustomerNotFoundException : Exception
    {
        public CustomerNotFoundException(string message) : base(message) { }
    }

    internal class InvalidAccountException : Exception
    {
        public InvalidAccountException(string message) : base(message) { }
    }

    internal class InvalidAgeException : Exception
    {
        public InvalidAgeException(string message) : base(message) { }
    }

    internal class InvalidNumberException : Exception
    {
        public InvalidNumberException(string message) : base(message) { }
    }
}
