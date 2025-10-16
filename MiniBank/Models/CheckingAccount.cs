using MiniBank.Models.Interfaces;

namespace MiniBank.Models
{
    internal class CheckingAccount : BankAccount, IOverdraftPolicy
    {
        // Overdraft limit property
        private decimal _overdraftLimit;
        public decimal OverdraftLimit
        {
            get { return _overdraftLimit; }
            set { _overdraftLimit = value; }
        }

        // Constructor with validation
        public CheckingAccount(int id, string owner, decimal balance)
            : base(id, owner, balance)
        {
            OverdraftLimit = 200;
        }

        // Display account info
        public void DisplayInfo()
        {
            Console.WriteLine($"Checking Account {Id} owned by {Owner} has balance {Balance} with overdraft limit {OverdraftLimit}");
        }

        // Withdraw with overdraft consideration
        protected override bool CanWithdraw(decimal amount, out string? error)
        {
            var available = Balance + Math.Abs(OverdraftLimit); // total funds including overdraft
            if (amount > available)
            {
                error = $"Overdraft limit reached ({OverdraftLimit:C}).";
                return false;
            }

            error = null;
            return true;
        }
    }
}
