using MiniBank.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniBank.Models
{
    public abstract class BankAccount : ITransactable, IStatement
    {
        // Common properties
        public string Id;
        public string Owner;
        public decimal Balance;
        protected readonly List<string> Operations = new();

        // Constructor with validation
        protected BankAccount(string id, string owner, decimal balance)
        {
            if (string.IsNullOrWhiteSpace(owner)) throw new ArgumentException("Owner required.", nameof(owner));
            if (balance < 0) throw new ArgumentOutOfRangeException(nameof(balance));

            Id = id;
            Owner = owner.Trim();
            Balance = 0m;

            if (balance > 0m)
            {
                ((ITransactable)this).Deposit(balance);
                AddOp($"Account opened with +{balance} -> BAL {Balance}");
            }
            else
            {
                AddOp($"Account opened with {Balance}");
            }
        }

        // Deposit with error handling
        void ITransactable.Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine($"Deposit amount must be positive. Tried to deposit {amount} into account {Id}");
                return;
            }
            Balance += amount;
            AddOp($"DEPOSIT +{amount} -> BAL {Balance}");
        }

        //  Withdraw with error handling
        bool ITransactable.Withdraw(decimal amount, out string? error)
        {
            error = null;
            try
            {
                if (amount <= 0)
                {
                    Console.WriteLine($"Withdraw amount must be positive. Tried to withdraw {amount} from account {Id}");
                    return false;
                }
                if (!CanWithdraw(amount, out error))
                    return false;

                Balance -= amount;
                AddOp($"WITHDRAW -{amount}  -> BAL  {Balance}");
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
        // Print account statement
        public void PrintStatement()
        {
            Console.WriteLine($"--- Account #{Id} [{GetType().Name}] Owner: {Owner} ---");
            for (int i = Operations.Count - 1; i >= 0; i--)
                Console.WriteLine(Operations[i]);
            Console.WriteLine($"Current Balance: {Balance}");
        }

        // Helper to add operation with timestamp
        protected void AddOp(string message) => Operations.Add($"{DateTime.Now:yyyy-MM-dd HH:mm} | {message}");

        // Derived classes must implement their own withdrawal rules
        protected abstract bool CanWithdraw(decimal amount, out string? error);

    }
}
