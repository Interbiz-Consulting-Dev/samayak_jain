namespace BankingApplication.Interfaces
{
    //Interface for Account module so that the functionality doesn't break
    internal interface IAccount
    {
        void Deposit(decimal amount);
        void Withdraw(decimal amount);
        void Display();
        decimal CalculateInterest();
    }
}
