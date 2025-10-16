using MiniBank.Models.Interfaces;

namespace MiniBank.Models
{
    internal class CheckingAccount : BankAccount, IOverdraftPolicy
    {
        // Overdraft limit property
        public decimal OverdraftLimit;
        decimal IOverdraftPolicy.OverdraftLimit { get { return OverdraftLimit; } }

        // Constructor with validation
        public CheckingAccount(string id, string owner, decimal balance, decimal overdraftLimit)
            : base(id, owner, balance)
        {
            OverdraftLimit = overdraftLimit;
        }

        // Display account info
        public void DisplayInfo()
        {
            Console.WriteLine($"Checking Account {Id} owned by {Owner} has balance {Balance} with overdraft limit {OverdraftLimit}");
        }

        // Withdraw with overdraft consideration
        protected override bool CanWithdraw(decimal amount, out string? error)
        {
            throw new NotImplementedException();
        }
    }
}
