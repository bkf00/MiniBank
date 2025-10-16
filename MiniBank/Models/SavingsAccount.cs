using MiniBank.Models.Interfaces;

namespace MiniBank.Models
{
    internal class SavingsAccount : BankAccount, IInterestBearing
    {
        // Interest rate property
        public decimal InterestRate; // Annual interest rate as a percentage

        // Constructor with validation
        public SavingsAccount(int id, string owner, decimal balance)
            : base(id, owner, balance)
        {
            InterestRate = 1m;
        }

        // Apply monthly interest
        public void ApplyMonthlyInterest()
        {
            decimal monthlyInterest = (Balance * (InterestRate / 100)) / 12;
            Balance += monthlyInterest;
            AddOp($"Applied monthly interest of {monthlyInterest}, new balance is {Balance}");
        }

        // Withdraw condition for SavingsAccount
        protected override bool CanWithdraw(decimal amount, out string? error)
        {
            error = null;
            if (amount > Balance)
            {
                error = $"Insufficient funds. Tried to withdraw {amount} from account {Id} with balance {Balance}";
                return false;
            }
            return true;
        }
    }
}
