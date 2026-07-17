//Common enums for different constants
namespace BankingApplication.Enums
{
    public enum AccountType
    {
        Savings,
        Current
    }

    public enum Gender
    {
        Male,
        Female,
        Other
    }

    public enum TransactionType
    {
        Deposit,
        Withdrawal,
        Transfer,
        LoanPayment
    }

    public enum TransactionStatus
    {
        Success,
        Failed,
        Pending
    }

    public enum LoanType
    {
        Personal,
        Home,
        Education,
        Vehicle,
        Business
    }
}