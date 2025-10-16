using MiniBank.Models.Interfaces;

namespace MiniBank.Models
{
    internal class LoanAccount : BankAccount, IInterestBearing
    {
        // Interest rate property
        public decimal InterestRate; // Annual interest rate as a percentage

        // Constructor with validation
        public LoanAccount(int id, string owner, decimal balance) 
            : base(id, owner, balance)
        {
            InterestRate = 0.01m;
            Balance = -balance;
        }

        // Apply monthly interest
        public void ApplyMonthlyInterest()
        {
            if (Balance < 0)
            {
                var interest = -Balance * InterestRate;
                Balance -= interest;
                AddOp($"INTEREST -{interest} -> BAL {Balance}");
            }
        }

        // Withdraw condition for LoanAccount
        protected override bool CanWithdraw(decimal amount, out string? error)
        {
            // Borrowing increases debt; allowed with no cap in this basic version.
            error = null;
            return true;
        }
    }
}
