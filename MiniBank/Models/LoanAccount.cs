using MiniBank.Models.Interfaces;

namespace MiniBank.Models
{
    internal class LoanAccount : BankAccount, IInterestBearing
    {
        // Interest rate property
        public decimal InterestRate; // Annual interest rate as a percentage

        // Constructor with validation
        public LoanAccount(string id, string owner, decimal balance, decimal interestRate) 
            : base(id, owner, balance)
        {
            InterestRate = interestRate;
        }

        // Apply monthly interest
        void IInterestBearing.ApplyMonthlyInterest()
        {
            decimal monthlyInterest = (Balance * (InterestRate / 100)) / 12;
            Balance += monthlyInterest;
            AddOp($"Applied monthly interest of {monthlyInterest}, new balance is {Balance}");
        }

        // Withdraw condition for LoanAccount
        protected override bool CanWithdraw(decimal amount, out string? error)
        {
            throw new NotImplementedException();
        }
    }
}
